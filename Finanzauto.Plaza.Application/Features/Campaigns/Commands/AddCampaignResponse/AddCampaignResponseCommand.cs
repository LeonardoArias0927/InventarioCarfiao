using MediatR;

namespace Finanzauto.Plaza.Application.Features.Campaigns.Commands.AddCampaignResponse
{
    public class AddCampaignResponseCommand : IRequest<int>
    {
        public int? CampaignId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
    }
}
