using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.CreateColserauto;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Requests.Command.CreateRequest
{
    public class CreateRequestCommandHandler : IRequestHandler<CreateRequestCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateRequestCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<string> Handle(CreateRequestCommand request, CancellationToken cancellationToken)
        {
            var requestEntity = _mapper.Map<Request>(request);
            var newRequest = await _unitOfWork.Repository<Request>().AddAsync(requestEntity);

            request.DetailRequests.ForEach(x => x.RequestId = newRequest.Id);
            var detailRequestEntity = _mapper.Map<List<DetailRequest>>(request.DetailRequests);
            var newDetailsRequest = await _unitOfWork.Repository<DetailRequest>().AddRangeAsync(detailRequestEntity);

            return "Registro exitoso.";
        }
    }
}
