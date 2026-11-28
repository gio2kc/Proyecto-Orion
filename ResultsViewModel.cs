#region "Version"
/*
▓▓▓[ResultsViewModel.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : Almacena los resultados planos para el DataGrid.
' Principios    : KISS, YAGNI, DRY, Modularidad Estándar 2026
'
' Version Mayor : 1
' Version Menor : 1
' Parche        : 0
'
' Autor         : Giovanny Caldera
' Licencia      : Licencia Original "2026"
'
▓▓▓[28/11/2026]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓[v1.1.0]▓▓▓▓▓▓▓▓▓
*/
#endregion

using System.Collections.Generic;
using System.Collections.ObjectModel;
using OrionDuplicateInspector.Models;

namespace OrionDuplicateInspector.ViewModels;

/// <summary>
/// Almacena los resultados encontrados.
/// </summary>
public sealed class ResultsViewModel : BaseViewModel
{
    #region "Propiedades"

    /// <summary>
    /// Colección plana de archivos encontrados.
    /// El DataGrid agrupará visualmente por Hash.
    /// </summary>
    public ObservableCollection<FileItem> Files { get; } = [];

    #endregion

    #region "Métodos Públicos"

    /// <summary>
    /// Aplana los grupos de duplicados en una sola lista de archivos.
    /// </summary>
    public void LoadResults(IEnumerable<DuplicateGroup> groups)
    {
        Files.Clear();

        foreach (DuplicateGroup group in groups)
        {
            foreach (FileItem file in group.Files)
            {
                Files.Add(file);
            }
        }
    }

    #endregion
}

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' NOTA DE INICIO DEL LOG
'     - Almacenaba ObservableCollection<DuplicateGroup>.
'
'▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 04 (v1.1.0): Aplanamiento de datos
'     - Cambiado a ObservableCollection<FileItem>.
'     - LoadResults ahora itera y extrae los FileItem de cada grupo.
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion