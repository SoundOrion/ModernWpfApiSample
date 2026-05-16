using System.Net.Http.Json;
using ModernWpfApiSample.Application.Contracts;
using ModernWpfApiSample.Domain;

namespace ModernWpfApiSample.Infrastructure.Todos;

public sealed class JsonPlaceholderTodoApiClient : ITodoApiClient
{
    private readonly HttpClient _httpClient;

    public JsonPlaceholderTodoApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<TodoItem?> GetTodoAsync(int id, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"todos/{id}", cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var dto = await response.Content.ReadFromJsonAsync<TodoDto>(cancellationToken: cancellationToken);
        return dto is null ? null : new TodoItem(dto.Id, dto.Title, dto.Completed);
    }

    private sealed record TodoDto(int UserId, int Id, string Title, bool Completed);
}
