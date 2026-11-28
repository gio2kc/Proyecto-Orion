using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OrionDuplicateInspector.ViewModels;

/// <summary>
/// Base de todos los ViewModels del proyecto.
/// </summary>
public abstract class BaseViewModel
    : INotifyPropertyChanged
{
    #region "Eventos"

    public event PropertyChangedEventHandler?
        PropertyChanged;

    #endregion

    #region "Métodos Protegidos"

    protected void OnPropertyChanged(
        [CallerMemberName]
        string propertyName = "")
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(
                propertyName));
    }

    #endregion
}