using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Application.Specifications.Configurations;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Configurations.Queries.GetConfigurationByKey
{
    public class GetConfigurationByKeyQueryHandler : IRequestHandler<GetConfigurationByKeyQuery, ConfigurationVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetConfigurationByKeyQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ConfigurationVM> Handle(GetConfigurationByKeyQuery request, CancellationToken cancellationToken)
        {
            var spec = new ConfigurationWithSpecification(request.key);
            var configuration = await _unitOfWork.Repository<Configuration>().GetAllWithSpec(spec);
            if (configuration.Count() == 0) throw new NotFoundException($"no se encontraron resultados para la configuracion con key {request.key}");
            
            var configurationVM = _mapper.Map<ConfigurationVM>(configuration.FirstOrDefault());
            
            return configurationVM;
        }
    }
}
