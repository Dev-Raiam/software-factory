using System.ComponentModel.DataAnnotations;

namespace Irrigacao.Api.Infra.Configuration;

public sealed class ServiceOptions
{
    public const string SectionName = "Service";

    [Required]
    public string Name { get; init; } = string.Empty;
}
