using FluentValidation;

namespace Finanzauto.Plaza.Application.Features.Vehicles.Commands.CreateVehicleExternal
{
    public class CreateVehicleExternalCommandValidator : AbstractValidator<CreateVehicleExternalCommand>
    {
        public CreateVehicleExternalCommandValidator()
        {
            RuleFor(_ => _.LicensePlate)
                .NotEmpty()
                .WithMessage("La placa es requerida");

            RuleFor(_ => _.Origin)
                .NotEmpty()
                .WithMessage("El origen es requerido");

            RuleFor(_ => _.PurshacePrice)
                .NotEmpty()
                .WithMessage("El precio de compra es requerido")
                .GreaterThan(0)
                .WithMessage("Valor de precio de compra no válido");

            RuleFor(_ => _.Value)
                .NotEmpty()
                .WithMessage("El valor del vehículo es requerido")
                .GreaterThan(0)
                .WithMessage("Valor del vehículo no válido");
        }
    }
}
