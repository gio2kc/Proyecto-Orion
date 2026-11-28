using OrionDuplicateInspector.Models;

namespace OrionDuplicateInspector.Contracts;

/// <summary>
/// Define la comunicación de progreso
/// entre servicios y la interfaz gráfica.
/// </summary>
public interface IScanProgressService
{
    #region "Eventos"

    /// <summary>
    /// Notifica cambios de progreso.
    /// </summary>
    event Action<ScanProgressInfo>?
        ProgressChanged;

    #endregion

    #region "Métodos"

    /// <summary>
    /// Envía información de progreso.
    /// </summary>
    /// <param name="progressInfo">
    /// Estado actual del escaneo.
    /// </param>
    void Report(
        ScanProgressInfo progressInfo);

    #endregion
}
