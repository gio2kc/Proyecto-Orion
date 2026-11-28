using OrionDuplicateInspector.Contracts;
using OrionDuplicateInspector.Models;

namespace OrionDuplicateInspector.Services;

public sealed class ScanProgressService
    : IScanProgressService
{
    #region "Eventos"

    public event Action<ScanProgressInfo>? ProgressChanged;

    #endregion

    #region "Métodos Públicos"

    public void Report(
        ScanProgressInfo progress)
    {
        ProgressChanged?.Invoke(progress);
    }

    #endregion
}