using Avalonia.Controls;
using Avalonia.Interactivity;
using ArgonTaskManager.Models;
using ArgonTaskManager.ViewModels;

namespace ArgonTaskManager.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }

    private void OnToggleCompletionClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: TaskItem task } && DataContext is MainWindowViewModel viewModel)
            viewModel.ToggleCompletionCommand.Execute(task);
    }

    private void OnDeleteTaskClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: TaskItem task } && DataContext is MainWindowViewModel viewModel)
            viewModel.DeleteTaskCommand.Execute(task);
    }
}
