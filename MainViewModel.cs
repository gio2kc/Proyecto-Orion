#region "Version"
/*
▓▓▓[MainViewModel.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : ViewModel principal. Agrega SelectAll y limpieza profunda.
' Principios    : KISS, DRY, YAGNI, Modularidad Estándar 2026
'
' Version Mayor : 1
' Version Menor : 2
' Parche        : 5
'
' Autor         : Giovanny Caldera
' Licencia      : Licencia Original "2026"
'
▓▓▓[28/11/2026]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓[v1.2.5]▓▓▓▓▓▓▓
*/
#endregion

using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

using Microsoft.Win32;

using OrionDuplicateInspector.Comparison;
using OrionDuplicateInspector.Contracts;
using OrionDuplicateInspector.Helpers;
using OrionDuplicateInspector.Models;
using OrionDuplicateInspector.Services;
using OrionDuplicateInspector.Views;

namespace OrionDuplicateInspector.ViewModels;

public sealed class MainViewModel : BaseViewModel
{
    #region "Campos"

    private readonly ScanProgressService _progressService;
    private readonly ScanCancellationService _cancellationService;
    private readonly JsonStorageService _jsonStorage;
    private readonly SettingsService _settingsService;
    private readonly ThemeService _themeService;
    private ScanService? _scanService;

    private ApplicationSettings _settings;
    private ScanResult? _lastScanResult;

    private double _progressValue;
    private string _progressText = "Listo";
    private bool _isScanning;
    private string? _selectedFolder;
    
    private long _filesFound;
    private long _filesProcessed;

    #endregion

    #region "Propiedades"

    public ObservableCollection<string> SelectedFolders { get; } = [];
    
    public string? SelectedFolder
    {
        get => _selectedFolder;
        set { _selectedFolder = value; OnPropertyChanged(); }
    }

    public ResultsViewModel Results { get; } = new();

    public double ProgressValue
    {
        get => _progressValue;
        set { _progressValue = value; OnPropertyChanged(); }
    }

    public string ProgressText
    {
        get => _progressText;
        set { _progressText = value; OnPropertyChanged(); }
    }

    public long FilesFound
    {
        get => _filesFound;
        set { _filesFound = value; OnPropertyChanged(); }
    }

    public long FilesProcessed
    {
        get => _filesProcessed;
        set { _filesProcessed = value; OnPropertyChanged(); }
    }

    public bool IsScanning
    {
        get => _isScanning;
        set
        {
            if (_isScanning == value) return;
            _isScanning = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanToggleScan));
            OnPropertyChanged(nameof(ScanButtonText));
            OnPropertyChanged(nameof(IsNotScanning));
        }
    }

    public bool IsNotScanning => !IsScanning;

    public string ScanButtonText => IsScanning ? "⏹ Cancelar" : "▶ Escanear";

    public bool CanToggleScan => IsScanning || SelectedFolders.Count > 0;

    public bool HasResults => Results.Files.Count > 0;

    #endregion

    #region "Comandos"

    public ICommand ToggleScanCommand { get; }
    public ICommand AddFolderCommand { get; }
    public ICommand RemoveFolderCommand { get; }
    public ICommand SaveLogCommand { get; }
    public ICommand LoadLogCommand { get; }
    public ICommand OptionsCommand { get; }
    public ICommand ToggleViewCommand { get; }
    public ICommand SelectAllCommand { get; }
    public ICommand SelectCopiesCommand { get; }
    public ICommand InvertSelectionCommand { get; }
    public ICommand DeleteSelectedCommand { get; }
    public ICommand ClearResultsCommand { get; }

    #endregion

    #region "Constructores"

    public MainViewModel()
    {
        _progressService = new ScanProgressService();
        _cancellationService = new ScanCancellationService();
        _jsonStorage = new JsonStorageService();
        _settingsService = new SettingsService();
        _themeService = new ThemeService();

        _settings = _settingsService.Load();

        _progressService.ProgressChanged += UpdateProgress;
        
        SelectedFolders.CollectionChanged += (_, _) => OnPropertyChanged(nameof(CanToggleScan));
        Results.Files.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasResults));

        ToggleScanCommand = new RelayCommand(async () => await ToggleScanAsync());
        AddFolderCommand = new RelayCommand(AddFolder);
        RemoveFolderCommand = new RelayCommand(RemoveFolder);
        
        SaveLogCommand = new RelayCommand(SaveLog);
        LoadLogCommand = new RelayCommand(LoadLog);
        OptionsCommand = new RelayCommand(OpenOptions);
        ToggleViewCommand = new RelayCommand(() => MessageBox.Show("Alternar vista en construcción."));
        
        SelectAllCommand = new RelayCommand(SelectAll);
        SelectCopiesCommand = new RelayCommand(SelectCopies);
        InvertSelectionCommand = new RelayCommand(InvertSelection);
        DeleteSelectedCommand = new RelayCommand(DeleteSelected);
        ClearResultsCommand = new RelayCommand(ClearResults);
    }

    #endregion

    #region "Métodos Privados"

    private async Task ToggleScanAsync()
    {
        if (IsScanning)
        {
            _cancellationService.Cancel();
            ProgressText = "Cancelando...";
        }
        else
        {
            await StartScanAsync();
        }
    }

    private IComparisonEngine CreateEngine(string engineName)
    {
        return engineName switch
        {
            "MD5" => new Md5Engine(),
            "SHA1" => new Sha1Engine(),
            "CRC32" => new Crc32Engine(),
            "BINARY" => new BinaryComparisonEngine(),
            _ => new Sha256Engine()
        };
    }

    private void AddFolder()
    {
        OpenFolderDialog folderDialog = new();
        if (folderDialog.ShowDialog() != true) return;

        string selectedPath = folderDialog.FolderName;
        if (string.IsNullOrWhiteSpace(selectedPath) || SelectedFolders.Contains(selectedPath)) return;

        SelectedFolders.Add(selectedPath);
    }

    private void RemoveFolder()
    {
        if (!string.IsNullOrWhiteSpace(SelectedFolder))
            SelectedFolders.Remove(SelectedFolder);
    }

    private async Task StartScanAsync()
    {
        if (SelectedFolders.Count == 0) return;

        try
        {
            IsScanning = true;
            _cancellationService.Reset();
            ProgressText = "Iniciando escaneo...";
            ProgressValue = 0;
            FilesFound = 0;
            FilesProcessed = 0;

            var engine = CreateEngine(_settings.ComparisonEngine);
            _scanService = new ScanService(engine, _progressService, _cancellationService);

            ScanRequest scanRequest = new()
            {
                Folders = SelectedFolders.ToList(),
                ExtensionFilter = "*.*",
                RecursiveScan = true
            };

            var result = await _scanService.ScanAsync(scanRequest);
            
            if (!result.WasCancelled)
            {
                _lastScanResult = result;
                Results.LoadResults(_lastScanResult.DuplicateGroups);
                ProgressText = "Escaneo finalizado con éxito.";
            }
            else
            {
                ProgressText = "Escaneo cancelado. Se mantienen los resultados previos.";
            }
        }
        catch (Exception exception)
        {
            ProgressText = $"Error: {exception.Message}";
        }
        finally
        {
            IsScanning = false;
        }
    }

    private void UpdateProgress(ScanProgressInfo progressInfo)
    {
        ProgressValue = progressInfo.Percentage;
        ProgressText = progressInfo.StatusMessage;
        FilesFound = progressInfo.FilesFound;
        FilesProcessed = progressInfo.FilesProcessed;
    }

    private void ClearResults()
    {
        var result = MessageBox.Show("¿Está seguro de que desea limpiar todos los resultados y las carpetas de búsqueda?", 
                                     "Limpiar Todo", MessageBoxButton.YesNo, MessageBoxImage.Question);
        
        if (result == MessageBoxResult.Yes)
        {
            Results.Files.Clear();
            SelectedFolders.Clear(); // Limpieza profunda de carpetas
            _lastScanResult = null;
            ProgressValue = 0;
            FilesFound = 0;
            FilesProcessed = 0;
            ProgressText = "Resultados y carpetas limpiados.";
        }
    }

    private void SaveLog()
    {
        if (_lastScanResult == null || !HasResults)
        {
            MessageBox.Show("No hay ningún escaneo en memoria para guardar.");
            return;
        }

        SaveFileDialog dialog = new()
        {
            Filter = "Orion Log (*.json)|*.json",
            DefaultExt = "json",
            FileName = $"ScanLog_{DateTime.Now:yyyyMMdd_HHmmss}.json"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                _jsonStorage.Save(dialog.FileName, _lastScanResult);
                MessageBox.Show("Log guardado exitosamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}");
            }
        }
    }

    private void LoadLog()
    {
        OpenFileDialog dialog = new()
        {
            Filter = "Orion Log (*.json)|*.json"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                var loadedResult = _jsonStorage.Load<ScanResult>(dialog.FileName);
                if (loadedResult != null)
                {
                    _lastScanResult = loadedResult;
                    Results.LoadResults(loadedResult.DuplicateGroups);
                    ProgressText = "Log cargado correctamente.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar: {ex.Message}");
            }
        }
    }

    private void OpenOptions()
    {
        OptionsWindow optionsWindow = new(_settings);
        optionsWindow.Owner = Application.Current.MainWindow;
        
        if (optionsWindow.ShowDialog() == true)
        {
            _settingsService.Save(_settings);
            _themeService.ApplyTheme(_settings.Theme);
        }
    }

    private void SelectAll()
    {
        foreach (var file in Results.Files)
        {
            file.IsSelected = true;
        }
    }

    private void SelectCopies()
    {
        var patterns = _settings.CopyPatterns
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p => p.ToLowerInvariant())
            .ToArray();

        var grouped = Results.Files.GroupBy(f => f.Hash);

        foreach (var group in grouped)
        {
            var files = group.ToList();
            if (files.Count < 2) continue;

            FileItem original;

            var candidates = files.Where(f => 
            {
                string name = f.FileName.ToLowerInvariant();
                return !patterns.Any(p => name.Contains(p));
            }).ToList();

            if (candidates.Count == 1)
            {
                original = candidates[0];
            }
            else
            {
                var shortestNames = candidates.Any() ? candidates : files;
                var minLength = shortestNames.Min(f => f.FileName.Length);
                var shortestCandidates = shortestNames.Where(f => f.FileName.Length == minLength).ToList();

                if (shortestCandidates.Count == 1)
                {
                    original = shortestCandidates[0];
                }
                else
                {
                    original = shortestCandidates.OrderBy(f => f.LastWriteTime).First();
                }
            }

            foreach (var file in files)
            {
                file.IsSelected = (file != original);
            }
        }
    }

    private void InvertSelection()
    {
        foreach (var file in Results.Files)
        {
            file.IsSelected = !file.IsSelected;
        }
    }

    private void DeleteSelected()
    {
        var selectedFiles = Results.Files.Where(f => f.IsSelected).ToList();
        
        if (selectedFiles.Count == 0)
        {
            MessageBox.Show("No hay archivos seleccionados para eliminar.", "Atención", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (_settings.ConfirmDelete)
        {
            var result = MessageBox.Show($"¿Está seguro de que desea eliminar {selectedFiles.Count} archivo(s)?", 
                                         "Confirmar Eliminación", 
                                         MessageBoxButton.YesNo, 
                                         MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;
        }

        int deletedCount = 0;
        foreach (var file in selectedFiles)
        {
            try
            {
                if (_settings.UseRecycleBin)
                {
                    Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(
                        file.FullPath,
                        Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs,
                        Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin);
                }
                else
                {
                    File.Delete(file.FullPath);
                }

                Results.Files.Remove(file);
                deletedCount++;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al borrar el archivo '{file.FileName}':\n{ex.Message}", "Error de Borrado", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        MessageBox.Show($"Se han eliminado {deletedCount} de {selectedFiles.Count} archivo(s).", "Proceso Completado", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    #endregion
}

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 9.0 (v1.2.5): SelectAll y Limpieza Profunda
'     - Agregado SelectAllCommand.
'     - ClearResults ahora vacía SelectedFolders.
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion