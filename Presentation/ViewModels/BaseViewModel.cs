using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace UaiDasTpn3Ej6.Presentation.ViewModels;

/// <summary>
/// ViewModel base que implementa INotifyPropertyChanged para el binding
/// </summary>
public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Notifica que una propiedad ha cambiado
    /// </summary>
    /// <param name="propertyName">Nombre de la propiedad</param>
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Establece el valor de una propiedad y notifica el cambio
    /// </summary>
    /// <typeparam name="T">Tipo de la propiedad</typeparam>
    /// <param name="field">Campo de respaldo</param>
    /// <param name="value">Nuevo valor</param>
    /// <param name="propertyName">Nombre de la propiedad</param>
    /// <returns>True si el valor cambió</returns>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value)) return false;
        
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
