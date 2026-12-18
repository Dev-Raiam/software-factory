using Asp.Versioning;
using Irrigacao.Api.Infra.OpenApi;

namespace Irrigacao.Api.Setup;

public static class OpenApiConfig
{
    public static IApiVersioningBuilder AddApiDocumentation(this IApiVersioningBuilder builder)
    {
        builder.Services.AddOpenApiConventions();
        builder.AddOpenApi();

        return builder;
    }

    public static WebApplication MapApiDocumentation(this WebApplication app)
    {
        app.MapOpenApi().WithDocumentPerVersion().AllowAnonymous();

        return app;
    }
}
