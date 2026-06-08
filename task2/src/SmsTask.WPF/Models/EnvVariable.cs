using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SmsTask.WPF.Models;

/// <summary>
/// Base class for all view models providing property change notification.
/// </summary>public class Record : INotifyPropertyChanged
public class EnvVariable : INotifyPropertyChanged
{
    private string _field = "";
    private string _value = "";
    private string? _comment;

    // важно: исходное имя (для переименования)
    public string OriginalField { get; set; } = "";

    public string Field
    {
        get => _field;
        set
        {
            if (_field != value)
            {
                _field = value;
                OnPropertyChanged();
            }
        }
    }

    public string Value
    {
        get => _value;
        set
        {
            if (_value != value)
            {
                _value = value;
                OnPropertyChanged();
            }
        }
    }

    public string? Comment
    {
        get => _comment;
        set
        {
            if (_comment != value)
            {
                _comment = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}