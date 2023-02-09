using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Features.TypeEstimates.Command.UpdateTypeEstimate;
using Finanzauto.Plaza.Application.Features.TypeEstimates.Queries.GetAllTypeEstimatesQuery;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.TypeEstimates.Command.CreateTypeEstimate
{
    public class CreateTypeEstimateCommandHandler : IRequestHandler<CreateTypeEstimateCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateTypeEstimateCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<string> Handle(CreateTypeEstimateCommand request, CancellationToken cancellationToken)
        {
            var TypeEstimateEntity = _mapper.Map<TypeEstimate>(request);
            await _unitOfWork.Repository<TypeEstimate>().AddAsync(TypeEstimateEntity);

            return "registro exitoso.";
        }
    }
}
