namespace OrionDuplicateInspector.Models;

/// <summary>
/// Representa un grupo de archivos duplicados.
/// </summary>
public class DuplicateGroup
{
    #region "Propiedades"

    /// <summary>
    /// Identificador interno.
    /// </summary>
    public Guid GroupId { get; set; }
        = Guid.NewGuid();

    /// <summary>
    /// Hash que identifica el grupo.
    /// </summary>
    public string Hash { get; set; }
        = string.Empty;

    /// <summary>
    /// Tamaño compartido por todo el grupo.
    /// </summary>
    public long Size { get; set; }

    /// <summary>
    /// Archivos pertenecientes al grupo.
    /// </summary>
    public List<FileItem> Files { get; set; }
        = [];

    /// <summary>
    /// Cantidad de archivos duplicados.
    /// </summary>
    public int Count
        => Files.Count;

    #endregion
}