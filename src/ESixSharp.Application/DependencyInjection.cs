using ESixSharp.Application.Configuration;
using ESixSharp.Application.Services;
using ESixSharp.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ESixSharp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddESixSharpApplication(this IServiceCollection services)
    {
        services.AddSingleton<ITagAggregator, TagAggregator>();
        return services;
    }
}
