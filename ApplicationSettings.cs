#region "Version"
/*
▓▓▓[ApplicationSettings.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : Modelo de configuración. Agrega patrones de detección de copias.
'
' Version Mayor : 1
' Version Menor : 0
' Parche        : 2
'
▓▓▓[28/11/2026]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓[v1.0.2]▓▓▓▓▓▓▓
*/
#endregion

using System.Collections.Generic;

namespace OrionDuplicateInspector.Models;

public class ApplicationSettings
{
    #region "Propiedades"

    public string Theme { get; set; } = "Light";
    public string Language { get; set; } = "es-ES";
    public string DefaultView { get; set; } = "List";
    public string ComparisonEngine { get; set; } = "SHA256";
    public bool RecursiveScan { get; set; } = true;
    public bool IncludeHiddenFiles { get; set; }
    public bool IncludeSystemFiles { get; set; }
    public bool ConfirmDelete { get; set; } = true;
    public bool UseRecycleBin { get; set; } = true;
    public int WorkerThreads { get; set; } = 4;
    
    /// <summary>
    /// Define la ubicación del archivo de configuración.
    /// Opciones: "Execution", "System", "Personal".
    /// </summary>
    public string SettingsLocation { get; set; } = "Execution";

    /// <summary>
    /// Patrones separados por comas para identificar nombres de copias.
    /// Ejemplo: "- copia, - Copy, (1), (2)"
    /// </summary>
    public string CopyPatterns { get; set; } = "- copia, - Copy, (1), (2), (3), (4), (5)";

    public List<string> LastFolders { get; set; } = [];
    public ProgressBarSettings ProgressBar { get; set; } = new();

    #endregion
}

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 7.0 (v1.0.2): Patrones de Copias
'     - Añadida propiedad CopyPatterns.
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion