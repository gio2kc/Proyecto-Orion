#region "Version"
/*
▓▓▓[ThemeService.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : Gestión de temas. Escanea carpeta Themes y genera defaults.
' Principios    : KISS, YAGNI, DRY, Modularidad Estándar 2026
'
' Version Mayor : 1
' Version Menor : 1
' Parche        : 0
'
' Autor         : Giovanny Caldera
' Licencia      : Licencia Original "2026"
'
▓▓▓[28/11/2026]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓[v1.1.0]▓▓▓▓▓▓▓
*/
#endregion

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using OrionDuplicateInspector.Contracts;

namespace OrionDuplicateInspector.Services;

public sealed class ThemeService : IThemeService
{
    #region "Constantes"

    private const string ThemesFolderName = "Themes";

    #endregion

    #region "Propiedades"

    private static string ThemesDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ThemesFolderName);

    #endregion

    #region "Métodos Públicos"

    /// <summary>
    /// Escanea la carpeta Themes y devuelve los nombres de los temas disponibles.
    /// </summary>
    public List<string> GetAvailableThemes()
    {
        if (!Directory.Exists(ThemesDirectory))
            Directory.CreateDirectory(ThemesDirectory);

        var files = Directory.GetFiles(ThemesDirectory, "*Theme.xaml");
        var themes = files.Select(Path.GetFileNameWithoutExtension)
                          .Select(name => name?.Replace("Theme", ""))
                          .Where(name => !string.IsNullOrEmpty(name))
                          .ToList();

        return themes.Count > 0 ? themes! : ["Light", "Dark"];
    }

    /// <summary>
    /// Crea los archivos de tema por defecto si no existen en el disco.
    /// </summary>
    public void EnsureDefaultThemes()
    {
        if (!Directory.Exists(ThemesDirectory))
            Directory.CreateDirectory(ThemesDirectory);

        CreateThemeFileIfNotExists("LightTheme.xaml", GetLightThemeXml());
        CreateThemeFileIfNotExists("DarkTheme.xaml", GetDarkThemeXml());
    }

    public void ApplyTheme(string themeName)
    {
        if (Application.Current == null) return;

        // Si el tema está vacío o no es válido, forzar Light
        if (string.IsNullOrWhiteSpace(themeName))
            themeName = "Light";

        string filePath = Path.Combine(ThemesDirectory, $"{themeName}Theme.xaml");

        // Si el archivo no existe, intentar con Light como fallback
        if (!File.Exists(filePath))
        {
            filePath = Path.Combine(ThemesDirectory, "LightTheme.xaml");
            if (!File.Exists(filePath)) return; // Sin temas, usa colores de Windows por defecto
        }

        var dictionaries = Application.Current.Resources.MergedDictionaries;
        
        // Quitar el tema anterior
        var existingTheme = dictionaries.FirstOrDefault(d => 
            d.Source != null && 
            d.Source.OriginalString.Contains("Theme.xaml"));

        if (existingTheme != null)
            dictionaries.Remove(existingTheme);

        try
        {
            var newTheme = new ResourceDictionary
            {
                Source = new Uri(filePath, UriKind.Absolute)
            };
            dictionaries.Add(newTheme);
        }
        catch (Exception)
        {
            // Ignorar errores de formato en el XAML
        }
    }

    #endregion

    #region "Métodos Privados"

    private static void CreateThemeFileIfNotExists(string fileName, string content)
    {
        string fullPath = Path.Combine(ThemesDirectory, fileName);
        if (!File.Exists(fullPath))
        {
            File.WriteAllText(fullPath, content);
        }
    }

    private static string GetLightThemeXml() => @"
<ResourceDictionary xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"">
    <SolidColorBrush x:Key=""WindowBackgroundBrush"" Color=""#FFFFFF""/>
    <SolidColorBrush x:Key=""PanelBackgroundBrush"" Color=""#F5F5F5""/>
    <SolidColorBrush x:Key=""TextPrimaryBrush"" Color=""#222222""/>
    <SolidColorBrush x:Key=""TextSecondaryBrush"" Color=""#555555""/>
    <SolidColorBrush x:Key=""BorderBrush"" Color=""#CCCCCC""/>
    <SolidColorBrush x:Key=""AccentBrush"" Color=""#0078D7""/>
    <SolidColorBrush x:Key=""DangerBrush"" Color=""#DC3545""/>
    <SolidColorBrush x:Key=""RowAltBrush1"" Color=""#FAFAFA""/>
    <SolidColorBrush x:Key=""RowAltBrush2"" Color=""#F0F0F0""/>
    <SolidColorBrush x:Key=""GroupHeaderBrush1"" Color=""#E3F2FD""/>
    <SolidColorBrush x:Key=""GroupHeaderBrush2"" Color=""#FCE4EC""/>
    <Style TargetType=""CheckBox""><Setter Property=""Foreground"" Value=""{DynamicResource TextPrimaryBrush}""/></Style>
    <Style TargetType=""RadioButton""><Setter Property=""Foreground"" Value=""{DynamicResource TextPrimaryBrush}""/></Style>
    <Style TargetType=""TextBlock""><Setter Property=""Foreground"" Value=""{DynamicResource TextPrimaryBrush}""/></Style>
    <Style TargetType=""ComboBox""><Setter Property=""Foreground"" Value=""{DynamicResource TextPrimaryBrush}""/><Setter Property=""Background"" Value=""{DynamicResource WindowBackgroundBrush}""/></Style>
</ResourceDictionary>";

    private static string GetDarkThemeXml() => @"
<ResourceDictionary xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"">
    <SolidColorBrush x:Key=""WindowBackgroundBrush"" Color=""#1E1E1E""/>
    <SolidColorBrush x:Key=""PanelBackgroundBrush"" Color=""#2D2D30""/>
    <SolidColorBrush x:Key=""TextPrimaryBrush"" Color=""#FFFFFF""/>
    <SolidColorBrush x:Key=""TextSecondaryBrush"" Color=""#AAAAAA""/>
    <SolidColorBrush x:Key=""BorderBrush"" Color=""#3E3E42""/>
    <SolidColorBrush x:Key=""AccentBrush"" Color=""#0078D7""/>
    <SolidColorBrush x:Key=""DangerBrush"" Color=""#E53E3E""/>
    <SolidColorBrush x:Key=""RowAltBrush1"" Color=""#252526""/>
    <SolidColorBrush x:Key=""RowAltBrush2"" Color=""#1E1E1E""/>
    <SolidColorBrush x:Key=""GroupHeaderBrush1"" Color=""#1A3A5C""/>
    <SolidColorBrush x:Key=""GroupHeaderBrush2"" Color=""#4A1C2C""/>
    <Style TargetType=""CheckBox""><Setter Property=""Foreground"" Value=""{DynamicResource TextPrimaryBrush}""/></Style>
    <Style TargetType=""RadioButton""><Setter Property=""Foreground"" Value=""{DynamicResource TextPrimaryBrush}""/></Style>
    <Style TargetType=""TextBlock""><Setter Property=""Foreground"" Value=""{DynamicResource TextPrimaryBrush}""/></Style>
    <Style TargetType=""ComboBox""><Setter Property=""Foreground"" Value=""{DynamicResource TextPrimaryBrush}""/><Setter Property=""Background"" Value=""{DynamicResource WindowBackgroundBrush}""/></Style>
</ResourceDictionary>";

    #endregion
}

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 7.0 (v1.1.0): Gestión física de temas
'     - EnsureDefaultThemes crea LightTheme y DarkTheme en disco.
'     - GetAvailableThemes lee el directorio y devuelve lista de temas.
'     - ApplyTheme usa ruta absoluta.
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion