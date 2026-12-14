namespace Finanzauto.Plaza.Domain.Alfresco;

public sealed record SharedLinkRequest(Guid NodeId, string ExpiresAt);

public sealed record SharedLinkResponse(SharedLinkEntry Entry);

public sealed record SharedLinkEntry(string Id, Guid NodeId, string? ExpiresAt);
