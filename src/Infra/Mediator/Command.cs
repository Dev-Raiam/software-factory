using System.ComponentModel.DataAnnotations;

namespace Irrigacao.Api.Infra.Mediator;

public abstract class Command
{
    public virtual IEnumerable<ValidationResult> Validate() => [];
}
