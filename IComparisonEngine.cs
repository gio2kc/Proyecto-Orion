namespace OrionDuplicateInspector.Contracts;

/// <summary>
/// Define un motor de cálculo
/// utilizado para identificar duplicados.
/// </summary>
public interface IComparisonEngine
{
    #region "Propiedades"

    /// <summary>
    /// Nombre del algoritmo.
    /// </summary>
    string Name { get; }

    #endregion

    #region "Métodos"

    /// <summary>
    /// Calcula el hash del archivo.
    /// </summary>
    /// <param name="filePath">
    /// Ruta completa del archivo.
    /// </param>
    Task<string> CalculateHashAsync(
        string filePath);

    #endregion
}