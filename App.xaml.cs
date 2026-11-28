#region "Version"
/*
▓▓▓[App.xaml.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : Punto de entrada. Genera temas y carga el guardado.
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

using System.Windows;
using OrionDuplicateInspector.Services;

namespace OrionDuplicateInspector;

public partial class App : Application
{
    #region "Eventos"

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var themeService = new ThemeService();
        
        // 1. Asegurar que los temas existan en el disco
        themeService.EnsureDefaultThemes();

        // 2. Cargar configuración y aplicar tema
        var settingsService = new SettingsService();
        var settings = settingsService.Load();
        
        // Si no hay tema, aplicar "Light" por defecto
        string themeToApply = string.IsNullOrWhiteSpace(settings.Theme) ? "Light" : settings.Theme;
        themeService.ApplyTheme(themeToApply);
    }

    #endregion
}

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 7.0 (v1.0.2): Inicialización
'     - Invoca EnsureDefaultThemes y aplica Light por defecto.
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion