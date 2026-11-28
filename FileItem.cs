#region "Version"
/*
▓▓▓[FileItem.cs]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
'
' Descripción   : Modelo de un archivo individual encontrado en el escaneo.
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

using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OrionDuplicateInspector.Models;

/// <summary>
/// Representa un archivo individual en el resultado.
/// Implementa INotifyPropertyChanged para el CheckBox de selección.
/// </summary>
public class FileItem : INotifyPropertyChanged
{
    #region "Eventos"

    public event PropertyChangedEventHandler? PropertyChanged;

    #endregion

    #region "Propiedades"

    public string FileName { get; set; } = string.Empty;

    public string FullPath { get; set; } = string.Empty;

    public string Extension { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public DateTime LastWriteTime { get; set; }

    public string Hash { get; set; } = string.Empty;

    private bool _isSelected;

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                OnPropertyChanged();
            }
        }
    }

    #endregion

    #region "Métodos Protegidos"

    protected void OnPropertyChanged(
        [CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }

    #endregion
}

#region "Historial de Cambios (Log)"
/*
▓▓▓[Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' NOTA DE INICIO DEL LOG
'     - POCO simple.
'
'▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
' - Iteración 04 (v1.1.0): Soporte para Binding bidireccional
'     - Implementa INotifyPropertyChanged.
'     - Propiedad IsSelected con backing field y notificación.
'
▓▓▓[End-Log]▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓
*/
#endregion