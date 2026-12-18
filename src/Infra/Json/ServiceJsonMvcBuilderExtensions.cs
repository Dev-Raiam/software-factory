namespace Irrigacao.Api.Infra.Json;

public static class ServiceJsonMvcBuilderExtensions
{
    public static IMvcBuilder AddServiceJsonOptions(this IMvcBuilder builder)
    {
        builder.AddJsonOptions(options =>
            ServiceJsonOptions.Configure(options.JsonSerializerOptions, JsonTypeAllowList.Service)
        );
        builder.Services.ConfigureHttpJsonOptions(options =>
            ServiceJsonOptions.Configure(options.SerializerOptions, JsonTypeAllowList.Service)
        );

        return builder;
    }
}
