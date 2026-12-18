using System.Net.Http.Headers;
using System.Security.Cryptography;
using Irrigacao.Api.Infra.Security;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Irrigacao.Integracao.Tests.Autenticacao;

public static class Tokens
{
    public const string Emissor = "https://emissor-de-teste.example";
    public const string Audiencia = "irrigacao-api-testes";

    private static readonly ClaimTypesOptions Claims = new();

    public static string ChaveDeAssinatura { get; } = NovaChave();

    public static string Emitir(
        object? emailVerificado,
        string? contaId,
        params string[] permissoes
    ) => Emitir(ChaveDeAssinatura, emailVerificado, contaId, permissoes);

    public static string EmitirComOutraChave(
        object? emailVerificado,
        string? contaId,
        params string[] permissoes
    ) => Emitir(NovaChave(), emailVerificado, contaId, permissoes);

    public static string Verificado(Guid contaId, params string[] permissoes) =>
        Emitir(true, contaId.ToString(), permissoes);

    public static AuthenticationHeaderValue Bearer(string token) => new("Bearer", token);

    private static string Emitir(
        string chave,
        object? emailVerificado,
        string? contaId,
        string[] permissoes
    )
    {
        var claims = new Dictionary<string, object> { ["sub"] = Guid.NewGuid().ToString() };
        if (emailVerificado is not null)
        {
            claims[SecurityServiceCollectionExtensions.EmailVerifiedClaimType] = emailVerificado;
        }

        if (contaId is not null)
        {
            claims[Claims.ContaId] = contaId;
        }

        if (permissoes.Length > 0)
        {
            claims[Claims.Permissoes] = permissoes;
        }

        return new JsonWebTokenHandler().CreateToken(
            new SecurityTokenDescriptor
            {
                Issuer = Emissor,
                Audience = Audiencia,
                Claims = claims,
                Expires = DateTime.UtcNow.AddMinutes(5),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Convert.FromBase64String(chave)),
                    SecurityAlgorithms.HmacSha256
                ),
            }
        );
    }

    private static string NovaChave() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
}
