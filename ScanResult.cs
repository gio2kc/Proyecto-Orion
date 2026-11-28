namespace OrionDuplicateInspector.Models;

/// <summary>
/// Resultado final del escaneo.
/// </summary>
public sealed class ScanResult
{
    #region "Propiedades"

    public bool WasCancelled { get; set; }

    public long FilesScanned { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public TimeSpan Duration { get; set; }

    public List<DuplicateGroup> DuplicateGroups
        { get; set; } = [];

    #endregion
}