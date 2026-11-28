namespace OrionDuplicateInspector.Contracts;

/// <summary>
/// Gestiona la cancelación
/// de procesos de escaneo.
/// </summary>
public interface IScanCancellationService
{
    #region "Propiedades"

    /// <summary>
    /// Token compartido de cancelación.
    /// </summary>
    CancellationToken Token { get; }

    /// <summary>
    /// Indica si existe
    /// una cancelación activa.
    /// </summary>
    bool IsCancellationRequested { get; }

    #endregion

    #region "Métodos"

    /// <summary>
    /// Solicita la cancelación.
    /// </summary>
    void Cancel();

    /// <summary>
    /// Reinicia el servicio.
    /// </summary>
    void Reset();

    #endregion
}