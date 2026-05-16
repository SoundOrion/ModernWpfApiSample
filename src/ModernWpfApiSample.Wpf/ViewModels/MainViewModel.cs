using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ModernWpfApiSample.Application.Todos;

namespace ModernWpfApiSample.Desktop.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly GetTodoUseCase _getTodoUseCase;
    private CancellationTokenSource? _cancellationTokenSource;

    [ObservableProperty]
    private int todoId = 1;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = "Ready.";

    [ObservableProperty]
    private string resultText = "Click Load to call https://jsonplaceholder.typicode.com/todos/{id}";

    public MainViewModel(GetTodoUseCase getTodoUseCase)
    {
        _getTodoUseCase = getTodoUseCase;
    }

    [RelayCommand]
    private async Task LoadTodoAsync()
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = new CancellationTokenSource();

        try
        {
            IsBusy = true;
            StatusMessage = "Calling Web API...";
            ResultText = string.Empty;

            var todo = await _getTodoUseCase.ExecuteAsync(TodoId, _cancellationTokenSource.Token);

            if (todo is null)
            {
                StatusMessage = "Not found.";
                ResultText = $"Todo {TodoId} was not found.";
                return;
            }

            StatusMessage = "Success.";
            ResultText = $"Id: {todo.Id}\nTitle: {todo.Title}\nCompleted: {todo.IsCompleted}";
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Canceled.";
            ResultText = "The request was canceled.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Error.";
            ResultText = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        _cancellationTokenSource?.Cancel();
    }
}
