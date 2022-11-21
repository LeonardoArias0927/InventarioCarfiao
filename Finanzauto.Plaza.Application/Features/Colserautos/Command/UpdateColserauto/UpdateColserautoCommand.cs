using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto
{
    public class UpdateColserautoCommand : IRequest<string>
    {
        public List<ColserautoVM> colserautos { get; set; }
    }
}
