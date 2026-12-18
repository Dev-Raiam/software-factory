using Microsoft.AspNetCore.OpenApi;

namespace Irrigacao.Api.Infra.OpenApi;

public static class OpenApiConventionsServiceCollectionExtensions
{
    public static IServiceCollection AddOpenApiConventions(this IServiceCollection services) =>
        services.ConfigureAll<OpenApiOptions>(options =>
        {
            options.CreateSchemaReferenceId = SchemaReferenceNaming.CreateReferenceId;
            options.AddOperationTransformer<DescriptionOperationTransformer>();
        });
}
