#region "Version"
/*
▓▓▓[ScanService.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : Motor principal de escaneo y detección de duplicados.
' Principios    : KISS, YAGNI, DRY, Modularidad Estándar 2026
'
' Version Mayor : 1
' Version Menor : 0
' Parche        : 3
'
' Autor         : Giovanny Caldera
' Licencia      : Licencia Original "2026"
'
▓▓▓[28/11/2026]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓[v1.0.3]▓▓▓▓▓▓▓▓▓
*/
#endregion

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using OrionDuplicateInspector.Contracts;
using OrionDuplicateInspector.Models;

namespace OrionDuplicateInspector.Services;

/// <summary>
/// Servicio encargado de localizar archivos,
/// aplicar filtros y detectar duplicados.
/// </summary>
public sealed class ScanService : IScanService
{
    #region "Campos"

    private readonly IComparisonEngine _comparisonEngine;
    private readonly IScanProgressService _progressService;
    private readonly IScanCancellationService _cancellationService;

    #endregion

    #region "Constructores"

    public ScanService(
        IComparisonEngine comparisonEngine,
        IScanProgressService progressService,
        IScanCancellationService cancellationService)
    {
        _comparisonEngine = comparisonEngine;
        _progressService = progressService;
        _cancellationService = cancellationService;
    }

    #endregion

    #region "Métodos Públicos"

    public async Task<ScanResult> ScanAsync(
        ScanRequest request)
    {
        DateTime startedAt = DateTime.Now;

        ScanResult scanResult = new()
        {
            StartTime = startedAt
        };

        try
        {
            // FASE 1 — Descubrimiento de archivos
            _progressService.Report(
                new ScanProgressInfo
                {
                    IsIndeterminate = true,
                    StatusMessage = "Buscando archivos..."
                });

            List<string> discoveredFiles = DiscoverFiles(request);

            // F4: se asigna antes de hashear para no perderlo al cancelar.
            scanResult.FilesScanned = discoveredFiles.Count;

            // FASE 2 — Agrupar por tamaño
            Dictionary<long, List<string>> filesGroupedBySize =
                GroupFilesBySize(discoveredFiles, request);

            // F2: solo se hashean archivos en grupos con tamaño repetido.
            long filesToHash =
                filesGroupedBySize
                    .Where(group => group.Value.Count >= 2)
                    .Sum(group => (long)group.Value.Count);

            // FASE 3 — Generar hashes
            Dictionary<string, List<FileItem>> filesGroupedByHash =
                await GenerateHashesAsync(
                    filesGroupedBySize,
                    filesToHash,
                    startedAt);

            // FASE 4 — Construcción de duplicados
            BuildDuplicateGroups(filesGroupedByHash, scanResult);
        }
        catch (OperationCanceledException)
        {
            scanResult.WasCancelled = true;
        }

        scanResult.EndTime = DateTime.Now;
        scanResult.Duration = scanResult.EndTime - scanResult.StartTime;

        return scanResult;
    }

    #endregion

    #region "Métodos Privados"

    private List<string> DiscoverFiles(ScanRequest request)
    {
        List<string> discoveredFiles = [];

        SearchOption searchMode =
            request.RecursiveScan
                ? SearchOption.AllDirectories
                : SearchOption.TopDirectoryOnly;

        foreach (string currentFolder in request.Folders)
        {
            if (!Directory.Exists(currentFolder))
            {
                continue;
            }

            try
            {
                IEnumerable<string> folderFiles =
                    Directory.EnumerateFiles(
                        currentFolder,
                        request.ExtensionFilter,
                        searchMode);

                discoveredFiles.AddRange(folderFiles);
            }
            catch (UnauthorizedAccessException)
            {
                // Carpeta sin permisos: se omite y se continúa.
            }
            catch (IOException)
            {
                // Error de E/S puntual (incluye DirectoryNotFoundException):
                // se omite y se continúa.
            }
        }

        return discoveredFiles;
    }

    private Dictionary<long, List<string>> GroupFilesBySize(
        IEnumerable<string> files,
        ScanRequest request)
    {
        Dictionary<long, List<string>> result = [];

        foreach (string currentFile in files)
        {
            _cancellationService.Token.ThrowIfCancellationRequested();

            FileInfo fileInformation = new(currentFile);

            if (!PassFilters(fileInformation, request))
            {
                continue;
            }

            if (!result.ContainsKey(fileInformation.Length))
            {
                result.Add(fileInformation.Length, []);
            }

            result[fileInformation.Length].Add(currentFile);
        }

        return result;
    }

    private async Task<Dictionary<string, List<FileItem>>> GenerateHashesAsync(
        Dictionary<long, List<string>> groupedFiles,
        long totalFiles,
        DateTime startedAt)
    {
        Dictionary<string, List<FileItem>> hashGroups = [];
        long processedFiles = 0;

        foreach (var sizeGroup in groupedFiles)
        {
            if (sizeGroup.Value.Count < 2)
            {
                continue;
            }

            foreach (string currentFile in sizeGroup.Value)
            {
                _cancellationService.Token.ThrowIfCancellationRequested();

                FileInfo fileInformation = new(currentFile);

                string hash = await _comparisonEngine
                    .CalculateHashAsync(currentFile);

                if (!hashGroups.ContainsKey(hash))
                {
                    hashGroups.Add(hash, []);
                }

                hashGroups[hash].Add(
                    new FileItem
                    {
                        FileName = fileInformation.Name,
                        FullPath = currentFile,
                        Extension = fileInformation.Extension,
                        FileSize = fileInformation.Length,
                        LastWriteTime = fileInformation.LastWriteTime,
                        Hash = hash
                    });

                processedFiles++;

                ReportProgress(
                    totalFiles,
                    processedFiles,
                    fileInformation.Name,
                    startedAt,
                    hashGroups.Count);
            }
        }

        return hashGroups;
    }

    private static void BuildDuplicateGroups(
        Dictionary<string, List<FileItem>> hashGroups,
        ScanResult scanResult)
    {
        foreach (var hashGroup in hashGroups)
        {
            if (hashGroup.Value.Count < 2)
            {
                continue;
            }

            scanResult.DuplicateGroups.Add(
                new DuplicateGroup
                {
                    Hash = hashGroup.Key,
                    Size = hashGroup.Value.First().FileSize,
                    Files = hashGroup.Value
                });
        }
    }

    private static bool PassFilters(
        FileInfo fileInformation,
        ScanRequest request)
    {
        if (request.MinimumSize.HasValue &&
            fileInformation.Length < request.MinimumSize.Value)
        {
            return false;
        }

        if (request.MaximumSize.HasValue &&
            fileInformation.Length > request.MaximumSize.Value)
        {
            return false;
        }

        if (!request.IncludeHiddenFiles &&
            fileInformation.Attributes.HasFlag(FileAttributes.Hidden))
        {
            return false;
        }

        if (!request.IncludeSystemFiles &&
            fileInformation.Attributes.HasFlag(FileAttributes.System))
        {
            return false;
        }

        if (request.ModifiedFrom.HasValue &&
            fileInformation.LastWriteTime < request.ModifiedFrom.Value)
        {
            return false;
        }

        if (request.ModifiedTo.HasValue &&
            fileInformation.LastWriteTime > request.ModifiedTo.Value)
        {
            return false;
        }

        return true;
    }

    private void ReportProgress(
        long totalFiles,
        long processedFiles,
        string currentFile,
        DateTime startedAt,
        int duplicateGroups)
    {
        _progressService.Report(
            new ScanProgressInfo
            {
                FilesFound = totalFiles,
                FilesProcessed = processedFiles,
                DuplicateGroups = duplicateGroups,
                CurrentFile = currentFile,
                StatusMessage = "Calculando hashes...",
                Percentage = totalFiles == 0
                    ? 0
                    : (double)processedFiles / totalFiles * 100,
                Elapsed = DateTime.Now - startedAt,
                IsIndeterminate = false
            });
    }

    #endregion
}

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' NOTA DE INICIO DEL LOG
'     - Motor de escaneo original.
'
'▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 03 (v1.0.3): Corrección de herencia de excepciones.
'     - Eliminado catch (DirectoryNotFoundException) en DiscoverFiles.
'         · DirectoryNotFoundException hereda de IOException.
'         · El catch (IOException) previo ya lo capturaba.
'         · Esto resolvía el error CS0160.
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion