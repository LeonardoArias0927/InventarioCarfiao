namespace Finanzauto.Plaza.Domain.Alfresco;

public sealed record NodeResponse(
    Entry Entry
);

public record AddFolderResponse(
    Entry Entry
);

public record User(
    string Id,
    string DisplayName
);

public record class AddFileResponse(
     Entry Entry
);

public record Content(
    string MimeType,
    string MimeTypeName,
    int SizeInBytes,
    string Encoding
);

public record Properties(
    string VersionLabel,
    string VersionType
);

public record Entry(
    List<string> AspectNames,
    string CreatedAt,
    bool IsFolder,
    bool IsFile,
    User CreatedByUser,
    string ModifiedAt,
    User ModifiedByUser,
    string Name,
    Guid Id,
    string NodeType,
    string ParentId,
    Content? Content,
    Properties? Properties
);
