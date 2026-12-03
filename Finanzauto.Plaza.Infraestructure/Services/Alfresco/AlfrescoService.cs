using Finanzauto.Plaza.Domain.Alfresco;
using Finanzauto.Plaza.Domain.Common;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Refit;

namespace Finanzauto.Plaza.Infrastructure.Services.Alfresco;

public class AlfrescoService : IAlfrescoService
{
    private readonly IAlfrescoClient _alfrescoClient;
    private readonly ILogger<AlfrescoService> _logger;
    private readonly AlfrescoSettings _alfrescoSettings;
    private const string contentNodeType = "cm:content";

    public AlfrescoService(
        IAlfrescoClient alfrescoClient,
        ILogger<AlfrescoService> logger,
        IOptions<AlfrescoSettings> options)
    {
        _alfrescoClient = alfrescoClient;
        _logger = logger;
        _alfrescoSettings = options.Value;
    }

    public async Task<AddFolderResponse?> AddFolderAsync(AddFolderRequest request, Guid? nodeId = default)
    {
        try
        {
            return await _alfrescoClient.AddFolder(nodeId ?? _alfrescoSettings.Node!.Value, request);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating folder in Alfresco. Node ID: {NodeId}", nodeId);
            return null;
        }
    }

    public async Task<Result<byte[]>> DownloadFileAsync(Guid nodeId)
    {
        try
        {
            HttpResponseMessage response = await _alfrescoClient.DownloadFile(nodeId);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while downloading file from Alfresco. Node ID: {NodeId}", nodeId);
            return Error.InternalServerError("Error when downloading file from Alfresco");
        }
    }

    public async Task<Result<NodeResponse>> GetNodeAsync(Guid nodeId)
    {
        try
        {
            return await _alfrescoClient.GetNode(nodeId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting node from Alfresco. Node ID: {NodeId}", nodeId);
            return Error.InternalServerError("Error when getting node from Alfresco");
        }
    }

    public async Task<Result<AddFileResponse>> UploadFileAsync(
        Stream stream,
        string fileName,
        string originalName,
        string contentType,
        Guid? nodeId = default,
        string? relativePath = null)
    {
        var parentNodeId = nodeId ?? _alfrescoSettings.Node!.Value;
        try
        {
            var streamPart = new StreamPart(stream, fileName, contentType);

            if (string.IsNullOrWhiteSpace(relativePath))
                return await _alfrescoClient.UploadFile(streamPart, fileName, originalName, contentNodeType, parentNodeId);

            return await _alfrescoClient.UploadFileToPath(streamPart, fileName, originalName, contentNodeType, relativePath, parentNodeId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while uploading file to Alfresco. Parent Node ID: {ParentNodeId}, Path: {RelativePath}", parentNodeId, relativePath);
            return Error.InternalServerError("Error when uploading file to Alfresco");
        }
    }

    public async Task<Result<AddFileResponse>> UploadPdfAsync(Stream stream, string fileName, string originalName, Guid? nodeId)
        => await UploadFileAsync(stream, $"{fileName}.pdf", originalName, "application/pdf", nodeId);

    public async Task<Result<string>> GetSharedLinkUrlAsync(Guid nodeId, DateTimeOffset expiresAt)
    {
        try
        {
            var response = await _alfrescoClient.CreateSharedLink(
                new SharedLinkRequest(nodeId, expiresAt.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'+0000'")));

            return $"{_alfrescoSettings.Url.TrimEnd('/')}/shared-links/{response.Entry.Id}/content";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating shared link in Alfresco. Node ID: {NodeId}", nodeId);
            return Error.InternalServerError("Error when creating shared link in Alfresco");
        }
    }

    public async Task DeleteNodeAsync(Guid nodeId)
    {
        HttpResponseMessage response = await _alfrescoClient.DeleteNode(nodeId);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return;
        }
        response.EnsureSuccessStatusCode();
    }

    public async Task<NodeResponse> MoveNodeAsync(Guid nodeId, Guid targetParentId)
        => await _alfrescoClient.MoveNode(nodeId, new MoveNodeRequest(targetParentId));

    public async Task<Result<AddFileResponse>> ReplaceFileContentAsync(
        Stream stream,
        string fileName,
        string contentType,
        Guid nodeId,
        bool majorVersion,
        string? comment = null)
    {
        try
        {
            return await _alfrescoClient.ReplaceFileContent(
                nodeId,
                new StreamPart(stream, fileName, contentType),
                majorVersion,
                comment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while replacing file content in Alfresco. Node ID: {NodeId}", nodeId);
            return Error.InternalServerError("Error when replacing file content in Alfresco");
        }
    }
}
