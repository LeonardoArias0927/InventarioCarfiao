using FluentValidation;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicle
{
    public class CreateVehicleCommandValidator : AbstractValidator<CreateVehicleCommand>
    {
        public CreateVehicleCommandValidator()
        {
            RuleFor(x => x.LicencePlate).NotEmpty()
                .Must(p => char.IsDigit(p.Trim().Last()))
                .WithMessage("La placa debe terminar en un dígito (pico y placa).");
            RuleFor(x => x.Model).NotEmpty()
                .Must(m => int.TryParse(m, out _))
                .WithMessage("El modelo debe ser un año numérico (ej. 2022).");
            RuleFor(x => x.BrandId).NotEmpty();
            RuleFor(x => x.Brand).NotEmpty();
            RuleFor(x => x.ClassId).NotEmpty();
            RuleFor(x => x.Class).NotEmpty();
            RuleFor(x => x.Line).NotEmpty();
            RuleFor(x => x.CityCode).NotEmpty();
            RuleFor(x => x.ServiceId).GreaterThan(0);
            RuleFor(x => x.OriginId).GreaterThan(0);
            RuleFor(x => x.ConditionId).GreaterThan(0);
            RuleFor(x => x.OfficeId).GreaterThan(0);
            RuleFor(x => x.GrossValue).GreaterThan(0)
                .LessThanOrEqualTo(10000000000)
                .WithMessage("El valor bruto del vehículo no puede ser mayor a 10.000.000.000.");
            RuleFor(x => x.PurchasePrice).GreaterThanOrEqualTo(0);
        }
    }
}
