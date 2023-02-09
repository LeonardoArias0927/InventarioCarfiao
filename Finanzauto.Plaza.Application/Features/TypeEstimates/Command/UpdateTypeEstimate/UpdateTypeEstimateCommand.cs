using Finanzauto.Plaza.Application.Features.TypeEstimates.Command.CreateTypeEstimate;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.TypeEstimates.Command.UpdateTypeEstimate
{
    public class UpdateTypeEstimateCommand : IRequest<string>
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
