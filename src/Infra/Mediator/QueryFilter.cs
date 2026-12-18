using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Api.Infra.Mediator;

public abstract class QueryFilter : Query
{
    public const int FirstPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    [FromQuery(Name = "pagina")]
    [Range(1, int.MaxValue, ErrorMessage = "A página deve ser maior ou igual a 1.")]
    public int Pagina { get; init; } = FirstPage;

    [FromQuery(Name = "tamanhoPagina")]
    [Range(1, int.MaxValue, ErrorMessage = "O tamanho da página deve ser maior ou igual a 1.")]
    public int TamanhoPagina { get; init; } = DefaultPageSize;

    public int Take() => Math.Min(TamanhoPagina, MaxPageSize);

    public int Skip() => (int)Math.Min((long)(Pagina - FirstPage) * Take(), int.MaxValue);
}
