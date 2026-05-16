using ModernWpfApiSample.Application.Contracts;
using ModernWpfApiSample.Domain;

namespace ModernWpfApiSample.Application.Todos;

public sealed class GetTodoUseCase
{
    private readonly ITodoApiClient _todoApiClient;

    public GetTodoUseCase(ITodoApiClient todoApiClient)
    {
        _todoApiClient = todoApiClient;
    }

    public Task<TodoItem?> ExecuteAsync(int id, CancellationToken cancellationToken)
        => _todoApiClient.GetTodoAsync(id, cancellationToken);
}
