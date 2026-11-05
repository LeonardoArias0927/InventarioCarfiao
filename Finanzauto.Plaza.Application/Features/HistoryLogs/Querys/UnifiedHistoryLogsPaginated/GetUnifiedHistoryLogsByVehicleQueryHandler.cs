using Finanzauto.Plaza.Application.Contracts.Identity;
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

namespace Finanzauto.Plaza.Application.Features.HistoryLogs.Querys.UnifiedHistoryLogsPaginated
{
    /// <summary>
    /// Une el histórico de gestión local (P.HistoryLogs) con los audit-logs de London.
    /// Cada registro lleva <see cref="UnifiedHistoryLogVm.Source"/> ("Plaza"/"London")
    /// y el usuario que realizó la acción. Si London falla, se devuelve solo el histórico local.
    /// </summary>
    public class GetUnifiedHistoryLogsByVehicleQueryHandler : IRequestHandler<GetUnifiedHistoryLogsByVehicleQuery, PaginationVM<UnifiedHistoryLogVm>>
    {
        private const int MaxTopItems = 500;

        private static readonly string[] ItemArrayKeys = { "data", "items", "auditLogs", "logs", "results", "records" };
        private static readonly string[] DateKeys = { "date", "created", "createdDate", "createdAt", "logDate", "auditDate", "fecha" };
        private static readonly string[] DescriptionKeys = { "description", "descripcion", "action", "observation", "comment", "message", "detail" };
        private static readonly string[] UserKeys = { "user", "userName", "username", "createdBy", "performedBy", "usuario", "auditUser" };
        private static readonly string[] OrderNumberKeys = { "orderNumber", "order", "ordenNumero", "numeroOrden" };
        private static readonly string[] SupplierKeys = { "supplier", "proveedor" };
        private static readonly string[] ValueKeys = { "value", "amount", "valor" };
        private static readonly string[] ModuleNameKeys = { "moduleName", "module", "modulo", "moduleId" };
        private static readonly string[] ActionKeys = { "action", "actionName", "event", "eventName" };
        private static readonly string[] CreatedKeys = { "created", "createdDate", "createdAt", "creationDate" };
        private static readonly string[] CountKeys = { "count", "totalCount", "total", "totalRecords", "recordsTotal" };

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILondonService _londonService;
        private readonly IAuthService _authService;
        private readonly ILogger<GetUnifiedHistoryLogsByVehicleQueryHandler> _logger;

        public GetUnifiedHistoryLogsByVehicleQueryHandler(
            IUnitOfWork unitOfWork,
            ILondonService londonService,
            IAuthService authService,
            ILogger<GetUnifiedHistoryLogsByVehicleQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _londonService = londonService;
            _authService = authService;
            _logger = logger;
        }

        public async Task<PaginationVM<UnifiedHistoryLogVm>> Handle(GetUnifiedHistoryLogsByVehicleQuery request, CancellationToken cancellationToken)
        {
            if (request.VehicleId is null && string.IsNullOrEmpty(request.LicensePlate))
                throw new BadRequestException("Debe indicar el vehículo o la placa para consultar el histórico");

            var topItems = Math.Clamp(request.PageIndex * request.PageSize, 1, MaxTopItems);

            var vehicleInfo = await ResolveVehicleAsync(request, cancellationToken);
            var licensePlate = request.LicensePlate ?? vehicleInfo?.LicensePlate;

            var localQuery = _unitOfWork.Set<HistoryLog>().AsNoTracking();

            if (request.VehicleId is not null)
                localQuery = localQuery.Where(_ => _.VehicleId == request.VehicleId);

            if (!string.IsNullOrEmpty(licensePlate))
                localQuery = localQuery.Where(_ => _.LicensePlate == licensePlate || _.Vehicle!.LicencePlate == licensePlate);

            var localTotal = await localQuery.CountAsync(cancellationToken);

            var localLogs = await localQuery
                .OrderByDescending(_ => _.CreatedDate ?? _.Date)
                .Take(topItems)
                .Select(_ => new UnifiedHistoryLogVm
                {
                    Date = _.Date ?? _.CreatedDate,
                    ModuleName = _.Description != null && _.Description.StartsWith("Cambio de estado del vehículo a")
                        ? "Cambio de estado"
                        : "Actualización",
                    Action = _.Description,
                    Description = _.Description,
                    OrderNumber = _.OrderNumber,
                    Supplier = _.Supplier,
                    Value = _.Value,
                    LicensePlate = _.LicensePlate ?? _.Vehicle!.LicencePlate,
                    VehicleId = _.VehicleId,
                    Source = "Inventario/Equirent",
                    Created = _.CreatedDate,
                    User = _.CreatedBy ?? (_.UserId != null ? _.UserId.ToString() : null)
                })
                .ToListAsync(cancellationToken);

            await ResolveUserNamesAsync(localLogs, cancellationToken);

            var (londonLogs, londonTotal) = await GetLondonLogsAsync(licensePlate, vehicleInfo?.VehicleId ?? request.VehicleId, topItems, cancellationToken);

            var merged = localLogs
                .Concat(londonLogs)
                .OrderByDescending(_ => _.Created ?? _.Date ?? DateTime.MinValue)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var total = localTotal + londonTotal;

            return new PaginationVM<UnifiedHistoryLogVm>
            {
                Count = total,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                PageCount = (int)Math.Ceiling((decimal)total / request.PageSize),
                Data = merged
            };
        }

        private async Task<VehicleInfo?> ResolveVehicleAsync(GetUnifiedHistoryLogsByVehicleQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Set<Vehicle>().AsNoTracking();

            if (request.VehicleId is not null)
                query = query.Where(_ => _.VehicleId == request.VehicleId);
            else if (!string.IsNullOrEmpty(request.LicensePlate))
                query = query.Where(_ => _.LicencePlate == request.LicensePlate);
            else
                return null;

            return await query
                .Select(_ => new VehicleInfo { VehicleId = _.VehicleId, LicensePlate = _.LicencePlate })
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task ResolveUserNamesAsync(List<UnifiedHistoryLogVm> logs, CancellationToken cancellationToken)
        {
            if (!logs.Any(l => !string.IsNullOrEmpty(l.User)))
                return;

            try
            {
                var users = (await _authService.GetUsers(null!))
                    .Where(u => Guid.TryParse(u.Id, out _))
                    .ToDictionary(u => Guid.Parse(u.Id), u => $"{u.Name} {u.LastName}".Trim());

                foreach (var log in logs)
                {
                    if (Guid.TryParse(log.User, out var id) && users.TryGetValue(id, out var name))
                        log.UserName = name;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No fue posible resolver los nombres de usuario del histórico");
            }
        }

        private async Task<(List<UnifiedHistoryLogVm> Logs, int Total)> GetLondonLogsAsync(string? licensePlate, Guid? vehicleId, int topItems, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
                return (new List<UnifiedHistoryLogVm>(), 0);

            try
            {
                var json = await _londonService.GetVehicleAuditLogsAsync(licensePlate, 1, topItems, cancellationToken);
                return (ParseLondonLogs(json, licensePlate, vehicleId), GetTotal(json));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No fue posible obtener los audit-logs de London para la placa {LicensePlate}; se devuelve solo el histórico local.", licensePlate);
                return (new List<UnifiedHistoryLogVm>(), 0);
            }
        }

        private static List<UnifiedHistoryLogVm> ParseLondonLogs(JsonElement root, string licensePlate, Guid? vehicleId)
        {
            if (!TryFindItemsArray(root, out var items))
                return new List<UnifiedHistoryLogVm>();

            var result = new List<UnifiedHistoryLogVm>();
            foreach (var item in items.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object)
                    continue;

                var user = GetString(item, UserKeys);
                result.Add(new UnifiedHistoryLogVm
                {
                    Date = GetDate(item, DateKeys),
                    Description = GetString(item, DescriptionKeys),
                    OrderNumber = GetString(item, OrderNumberKeys),
                    Supplier = GetString(item, SupplierKeys),
                    Value = GetDecimal(item, ValueKeys),
                    LicensePlate = licensePlate,
                    VehicleId = vehicleId,
                    Source = "London",
                    ModuleName = GetString(item, ModuleNameKeys),
                    Action = GetString(item, ActionKeys),
                    Created = GetDate(item, CreatedKeys) ?? GetDate(item, DateKeys),
                    User = user,
                    UserName = user
                });
            }
            return result;
        }

        private static bool TryFindItemsArray(JsonElement root, out JsonElement array)
        {
            if (root.ValueKind == JsonValueKind.Array)
            {
                array = root;
                return true;
            }

            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var key in ItemArrayKeys)
                {
                    if (root.TryGetProperty(key, out var prop) && TryFindItemsArray(prop, out array))
                        return true;
                }
            }

            array = default;
            return false;
        }

        private static int GetTotal(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Object)
                return 0;

            foreach (var key in CountKeys)
            {
                if (root.TryGetProperty(key, out var prop) && prop.ValueKind == JsonValueKind.Number && prop.TryGetInt32(out var total))
                    return total;
            }
            return 0;
        }

        private static string? GetString(JsonElement item, string[] keys)
        {
            foreach (var key in keys)
            {
                if (item.TryGetProperty(key, out var prop))
                {
                    if (prop.ValueKind == JsonValueKind.String)
                        return prop.GetString();
                    if (prop.ValueKind == JsonValueKind.Number)
                        return prop.GetRawText();
                }
            }
            return null;
        }

        private static DateTime? GetDate(JsonElement item, string[] keys)
        {
            var value = GetString(item, keys);
            return DateTime.TryParse(value, out var date) ? date : null;
        }

        private static decimal? GetDecimal(JsonElement item, string[] keys)
        {
            foreach (var key in keys)
            {
                if (item.TryGetProperty(key, out var prop) && prop.ValueKind == JsonValueKind.Number && prop.TryGetDecimal(out var value))
                    return value;
            }

            var raw = GetString(item, keys);
            return decimal.TryParse(raw, out var parsed) ? parsed : null;
        }

        private class VehicleInfo
        {
            public Guid VehicleId { get; set; }
            public string? LicensePlate { get; set; }
        }
    }
}
