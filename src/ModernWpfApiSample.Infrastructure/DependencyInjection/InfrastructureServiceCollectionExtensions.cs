using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using ModernWpfApiSample.Application.Contracts;
using ModernWpfApiSample.Infrastructure.Todos;

namespace ModernWpfApiSample.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var baseUrl = configuration["Api:BaseUrl"] ?? "https://jsonplaceholder.typicode.com/";

        services
            .AddHttpClient<ITodoApiClient, JsonPlaceholderTodoApiClient>(client =>
            {
                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            })
            .AddStandardResilienceHandler();

        return services;
    }
}
