using Asp.Versioning;

namespace Irrigacao.Api.Infra.Versioning;

public static class ApiVersioningServiceCollectionExtensions
{
    public const string GroupNameFormat = "'v'VVV";

    public static readonly ApiVersion DefaultApiVersion = new(1, 0);

    public static IApiVersioningBuilder AddUrlSegmentApiVersioning(
        this IServiceCollection services
    ) =>
        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = DefaultApiVersion;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = GroupNameFormat;
                options.SubstituteApiVersionInUrl = true;
            });
}
