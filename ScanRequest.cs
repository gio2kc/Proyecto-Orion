namespace OrionDuplicateInspector.Models;

/// <summary>
/// Solicitud enviada al motor de escaneo.
/// </summary>
public sealed class ScanRequest
{
    #region "Propiedades"

    public List<string> Folders { get; set; }
        = [];

    public string ExtensionFilter { get; set; }
        = "*.*";

    public bool RecursiveScan { get; set; }
        = true;

    public long? MinimumSize { get; set; }

    public long? MaximumSize { get; set; }

    public DateTime? ModifiedFrom { get; set; }

    public DateTime? ModifiedTo { get; set; }

    public bool IncludeHiddenFiles { get; set; }

    public bool IncludeSystemFiles { get; set; }

    #endregion
}