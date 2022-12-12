using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Identity;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Images;
using Finanzauto.Plaza.Application.Specifications.Requests;
using Finanzauto.Plaza.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Features.TypeRequests.Queries.GetUserTypeRequestsQuery
{
    public class GetUserTypeRequestsQueryHandler : IRequestHandler<GetUserTypeRequestsQuery, List<UserTypeRequestVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthService _authService;

        public GetUserTypeRequestsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IAuthService authService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authService = authService;
        }

        public async Task<List<UserTypeRequestVM>> Handle(GetUserTypeRequestsQuery request, CancellationToken cancellationToken)
        {
            var spec = new UserTypeRequestsByIdSpecification(request.UserId);
            var userTypeRequest = await _unitOfWork.Repository<UserTypeRequest>().GetAllWithSpec(spec);
            if (!userTypeRequest.Any()) throw new NotFoundException("No hay tipos de ordenes asociados a usuarios");
            
            var userTypeRequestVMs = _mapper.Map<List<UserTypeRequestVM>>(userTypeRequest);

            foreach (var item in userTypeRequestVMs)
            {
                item.UserName = _authService.GetUsers(item.UserId).Result.FirstOrDefault().Name
                    + " " + _authService.GetUsers(item.UserId).Result.FirstOrDefault().LastName;
                item.TypeRequest = _unitOfWork.Repository<TypeRequest>().GetByIdAsync(item.TypeRequestId).Result.Name;
            }
            return userTypeRequestVMs;
        }
    }
}
