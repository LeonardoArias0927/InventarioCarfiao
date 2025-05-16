using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Application.Features.Shared.VMs;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Campaigns.Queries.GetCampaignBySlug
{
    public class GetCampaignBySlugQueryHandler : IRequestHandler<GetCampaignBySlugQuery, CampaignVM>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetCampaignBySlugQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CampaignVM> Handle(GetCampaignBySlugQuery request, CancellationToken cancellationToken)
        {
            var campaigns = await _unitOfWork.Repository<Campaign>().GetAsync(c => c.Slug == request.Slug);
            if (!campaigns.Any() || campaigns == null)
                throw new NotFoundException("No se encontró la campaña");

            var campaign = campaigns.FirstOrDefault();
            return _mapper.Map<CampaignVM>(campaign);
        }
    }
}
