using Irrigacao.Api.Infra.Tenancy;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Options;

namespace Irrigacao.Api.Infra.Security;

public static class SecurityServiceCollectionExtensions
{
    public const string EmailVerifiedClaimType = "email_verified";
    public const string AllowedOriginsSection = "Cors:AllowedOrigins";

    public static IServiceCollection AddSecurity(this IServiceCollection services)
    {
        services
            .AddOptions<ClaimTypesOptions>()
            .BindConfiguration(ClaimTypesOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => options.MapInboundClaims = false);

        services.AddAuthorization();
        services
            .AddOptions<AuthorizationOptions>()
            .Configure<IOptions<ClaimTypesOptions>>(
                (authorization, claimTypes) => ConfigurePolicies(authorization, claimTypes.Value)
            );

        services.AddCors();
        services
            .AddOptions<CorsOptions>()
            .Configure<IConfiguration>((cors, configuration) => ConfigureCors(cors, configuration));

        services.AddHttpContextAccessor();
        services.AddScoped<IUser, HttpContextUser>();
        services.AddScoped<ICurrentTenant, UserCurrentTenant>();

        return services;
    }

    private static void ConfigurePolicies(
        AuthorizationOptions authorization,
        ClaimTypesOptions claimTypes
    )
    {
        var verifiedUser = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireAssertion(context =>
                context.User.HasClaim(claim =>
                    claim.Type == EmailVerifiedClaimType
                    && string.Equals(claim.Value, "true", StringComparison.OrdinalIgnoreCase)
                )
            )
            .Build();

        authorization.FallbackPolicy = verifiedUser;
        authorization.DefaultPolicy = verifiedUser;

        foreach (var funcionalidade in Funcionalidades.All)
        {
            authorization.AddPolicy(
                funcionalidade,
                policy =>
                    policy.Combine(verifiedUser).RequireClaim(claimTypes.Permissoes, funcionalidade)
            );
        }
    }

    private static void ConfigureCors(CorsOptions cors, IConfiguration configuration) =>
        cors.AddDefaultPolicy(policy =>
            policy
                .WithOrigins(configuration.GetSection(AllowedOriginsSection).Get<string[]>() ?? [])
                .AllowAnyHeader()
                .AllowAnyMethod()
        );
}
