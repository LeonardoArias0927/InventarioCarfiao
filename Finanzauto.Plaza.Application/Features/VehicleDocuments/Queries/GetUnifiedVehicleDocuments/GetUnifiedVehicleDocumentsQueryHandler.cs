using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;

using MediatR;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using System.Text.Json;

namespace Finanzauto.Plaza.Application.Features.VehicleDocuments.Queries.GetUnifiedVehicleDocuments
{
    /// <summary>
    /// Une los documentos del vehículo provenientes de MinIO/Alfresco (Plaza) y de la API London.
    /// London se consulta con la placa resuelta desde P.Vehicles; si falla, se devuelven solo los de Plaza.
    /// </summary>
    public class GetUnifiedVehicleDocumentsQueryHandler : IRequestHandler<GetUnifiedVehicleDocumentsQuery, PaginationVM<UnifiedVehicleDocumentVm>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILondonService _londonService;
        private readonly ILogger<GetUnifiedVehicleDocumentsQueryHandler> _logger;

        private static readonly string[] DocArrayKeys = { "documents", "documentos", "files", "attachments", "data", "items" };
        private static readonly string[] NameKeys = { "originalName", "name", "fileName", "filename" };
        private static readonly string[] ContentTypeKeys = { "contentType", "mimeType", "mediaType" };
        private static readonly string[] ContentKeys = { "content", "base64", "contentBase64", "fileContent", "data" };
        private static readonly string[] ExtensionKeys = { "extension", "fileExtension" };
        private static readonly string[] ConceptKeys = { "concept", "conceptType", "conceptName", "documentType", "type", "tipo", "category" };

        public GetUnifiedVehicleDocumentsQueryHandler(
            IUnitOfWork unitOfWork,
            ILondonService londonService,
            ILogger<GetUnifiedVehicleDocumentsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _londonService = londonService;
            _logger = logger;
        }

        public async Task<PaginationVM<UnifiedVehicleDocumentVm>> Handle(GetUnifiedVehicleDocumentsQuery request, CancellationToken cancellationToken)
        {
            var vehicle = await _unitOfWork.Set<Vehicle>()
                .AsNoTracking()
                .Where(v => v.VehicleId == request.VehicleId)
                .Select(v => new { v.VehicleId, v.LicencePlate })
                .FirstOrDefaultAsync(cancellationToken);

            if (vehicle is null)
                throw new NotFoundException($"No se encontró el vehículo con Id {request.VehicleId}");

            var plazaDocuments = await _unitOfWork.Set<VehicleDocument>()
                .AsNoTracking()
                .Where(d => d.VehicleId == request.VehicleId)
                .OrderByDescending(d => d.CreatedDate)
                .Select(d => new UnifiedVehicleDocumentVm
                {
                    Id = d.Id,
                    VehicleId = d.VehicleId,
                    FileName = d.OriginalName ?? d.FileName,
                    ContentType = d.ContentType,
                    Content = string.Empty,
                    CreatedDate = d.CreatedDate,
                    Concept = d.Concept,
                    Source = "Inventario/Equirent",
                    Storage = d.NodeId != null ? "Alfresco" : "MinIO"
                })
                .ToListAsync(cancellationToken);

            var londonDocuments = await GetLondonDocumentsAsync(vehicle.LicencePlate, request.VehicleId, cancellationToken);

            var filtered = plazaDocuments
                .Concat(londonDocuments)
                .Where(d => string.IsNullOrWhiteSpace(request.Concept)
                    || string.Equals(d.Concept, request.Concept, StringComparison.OrdinalIgnoreCase))
                .Where(d => string.IsNullOrWhiteSpace(request.Source)
                    || string.Equals(d.Source, request.Source, StringComparison.OrdinalIgnoreCase))
                .Where(d => string.IsNullOrWhiteSpace(request.Search)
                    || (d.FileName ?? string.Empty).Contains(request.Search, StringComparison.OrdinalIgnoreCase));

            if (request.DateFrom.HasValue || request.DateTo.HasValue)
            {
                var from = request.DateFrom?.Date;
                var toExclusive = request.DateTo?.Date.AddDays(1);
                filtered = filtered.Where(d => d.CreatedDate.HasValue
                    && (from == null || d.CreatedDate.Value >= from)
                    && (toExclusive == null || d.CreatedDate.Value < toExclusive));
            }

            var ordered = request.Sort switch
            {
                "fileNameAsc" => filtered.OrderBy(d => d.FileName, StringComparer.OrdinalIgnoreCase),
                "fileNameDesc" => filtered.OrderByDescending(d => d.FileName, StringComparer.OrdinalIgnoreCase),
                "sourceAsc" => filtered.OrderBy(d => d.Source, StringComparer.OrdinalIgnoreCase),
                "sourceDesc" => filtered.OrderByDescending(d => d.Source, StringComparer.OrdinalIgnoreCase),
                "createdDateAsc" => filtered.OrderBy(d => d.CreatedDate ?? DateTime.MinValue),
                _ => filtered.OrderByDescending(d => d.CreatedDate ?? DateTime.MinValue),
            };

            var total = ordered.Count();
            var pageIndex = Math.Max(request.PageIndex, 1);
            var data = ordered
                .Skip((pageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PaginationVM<UnifiedVehicleDocumentVm>
            {
                Data = data,
                Count = total,
                PageIndex = pageIndex,
                PageSize = request.PageSize,
                PageCount = (int)Math.Ceiling((decimal)total / request.PageSize)
            };
        }

        private async Task<List<UnifiedVehicleDocumentVm>> GetLondonDocumentsAsync(string? licensePlate, Guid vehicleId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
                return new List<UnifiedVehicleDocumentVm>();

            try
            {
                var vehicleJson = await _londonService.GetVehicleByPlateAsync(licensePlate, cancellationToken);
                return ParseLondonDocuments(vehicleJson, vehicleId);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No fue posible obtener documentos de London para la placa {LicensePlate}; se devuelven solo los de Plaza.", licensePlate);
                return new List<UnifiedVehicleDocumentVm>();
            }
        }

        private static List<UnifiedVehicleDocumentVm> ParseLondonDocuments(JsonElement root, Guid vehicleId)
        {
            if (!TryFindArray(root, out var docs))
                return new List<UnifiedVehicleDocumentVm>();

            var result = new List<UnifiedVehicleDocumentVm>();
            foreach (var item in docs.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object)
                    continue;

                result.Add(new UnifiedVehicleDocumentVm
                {
                    Id = 0,
                    VehicleId = vehicleId,
                    FileName = GetFileName(item),
                    ContentType = GetString(item, ContentTypeKeys),
                    Content = GetString(item, ContentKeys) ?? string.Empty,
                    CreatedDate = null,
                    Concept = GetString(item, ConceptKeys),
                    Source = "London",
                    Storage = "London"
                });
            }
            return result;
        }

        private static bool TryFindArray(JsonElement root, out JsonElement array)
        {
            if (root.ValueKind == JsonValueKind.Array)
            {
                if (LooksLikeDocumentArray(root))
                {
                    array = root;
                    return true;
                }
            }
            else if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var key in DocArrayKeys)
                {
                    if (root.TryGetProperty(key, out var prop) && TryFindArray(prop, out array))
                        return true;
                }

                foreach (var prop in root.EnumerateObject())
                {
                    if (TryFindArray(prop.Value, out array))
                        return true;
                }
            }

            array = default;
            return false;
        }

        private static bool LooksLikeDocumentArray(JsonElement array)
        {
            foreach (var item in array.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.Object)
                    return GetString(item, NameKeys) is not null || GetString(item, ContentTypeKeys) is not null;
            }
            return false;
        }

        private static string? GetFileName(JsonElement item)
        {
            var name = GetString(item, NameKeys);
            var extension = GetString(item, ExtensionKeys);

            if (!string.IsNullOrEmpty(extension) && !string.IsNullOrEmpty(name) && !name.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                return name + extension;

            return name;
        }

        private static string? GetString(JsonElement item, string[] keys)
        {
            foreach (var key in keys)
            {
                if (item.TryGetProperty(key, out var prop) && prop.ValueKind == JsonValueKind.String)
                    return prop.GetString();
            }
            return null;
        }
    }
}
