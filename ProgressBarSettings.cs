namespace OrionDuplicateInspector.Models;

/// <summary>
/// Configuración visual de la barra de progreso.
/// </summary>
public sealed class ProgressBarSettings
{
    #region "Propiedades"

    public string BackgroundColor { get; set; }
        = "#404040";

    public string ForegroundColor { get; set; }
        = "#00C853";

    public string BorderColor { get; set; }
        = "#707070";

    public double BorderThickness { get; set; }
        = 1;

    public double Height { get; set; }
        = 20;

    public double Width { get; set; }
        = 300;

    public double CornerRadius { get; set; }
        = 6;

    public bool EnableAnimation { get; set; }
        = true;

    public bool ShowPercentage { get; set; }
        = true;

    public bool ShowElapsedTime { get; set; }
        = true;

    #endregion
}