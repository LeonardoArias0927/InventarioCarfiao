using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserauto
{
    public class CreateColserautoCommand : IRequest<string>
    {
        public IReadOnlyList<ColserautoVM> colserautos { get; set; }
    }
}
