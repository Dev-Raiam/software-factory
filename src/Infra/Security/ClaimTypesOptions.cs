using System.ComponentModel.DataAnnotations;

namespace Irrigacao.Api.Infra.Security;

public sealed class ClaimTypesOptions
{
    public const string SectionName = "Security:ClaimTypes";

    [Required]
    public string ContaId { get; init; } = "conta_id";

    [Required]
    public string Permissoes { get; init; } = "permissoes";
}
