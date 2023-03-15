using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Identity;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Features.Requests.Queries.GetRequestsByFilters;
using Finanzauto.Plaza.Application.Features.Shared.Queries;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Requests;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.Requests.Queries.GetStatusRequestGPS
{
    public class GetStatusRequestGPSQueryHandler : IRequestHandler<GetStatusRequestGPSQuery, StatusVehicleVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetStatusRequestGPSQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<StatusVehicleVM> Handle(GetStatusRequestGPSQuery request, CancellationToken cancellationToken)
        {
            var requetsParameters = _mapper.Map<RequestsWithRelatedDataSpecificationParams>(request);
                requetsParameters.Sort = "CreatedDateDesc";

            var spec = new RequestsWithRelatedDataSpecification(requetsParameters);
            var requests = await _unitOfWork.Repository<Request>().GetAllWithSpec(spec);

            if (requests is null || !requests.Any())
                return new StatusVehicleVM() { Name = "GPSNoInstalled" };

            var requestGPS = requests.Where(x => x.TypeRequestId == 5 || x.TypeRequestId == 6 || x.TypeRequestId == 4).OrderByDescending(x => x.CreatedDate).ToList();

            //Sin solicitudes de instalacion de GPS
            if(requestGPS is null || !requestGPS.Any())
                return new StatusVehicleVM() { Name = "GPSNoInstalled" };

            //Proceso - Activacion GPS
            if ((requestGPS[0].StatusRequestId == 15 || requestGPS[0].StatusRequestId == 12) && requestGPS[0].TypeRequestId == 4)
                return new StatusVehicleVM() { Name = "instalationProcess" };


            //Completado - Activacion GPS
            if (requestGPS[0].StatusRequestId == 14 && requestGPS[0].TypeRequestId ==5 ) 
                return new StatusVehicleVM() { Name = "active" };

            //Completado - Desactivacion GPS
            if (requestGPS[0].StatusRequestId == 14 && (requestGPS[0].TypeRequestId == 6 || requestGPS[0].TypeRequestId == 4)) 
                return new StatusVehicleVM() { Name = "inactive" };
            
            //Proceso - Activacion GPS
            if ((requestGPS[0].StatusRequestId == 15 || requestGPS[0].StatusRequestId == 12)  && requestGPS[0].TypeRequestId == 5) 
                return new StatusVehicleVM() { Name = "activationProcess" };

            //Proceso - Desactivacion GPS
            if ((requestGPS[0].StatusRequestId == 15 || requestGPS[0].StatusRequestId == 12) && requestGPS[0].TypeRequestId == 6) 
                return new StatusVehicleVM() { Name = "inactivationProcess" };

            return new StatusVehicleVM();   
        }
    }
}
