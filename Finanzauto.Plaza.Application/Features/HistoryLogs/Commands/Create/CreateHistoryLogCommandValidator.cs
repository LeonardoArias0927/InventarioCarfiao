using FluentValidation;

namespace Finanzauto.Plaza.Application.Features.HistoryLogs.Commands.Create
{
    public class CreateHistoryLogCommandValidator : AbstractValidator<CreateHistoryLogCommand>
    {
        public CreateHistoryLogCommandValidator()
        {
            RuleFor(_ => _.Date)
                .NotEmpty()
                .WithMessage("La fecha es requerida");

            RuleFor(_ => _.Description)
                .NotEmpty()
                .WithMessage("La descripción es requerida");

            RuleFor(_ => _.LicensePlate)
                .NotEmpty()
                .WithMessage("La placa es requerida");
        }
    }
}
