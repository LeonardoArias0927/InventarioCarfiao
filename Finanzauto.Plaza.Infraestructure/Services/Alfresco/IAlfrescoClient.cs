using Finanzauto.Plaza.Domain.Alfresco;

using Refit;

namespace Finanzauto.Plaza.Infrastructure.Services.Alfresco;

/// <summary>
/// Interfaz para el cliente de Alfresco.
/// </summary>
public interface IAlfrescoClient
{
    /// <summary>
    /// Sube un archivo al nodo/carpeta padre especificado en Alfresco.
    /// </summary>
    /// <param name="file">El archivo a subir.</param>
    /// <param name="nodeType">El tipo de nodo.</param>
    /// <param name="parentNodeId">El ID del nodo padre.</param>
    /// <returns>La respuesta de agregar archivo.</returns>
    [Multipart]
    [Post("/nodes/{parentNodeId}/children")]
    Task<AddFileResponse> UploadFile(
       [AliasAs("filedata")] StreamPart file,
       [AliasAs("name")] string name,
       [AliasAs("cm:title")] string title,
       [AliasAs("nodeType")] string nodeType,
       Guid parentNodeId,
       [AliasAs("overwrite")] bool overwrite = true);

    /// <summary>
    /// Sube un archivo dentro de la ruta relativa indicada (Alfresco crea las carpetas que no existan).
    /// </summary>
    [Multipart]
    [Post("/nodes/{parentNodeId}/children")]
    Task<AddFileResponse> UploadFileToPath(
       [AliasAs("filedata")] StreamPart file,
       [AliasAs("name")] string name,
       [AliasAs("cm:title")] string title,
       [AliasAs("nodeType")] string nodeType,
       [AliasAs("relativePath")] string relativePath,
       Guid parentNodeId,
       [AliasAs("overwrite")] bool overwrite = true);

    /// <summary>
    /// Crea un enlace compartido para el contenido de un nodo.
    /// </summary>
    [Post("/shared-links")]
    Task<SharedLinkResponse> CreateSharedLink([Body] SharedLinkRequest request);


    /// <summary>
    /// Agrega una carpeta al nodo padre especificado en Alfresco.
    /// </summary>
    /// <param name="parentNodeId">El ID del nodo padre.</param>
    /// <param name="request">La solicitud de agregar carpeta.</param>
    /// <returns>La respuesta de agregar carpeta.</returns>
    [Post("/nodes/{parentNodeId}/children")]
    Task<AddFolderResponse> AddFolder(Guid parentNodeId, [Body] AddFolderRequest request);

    /// <summary>
    /// Obtiene la información de un nodo en Alfresco.
    /// </summary>
    /// <param name="nodeId">El ID del nodo.</param>
    /// <returns>La respuesta del nodo.</returns>
    [Get("/nodes/{nodeId}")]
    Task<NodeResponse> GetNode(Guid nodeId);

    /// <summary>
    /// Descarga un archivo desde Alfresco.
    /// </summary>
    /// <param name="nodeId">El ID del nodo.</param>
    /// <returns>La respuesta de la descarga del archivo.</returns>
    [Get("/nodes/{nodeId}/content")]
    Task<HttpResponseMessage> DownloadFile(Guid nodeId);

    /// <summary>
    /// Elimina un nodo (carpeta o archivo) en Alfresco.
    /// </summary>
    /// <param name="nodeId">El ID del nodo a eliminar.</param>
    /// <returns>La respuesta de la eliminación del nodo.</returns>
    [Delete("/nodes/{nodeId}")]
    Task<HttpResponseMessage> DeleteNode(Guid nodeId);

    /// <summary>
    /// Mueve un nodo (archivo o carpeta) a un nodo padre específico en Alfresco.
    /// </summary>
    /// <param name="nodeId">El ID del nodo a mover.</param>
    /// <param name="request">La solicitud de mover nodo.</param>
    /// <returns>La respuesta de mover nodo.</returns>
    [Post("/nodes/{nodeId}/move")]
    Task<NodeResponse> MoveNode(Guid nodeId, [Body] MoveNodeRequest request);

    /// <summary>
    /// Reemplaza el contenido de un archivo en Alfresco.
    /// </summary>
    /// <param name="nodeId">El ID del nodo del archivo.</param>
    /// <param name="file">El nuevo contenido del archivo.</param>
    /// <param name="majorVersion">Indica si es una actualización de versión mayor.</param>
    /// <param name="comment">Comentario sobre el cambio.</param>
    /// <returns>La respuesta de la actualización del archivo.</returns>
    [Put("/nodes/{nodeId}/content")]
    Task<AddFileResponse> ReplaceFileContent(
        Guid nodeId,
        [AliasAs("filedata")] StreamPart file,
        [AliasAs("majorVersion")] bool majorVersion,
        [AliasAs("comment")] string? comment = default);
}
