#region "Version"
/*
▓▓▓[SettingsService.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : Gestión completa de configuración con rutas dinámicas.
' Principios    : KISS, YAGNI, DRY, Modularidad Estándar 2026
'
' Version Mayor : 1
' Version Menor : 0
' Parche        : 2
'
' Autor         : Giovanny Caldera
' Licencia      : Licencia Original "2026"
'
▓▓▓[28/11/2026]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓[v1.0.2]▓▓▓▓▓▓▓
*/
#endregion

using System;
using System.IO;
using System.Text.Json;

using OrionDuplicateInspector.Contracts;
using OrionDuplicateInspector.Models;

namespace OrionDuplicateInspector.Services;

public class SettingsService : ISettingsService
{
    #region "Constantes"

    private const string SettingsFileName = "settings.json";

    #endregion

    #region "Campos"

    private readonly JsonStorageService _jsonStorage = new();

    #endregion

    #region "Métodos Públicos"

    public ApplicationSettings Load()
    {
        // Intentar cargar desde la ubicación por defecto (ejecución) o AppData
        string bootstrapPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SettingsFileName);
        
        // Si no está en ejecución, buscar en AppData como fallback inicial
        if (!File.Exists(bootstrapPath))
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            bootstrapPath = Path.Combine(appData, "OrionDuplicateInspector", SettingsFileName);
        }

        try
        {
            ApplicationSettings? settings = _jsonStorage.Load<ApplicationSettings>(bootstrapPath);
            
            if (settings != null)
            {
                // Si la configuración se movió a otra carpeta, intentar cargar desde allí
                string realPath = ResolveSettingsPath(settings.SettingsLocation);
                if (realPath != bootstrapPath && File.Exists(realPath))
                {
                    var realSettings = _jsonStorage.Load<ApplicationSettings>(realPath);
                    if (realSettings != null) return realSettings;
                }
                return settings;
            }
        }
        catch (JsonException) { /* Ignorar archivo corrupto */ }
        catch (IOException) { /* Ignorar error de acceso */ }

        ApplicationSettings defaults = new();
        Save(defaults); // Guarda en la ruta por defecto (Execution)
        return defaults;
    }

    public void Save(ApplicationSettings settings)
    {
        string path = ResolveSettingsPath(settings.SettingsLocation);
        
        try
        {
            _jsonStorage.Save(path, settings);
        }
        catch (UnauthorizedAccessException)
        {
            // Fallback a AppData si no hay permisos (ej: carpeta de sistema)
            string fallback = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OrionDuplicateInspector", SettingsFileName);
            _jsonStorage.Save(fallback, settings);
        }
    }

    #endregion

    #region "Métodos Privados"

    private string ResolveSettingsPath(string location)
    {
        string folder = location switch
        {
            "System" => Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "Personal" => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            _ => AppDomain.CurrentDomain.BaseDirectory // "Execution" por defecto
        };

        return Path.Combine(folder, "OrionDuplicateInspector", SettingsFileName);
    }

    #endregion
}

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 6.1 (v1.0.2): Resolución de Rutas Dinámicas
'     - Añadido ResolveSettingsPath según SettingsLocation.
'     - Manejo de UnauthorizedAccessException para carpetas de sistema.
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion