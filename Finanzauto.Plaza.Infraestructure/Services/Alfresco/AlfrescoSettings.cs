using System.ComponentModel.DataAnnotations;

namespace Finanzauto.Plaza.Infrastructure.Services.Alfresco;

/// <summary>
/// Configuración para la integración con Alfresco (sección AlfrescoSettings, mismas llaves que Atenea).
/// </summary>
public sealed class AlfrescoSettings
{
    /// <summary>
    /// URL base de la API pública de Alfresco.
    /// </summary>
    [Required]
    public string Url { get; init; } = null!;

    public int? TimeOutInSeconds { get; init; }

    /// <summary>
    /// Nombre de usuario.
    /// </summary>
    [Required]
    public string? Username { get; init; } = null!;

    /// <summary>
    /// Contraseña.
    /// </summary>
    [Required]
    public string? Password { get; init; } = null!;

    /// <summary>
    /// ID del nodo (carpeta) raíz de Alfresco.
    /// </summary>
    [Required]
    public Guid? Node { get; init; } = null!;
}
