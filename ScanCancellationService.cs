using OrionDuplicateInspector.Contracts;

namespace OrionDuplicateInspector.Services;

/// <summary>
/// Gestiona la cancelación de escaneos.
/// </summary>
public sealed class ScanCancellationService
    : IScanCancellationService
{
    #region "Campos"

    private CancellationTokenSource _cts =
        new();

    #endregion

    #region "Propiedades"

    public CancellationToken Token
        => _cts.Token;

    public bool IsCancellationRequested
        => _cts.IsCancellationRequested;

    #endregion

    #region "Métodos Públicos"

    public void Cancel()
    {
        if (!_cts.IsCancellationRequested)
        {
            _cts.Cancel();
        }
    }

    public void Reset()
    {
        _cts.Dispose();

        _cts = new CancellationTokenSource();
    }

    #endregion
}