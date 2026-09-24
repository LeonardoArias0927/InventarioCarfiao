using System.Text.Json;

namespace Finanzauto.Plaza.Application.Contracts.Services
{
    public interface ILondonService
    {
        Task<JsonElement> GetVehicleByPlateAsync(string licensePlate, CancellationToken cancellationToken = default);
        Task<JsonElement> GetVehicleAuditLogsAsync(string licensePlate, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
    }
}
