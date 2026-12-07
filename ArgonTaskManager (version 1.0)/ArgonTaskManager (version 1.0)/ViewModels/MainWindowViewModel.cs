using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using ArgonTaskManager.Models;

namespace ArgonTaskManager.ViewModels;

public sealed class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly string _dataDirectory;
    private readonly string _dataFilePath;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private string _newTaskTitle = string.Empty;
    private string _newTaskDescription = string.Empty;
    private string _selectedPriority = "Средний";
    private string _selectedSort = "По дате создания";
    private string _selectedTaskView = "Активные";

    public MainWindowViewModel()
    {
        string localData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(localData))
            localData = AppContext.BaseDirectory;

        _dataDirectory = Path.Combine(localData, "ArgonTeam", "ArgonTaskManager");
        _dataFilePath = Path.Combine(_dataDirectory, "tasks.json");

        CreateTaskCommand = new RelayCommand(_ => CreateTask());
        ToggleCompletionCommand = new RelayCommand(ToggleCompletion);
        DeleteTaskCommand = new RelayCommand(DeleteTask);

        LoadTasks();
        RefreshTasks();
    }

    public ObservableCollection<TaskItem> Tasks { get; } = new();
    public ObservableCollection<TaskItem> VisibleTasks { get; } = new();

    public ObservableCollection<string> PriorityOptions { get; } = new()
    {
        "Высокий", "Средний", "Низкий"
    };

    public ObservableCollection<string> SortOptions { get; } = new()
    {
        "По дате создания", "По приоритету", "По имени"
    };

    public ObservableCollection<string> TaskViewOptions { get; } = new()
    {
        "Активные", "Выполненные"
    };

    public RelayCommand CreateTaskCommand { get; }
    public RelayCommand ToggleCompletionCommand { get; }
    public RelayCommand DeleteTaskCommand { get; }

    public string NewTaskTitle
    {
        get => _newTaskTitle;
        set
        {
            if (SetField(ref _newTaskTitle, value))
                OnPropertyChanged(nameof(CanCreateTask));
        }
    }

    public string NewTaskDescription
    {
        get => _newTaskDescription;
        set => SetField(ref _newTaskDescription, value);
    }

    public string SelectedPriority
    {
        get => _selectedPriority;
        set => SetField(ref _selectedPriority, value);
    }

    public string SelectedSort
    {
        get => _selectedSort;
        set
        {
            if (SetField(ref _selectedSort, value))
                RefreshTasks();
        }
    }

    public string SelectedTaskView
    {
        get => _selectedTaskView;
        set
        {
            if (SetField(ref _selectedTaskView, value))
            {
                RefreshTasks();
                OnPropertyChanged(nameof(EmptyStateMessage));
            }
        }
    }

    public bool CanCreateTask => !string.IsNullOrWhiteSpace(NewTaskTitle);
    public bool HasNoVisibleTasks => VisibleTasks.Count == 0;
    public int ActiveTaskCount => Tasks.Count(task => !task.IsCompleted);
    public int CompletedTaskCount => Tasks.Count(task => task.IsCompleted);

    public string EmptyStateMessage => SelectedTaskView == "Выполненные"
        ? "Здесь пока нет выполненных задач"
        : "Пока нет задач. Создайте первую задачу слева";

    private void CreateTask()
    {
        string title = NewTaskTitle.Trim();
        if (title.Length == 0)
            return;

        var task = new TaskItem
        {
            Title = title,
            Description = NewTaskDescription.Trim(),
            Priority = SelectedPriority switch
            {
                "Высокий" => TaskPriority.High,
                "Низкий" => TaskPriority.Low,
                _ => TaskPriority.Medium
            },
            CreatedAt = DateTime.Now
        };

        Tasks.Add(task);
        AttachTask(task);
        NewTaskTitle = string.Empty;
        NewTaskDescription = string.Empty;
        SelectedTaskView = "Активные";
        SaveTasks();
        RefreshTasks();
    }

    private void ToggleCompletion(object? parameter)
    {
        if (parameter is not TaskItem task || !Tasks.Contains(task))
            return;

        task.IsCompleted = !task.IsCompleted;
        SaveTasks();
        RefreshTasks();
    }

    private void DeleteTask(object? parameter)
    {
        if (parameter is not TaskItem task || !Tasks.Contains(task))
            return;

        Tasks.Remove(task);
        task.PropertyChanged -= OnTaskPropertyChanged;
        SaveTasks();
        RefreshTasks();
    }

    private void AttachTask(TaskItem task)
    {
        task.PropertyChanged -= OnTaskPropertyChanged;
        task.PropertyChanged += OnTaskPropertyChanged;
    }

    private void OnTaskPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TaskItem.IsCompleted))
        {
            OnPropertyChanged(nameof(ActiveTaskCount));
            OnPropertyChanged(nameof(CompletedTaskCount));
            RefreshTasks();
            SaveTasks();
        }
    }

    private void LoadTasks()
    {
        if (!File.Exists(_dataFilePath))
            return;

        try
        {
            string json = File.ReadAllText(_dataFilePath);
            List<TaskItem>? loadedTasks = JsonSerializer.Deserialize<List<TaskItem>>(json, _jsonOptions);
            if (loadedTasks is null)
                return;

            foreach (TaskItem task in loadedTasks)
            {
                task.Title ??= string.Empty;
                task.Description ??= string.Empty;
                Tasks.Add(task);
                AttachTask(task);
            }
        }
        catch (Exception ex)
        {
        }
    }

    private void SaveTasks()
    {
        try
        {
            Directory.CreateDirectory(_dataDirectory);
            string temporaryPath = _dataFilePath + ".tmp";
            string json = JsonSerializer.Serialize(Tasks.ToList(), _jsonOptions);
            File.WriteAllText(temporaryPath, json);
            File.Move(temporaryPath, _dataFilePath, overwrite: true);
        }
        catch (Exception ex)
        {
        }
    }

    private void RefreshTasks()
    {
        IEnumerable<TaskItem> query = SelectedTaskView == "Выполненные"
            ? Tasks.Where(task => task.IsCompleted)
            : Tasks.Where(task => !task.IsCompleted);

        query = SelectedSort switch
        {
            "По приоритету" => query
                .OrderByDescending(task => task.Priority)
                .ThenByDescending(task => task.CreatedAt),
            "По имени" => query
                .OrderBy(task => task.Title, StringComparer.CurrentCultureIgnoreCase),
            _ => query.OrderByDescending(task => task.CreatedAt)
        };

        VisibleTasks.Clear();
        foreach (TaskItem task in query)
            VisibleTasks.Add(task);

        OnPropertyChanged(nameof(HasNoVisibleTasks));
        OnPropertyChanged(nameof(ActiveTaskCount));
        OnPropertyChanged(nameof(CompletedTaskCount));
        OnPropertyChanged(nameof(EmptyStateMessage));
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
