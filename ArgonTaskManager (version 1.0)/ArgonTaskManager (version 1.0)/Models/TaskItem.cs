using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Avalonia.Media;

namespace ArgonTaskManager.Models;

public sealed class TaskItem : INotifyPropertyChanged
{
    private bool _isCompleted;

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            if (_isCompleted == value)
                return;

            _isCompleted = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CompletionButtonText));
        }
    }

    [JsonIgnore]
    public string PriorityLabel => Priority switch
    {
        TaskPriority.High => "Высокий",
        TaskPriority.Medium => "Средний",
        _ => "Низкий"
    };

    [JsonIgnore]
    public IBrush PriorityBrush => Priority switch
    {
        TaskPriority.High => new SolidColorBrush(Color.Parse("#63365F")),
        TaskPriority.Medium => new SolidColorBrush(Color.Parse("#49366F")),
        _ => new SolidColorBrush(Color.Parse("#30334D"))
    };

    [JsonIgnore]
    public string CreatedAtLabel => $"Создано {CreatedAt:dd.MM.yyyy  •  HH:mm}";

    [JsonIgnore]
    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

    [JsonIgnore]
    public string CompletionButtonText => IsCompleted ? "Вернуть" : "Выполнено";

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
