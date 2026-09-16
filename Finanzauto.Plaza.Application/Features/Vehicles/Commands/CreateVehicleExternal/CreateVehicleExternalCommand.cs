using MediatR;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicleExternal
{
    public class CreateVehicleExternalCommand : IRequest
    {
        public string? LicensePlate { get; set; }
        public string? Brand { get; set; }
        public string? Line { get; set; }
        public int? Model { get; set; }
        public string? EngineCapacity { get; set; }
        public string? Color { get; set; }
        public string? ServiceType { get; set; }
        public string? Class { get; set; }
        public string? BodyType { get; set; }
        public string? FuelType { get; set; }
        public int? LoadCapacity { get; set; }
        public string? EngineNumber { get; set; }
        public string? VinNumber { get; set; }
        public string? SerialNumber { get; set; }
        public string? ChassisNumber { get; set; }
        public int? Origin { get; set; }
        public int? Location { get; set; }
        public decimal? PurshacePrice { get; set; }
        public decimal? Value { get; set; }
    }
}
