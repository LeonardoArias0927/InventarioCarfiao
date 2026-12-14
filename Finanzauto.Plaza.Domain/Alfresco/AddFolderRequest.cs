namespace Finanzauto.Plaza.Domain.Alfresco;

public sealed class AddFolderRequest
{
    public string Name { get; init; }

    public string NodeType { get; init; }

    public AlfrescoFolderProperties? Properties { get; init; }

    private AddFolderRequest(string name)
    {
        Properties = null;
        NodeType = "cm:folder";
        Name = name;
    }

    public static AddFolderRequest Create(string name) => new(name);
}

public sealed class AlfrescoFolderProperties
{
    public string Title { get; init; }

    public string Description { get; init; }
}
