using Finanzauto.Plaza.Application.Features.Shared.VMs;
using MediatR;

namespace Finanzauto.Plaza.Application.Features.Campaigns.Queries.GetCampaignBySlug
{
    public class GetCampaignBySlugQuery : IRequest<CampaignVM>
    {
        public string Slug { get; set; }

        public GetCampaignBySlugQuery(string slug)
        {
            Slug = slug;
        }
    }
}
