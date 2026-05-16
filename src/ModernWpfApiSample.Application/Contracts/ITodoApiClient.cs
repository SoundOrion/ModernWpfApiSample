using ModernWpfApiSample.Domain;

namespace ModernWpfApiSample.Application.Contracts;

public interface ITodoApiClient
{
    Task<TodoItem?> GetTodoAsync(int id, CancellationToken cancellationToken);
}
