using ESixSharp.Application;
using ESixSharp.Application.Configuration;
using ESixSharp.Domain.Interfaces;
using ESixSharp.Infrastructure.Http;
using ESixSharp.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ESixSharp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddESixSharp(this IServiceCollection services, Action<E621Options>? configure = null)
    {
        if (configure != null)
            services.Configure(configure);

        services.AddHttpClient<E621HttpClient>();
        services.AddScoped<IPostSearchService, PostService>();
        services.AddScoped<IPostDetailsService, PostDetailsService>();
        services.AddScoped<ITagSearchService, TagService>();
        services.AddScoped<IWikiPageService, WikiPageService>();
        services.AddESixSharpApplication();

        return services;
    }
}
