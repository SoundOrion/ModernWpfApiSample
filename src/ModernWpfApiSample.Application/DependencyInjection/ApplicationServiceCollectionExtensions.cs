using Microsoft.Extensions.DependencyInjection;
using ModernWpfApiSample.Application.Todos;

namespace ModernWpfApiSample.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<GetTodoUseCase>();
        return services;
    }
}
