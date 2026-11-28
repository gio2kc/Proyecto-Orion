#region "Version"
/*
▓▓▓[OptionsViewModel.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : ViewModel para Opciones. Añade CopyPatterns.
'
' Version Mayor : 1
' Version Menor : 0
' Parche        : 7
'
▓▓▓[28/11/2026]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓[v1.0.7]▓▓▓▓▓▓▓
*/
#endregion

using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

using OrionDuplicateInspector.Helpers;
using OrionDuplicateInspector.Models;
using OrionDuplicateInspector.Services;

namespace OrionDuplicateInspector.ViewModels;

public sealed class OptionsViewModel : BaseViewModel
{
    #region "Campos"

    private readonly ApplicationSettings _settings;
    private readonly Window _window;
    private readonly ThemeService _themeService;
    private readonly string _originalTheme;

    #endregion

    #region "Propiedades"

    public List<string> ComparisonEngines { get; } = ["SHA256", "MD5", "SHA1", "CRC32", "BINARY"];
    public List<string> AvailableThemes { get; }

    public string SelectedComparisonEngine
    {
        get => _settings.ComparisonEngine;
        set { _settings.ComparisonEngine = value; OnPropertyChanged(); }
    }

    public string CopyPatterns
    {
        get => _settings.CopyPatterns;
        set { _settings.CopyPatterns = value; OnPropertyChanged(); }
    }

    public string SelectedTheme
    {
        get => _settings.Theme;
        set
        {
            if (_settings.Theme != value)
            {
                _settings.Theme = value;
                OnPropertyChanged();
                _themeService.ApplyTheme(value);
            }
        }
    }

    public bool ConfirmDelete
    {
        get => _settings.ConfirmDelete;
        set { _settings.ConfirmDelete = value; OnPropertyChanged(); }
    }

    public bool UseRecycleBin
    {
        get => _settings.UseRecycleBin;
        set { _settings.UseRecycleBin = value; OnPropertyChanged(); }
    }

    public bool IsLocationExecution
    {
        get => _settings.SettingsLocation == "Execution";
        set { if (value) _settings.SettingsLocation = "Execution"; OnPropertyChanged(); }
    }

    public bool IsLocationSystem
    {
        get => _settings.SettingsLocation == "System";
        set { if (value) _settings.SettingsLocation = "System"; OnPropertyChanged(); }
    }

    public bool IsLocationPersonal
    {
        get => _settings.SettingsLocation == "Personal";
        set { if (value) _settings.SettingsLocation = "Personal"; OnPropertyChanged(); }
    }

    #endregion

    #region "Comandos"

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    #endregion

    #region "Constructores"

    public OptionsViewModel(ApplicationSettings settings, Window window)
    {
        _settings = settings;
        _window = window;
        _themeService = new ThemeService();
        _originalTheme = settings.Theme;
        AvailableThemes = _themeService.GetAvailableThemes();

        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(Cancel);
    }

    #endregion

    #region "Métodos Privados"

    private void Save()
    {
        _window.DialogResult = true;
        _window.Close();
    }

    private void Cancel()
    {
        if (_settings.Theme != _originalTheme)
        {
            _themeService.ApplyTheme(_originalTheme);
        }
        _window.DialogResult = false;
        _window.Close();
    }

    #endregion
}

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 7.0 (v1.0.7): CopyPatterns Binding.
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion