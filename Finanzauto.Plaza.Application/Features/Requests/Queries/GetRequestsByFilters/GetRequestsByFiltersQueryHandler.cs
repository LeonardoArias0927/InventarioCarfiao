using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Identity;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Alerts.Commands.UploadTypeRequestAlert;
using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Requests;
using Finanzauto.Plaza.Domain;
using MediatR;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Finanzauto.Plaza.Application.Features.Requests.Queries.GetRequestsByFilters
{
    public class GetRequestsByFiltersQueryHandler : IRequestHandler<GetRequestsByFiltersQuery, PaginationVM<RequestVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthService _authService;
        private readonly IMediator _mediator;
        public GetRequestsByFiltersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IAuthService authService, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authService = authService;
            _mediator = mediator;
        }

        public async Task<PaginationVM<RequestVM>> Handle(GetRequestsByFiltersQuery request, CancellationToken cancellationToken)
        {
            var requetsParameters = _mapper.Map<RequestsWithRelatedDataSpecificationParams>(request);

            requetsParameters.Sort = "CreatedDateDesc";
            var spec = new RequestsWithRelatedDataSpecification(requetsParameters);
            var requests = await _unitOfWork.Repository<Request>().GetAllWithSpec(spec);

            var specCount = new RequestsWithRelatedDataCountingSpecification(requetsParameters);
            var totalRequest = await _unitOfWork.Repository<Request>().CountAsync(specCount);

            var rounded = Math.Ceiling(Convert.ToDecimal(totalRequest) / Convert.ToDecimal(request.PageSize));
            var totalPages = Convert.ToInt32(rounded);

            var orders = _mapper.Map<IReadOnlyList<RequestVM>>(requests);

            foreach (var item in orders)
            {
                item.LicencePlate = _unitOfWork.Repository<Vehicle>().GetByIdAsync(item.VehicleId).Result.LicencePlate;
                item.Brand = _unitOfWork.Repository<Vehicle>().GetByIdAsync(item.VehicleId).Result.Brand;
                item.Status = _unitOfWork.Repository<StatusVehicle>().GetByIdAsync(item.StatusVehicleId).Result.Name;
                item.StatusRequest = item.StatusRequestId == 0? null : _unitOfWork.Repository<StatusVehicle>().GetByIdAsync(item.StatusRequestId).Result.Name;
                item.TypeRequest = _unitOfWork.Repository<TypeRequest>().GetByIdAsync(item.TypeRequestId).Result.Name;
                item.TypeVisit = item.TypeVisitId != null? _unitOfWork.Repository<TypeVisit>().GetByIdAsync((int)item.TypeVisitId).Result.Name : null;
                item.ProviderId = item.ProviderId == "00000000-0000-0000-0000-000000000000" ? null : item.ProviderId;
                
                try
                {
                    var provider = !String.IsNullOrEmpty(item.ProviderId) ? await _authService.GetUsers(item.ProviderId) : null;
                    item.Provider = provider != null ? provider.FirstOrDefault().Name + " " + provider.FirstOrDefault().LastName : null;
                }
                catch
                {
                    item.Provider = null;
                }
                

                var _spec = new DetailRequestsByIdSpecification(item.Id);
                var detailRequests = await _unitOfWork.Repository<DetailRequest>().GetAllWithSpec(_spec);
                item.DetailRequests = _mapper.Map<List<DetailRequestVM>>(detailRequests);
                
                foreach (var detail in item.DetailRequests)
                {
                    detail.TypeEstimate = detail.TypeEstimateId != null && detail.TypeEstimateId  != 0? _unitOfWork.Repository<TypeEstimate>().GetByIdAsync((int)detail.TypeEstimateId).Result.Name : null;
                    var observations = _unitOfWork.Repository<Observation>().GetAllAsync().Result.Where(x => x.DetailRequestId == detail.Id);
                    detail.Observations = _mapper.Map<List<ObservationVM>>(observations);

                    var ListImages = _unitOfWork.Repository<Image>().GetAllAsync().Result.Where(x => x.DetailRequestId == detail.Id);
                    detail.Images = _mapper.Map<List<ImageVM>>(ListImages);

                    var ListTaxes = _unitOfWork.Repository<DetailRequestTax>().GetAllAsync().Result.Where(x => x.DetailRequestId == detail.Id);
                    detail.Taxes = _mapper.Map<List<DetailRequestTaxVM>>(ListTaxes);

                    foreach (var observation in detail.Observations)
                    {
                        observation.Status = _unitOfWork.Repository<StatusVehicle>().GetByIdAsync((int)observation.StatusVehicleId).Result.Name;
                    }

                    foreach (var tax in detail.Taxes)
                    {
                        var _tax = await _unitOfWork.Repository<Tax>().GetByIdAsync(tax.TaxId);
                        tax.Name = _tax != null? _tax.Name: "";
                    }
                }
                string contraryUser = request.UserSenderId == item.ProviderId ? item.CreatedBy : item.ProviderId;

                try
                {
                    // Crear registro para notificar novedad
                    UploadAlertCommand moduleAlert = new()
                    {
                        UserSenderId = contraryUser,
                        UserAddresseeId = request.UserSenderId,
                        RequestId = item.Id,
                        TypeRequestId = item.TypeRequestId,
                        IsRead = true
                    };
                    await _mediator.Send(moduleAlert);
                }
                catch 
                {
                }

            }
            
            var pagination = new PaginationVM<RequestVM>
            {
                Data = orders,
                Count = totalRequest,
                PageCount = totalPages,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
            };
            return pagination;
        }
    }
}
