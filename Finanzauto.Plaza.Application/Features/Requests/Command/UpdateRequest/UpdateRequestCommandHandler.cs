using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Colserautos.Command.UpdateColserauto;
using Finanzauto.Plaza.Application.Features.Vehicles.Commands.UpdateVehicle;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Requests.Command.UpdateRequest
{
    public class UpdateRequestCommandHandler : IRequestHandler<UpdateRequestCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateRequestCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<string> Handle(UpdateRequestCommand request, CancellationToken cancellationToken)
        {
            var requestToUpdate = await _unitOfWork.Repository<Request>().GetByIdAsync(request.Id);
            _mapper.Map(request, requestToUpdate, typeof(UpdateRequestCommand), typeof(Request));
            await _unitOfWork.Repository<Request>().UpdateAsync(requestToUpdate);

            List<DetailRequest> detailRequestToUpdate = new List<DetailRequest>();
            foreach (var item in request.DetailRequests)
            {
                var detailToUpdate = await _unitOfWork.Repository<DetailRequest>().GetByIdAsync(item.Id);
                if (detailToUpdate == null)
                {
                    await _unitOfWork.Repository<DetailRequest>().AddAsync(_mapper.Map<DetailRequest>(item));
                }
                else
                {
                    _mapper.Map(item, detailToUpdate, typeof(UpdateRequestCommand), typeof(DetailRequest));
                    detailRequestToUpdate.Add(detailToUpdate);
                }
            }

            await _unitOfWork.Repository<DetailRequest>().UpdateRangeAsync(detailRequestToUpdate);

            return "Actualización exitosa";
        }
    }
}
