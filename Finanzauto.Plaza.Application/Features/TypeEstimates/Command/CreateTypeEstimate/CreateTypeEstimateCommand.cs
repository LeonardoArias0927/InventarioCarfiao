using MediatR;

namespace Finanzauto.Plaza.Application.Features.TypeEstimates.Command.CreateTypeEstimate
{
    public class CreateTypeEstimateCommand : IRequest<string>
    {
        public string Name { get; set; }
    }
}
