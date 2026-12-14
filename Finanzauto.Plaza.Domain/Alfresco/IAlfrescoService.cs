using Finanzauto.Plaza.Domain.Common;

namespace Finanzauto.Plaza.Domain.Alfresco;

/// <summary>
///     Interfaz para el servicio de Alfresco.
/// </summary>
public interface IAlfrescoService
{
    /// <summary>
    ///     Obtiene un nodo de Alfresco de forma asincrónica.
    /// </summary>
    /// <param name="nodeId">
    ///     El ID del nodo.
    /// </param>
    /// <returns>
    ///     La respuesta del nodo.
    /// </returns>
    Task<Result<NodeResponse>> GetNodeAsync(Guid nodeId);

    /// <summary>
    ///     Carga un archivo en Alfresco de forma asincrónica.
    /// </summary>
    /// <param name="stream">
    ///     Bufer de datos leidos.
    /// </param>
    /// <param name="fileName">
    ///     El nombre del archivo.
    /// </param>
    /// <param name="contentType">
    ///     El tipo de contenido del archivo.
    /// </param>
    /// <param name="nodeId">
    ///     El ID del nodo alfresco.
    /// </param>
    /// <returns>
    ///     La respuesta de la carga del archivo.
    /// </returns>
    Task<Result<AddFileResponse>> UploadFileAsync(
        Stream stream,
        string fileName,
        string originalName,
        string contentType,
        Guid? nodeId = default,
        string? relativePath = null);

    /// <summary>
    ///     Crea un enlace compartido (público y con vencimiento) para el contenido de un nodo.
    /// </summary>
    /// <param name="nodeId">
    ///     El ID del nodo.
    /// </param>
    /// <param name="expiresAt">
    ///     Fecha de vencimiento del enlace.
    /// </param>
    /// <returns>
    ///     La URL pública del contenido.
    /// </returns>
    Task<Result<string>> GetSharedLinkUrlAsync(Guid nodeId, DateTimeOffset expiresAt);

    /// <summary>
    ///     Agrega una carpeta en Alfresco de forma asincrónica.
    /// </summary>
    /// <param name="request">
    ///     La solicitud de la carpeta.
    /// </param>
    /// <returns>
    ///     La respuesta de la creación de la carpeta.
    /// </returns>
    Task<AddFolderResponse?> AddFolderAsync(AddFolderRequest request, Guid? nodeId = default);

    /// <summary>
    ///     Descarga un archivo de Alfresco de forma asincrónica.
    /// </summary>
    /// <param name="nodeId">
    ///     El ID del nodo.
    /// </param>
    /// <returns>
    ///     La respuesta http de la descarga del archivo.
    /// </returns>
    Task<Result<byte[]>> DownloadFileAsync(Guid nodeId);

    /// <summary>
    ///     Elimina un nodo o archivo de Alfresco de forma asincrónica.
    /// </summary>
    /// <param name="nodeId">
    ///     El ID del nodo.
    /// </param>
    Task DeleteNodeAsync(Guid nodeId);

    /// <summary>
    ///     Carga un documento pdf en Alfresco de forma asincrónica.
    /// </summary>
    /// <param name="stream">
    ///     Bufer de datos leidos.
    /// </param>
    /// <param name="fileName">
    ///     El nombre del archivo.
    /// </param>
    /// <param name="nodeId">
    ///     El ID del nodo alfresco.
    /// </param>
    Task<Result<AddFileResponse>> UploadPdfAsync(Stream stream, string fileName, string originalName, Guid? nodeId);

    /// <summary>
    ///     Mueve un nodo de Alfresco a un nuevo padre de forma asincrónica.
    /// </summary>
    /// <param name="nodeId">
    ///     El ID del nodo a mover.
    /// </param>
    /// <param name="targetParentId">
    ///     El ID del nuevo padre.
    /// </param>
    /// <returns>
    ///     La respuesta del movimiento del nodo.
    /// </returns>
    Task<NodeResponse> MoveNodeAsync(Guid nodeId, Guid targetParentId);

    /// <summary>
    ///     Reemplaza el contenido de un archivo en Alfresco de forma asincrónica.
    /// </summary>
    /// <param name="stream">
    ///     Bufer de datos
    /// </param>
    /// <param name="majorVersion">
    ///     Indica si la actualización del archivo debe ser considerada una actualización de versión mayor o menor.
    /// </param>
    /// <param name="comment">
    ///     Comentario de actualización
    /// </param>
    Task<Result<AddFileResponse>> ReplaceFileContentAsync(
         Stream stream,
         string fileName,
         string contentType,
         Guid nodeId,
         bool majorVersion,
         string? comment = null);
}
