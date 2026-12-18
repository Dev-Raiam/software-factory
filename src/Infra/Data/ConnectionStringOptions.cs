using System.ComponentModel.DataAnnotations;

namespace Irrigacao.Api.Infra.Data;

public sealed class ConnectionStringOptions
{
    public const string SectionName = "ConnectionStrings";

    [Required]
    public string Irrigacao { get; init; } = string.Empty;
}
