namespace Finanzauto.Plaza.Domain.Alfresco;

public class MoveNodeRequest
{
    public Guid TargetParentId { get; init; }

    public MoveNodeRequest(Guid targetParentId)
    {
        TargetParentId = targetParentId;
    }
}
