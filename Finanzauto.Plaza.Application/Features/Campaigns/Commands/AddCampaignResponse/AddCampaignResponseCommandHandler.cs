using AutoMapper;
using Finanzauto.Plaza.Application.Contracts.Persistence;
using Finanzauto.Plaza.Application.Exceptions;
using Finanzauto.Plaza.Domain;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Campaigns.Commands.AddCampaignResponse
{
    public class AddCampaignResponseCommandHandler : IRequestHandler<AddCampaignResponseCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AddCampaignResponseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<int> Handle(AddCampaignResponseCommand request, CancellationToken cancellationToken)
        {
            var campaign = await _unitOfWork.Repository<Campaign>().GetByIdAsync(request.CampaignId) 
                ?? throw new NotFoundException("No se encontró la campaña");

            var campaignResponse = _mapper.Map<CampaignResponse>(request);
            await _unitOfWork.Repository<CampaignResponse>().AddAsync(campaignResponse);
            return campaignResponse.Id;
        }
    }
}
