namespace Finanzauto.Plaza.Application.Features.Shared.VMs
{
    public class RequestDetailVM
    {
        public int? RequestId { get; set; }
        public int? RequestDetailId { get; set; }

        public RequestDetailVM(int? requestId, int? requestDetailId)
        {
            RequestId = requestId;
            RequestDetailId = requestDetailId;
        }
    }
}
