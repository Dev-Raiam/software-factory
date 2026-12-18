namespace Irrigacao.Api.Infra.Security;

public static class Funcionalidades
{
    public const string GerenciarIrrigacoes = "FUN_IRR_GERENCIAR_IRRIGACOES";
    public const string AdicionarIrrigacao = "FUN_IRR_ADICIONAR_IRRIGACAO";
    public const string DetalhesIrrigacao = "FUN_IRR_DETALHES_IRRIGACAO";
    public const string AlterarIdentificacao = "FUN_IRR_ALTERAR_IDENTIFICACAO";
    public const string RemoverIrrigacao = "FUN_IRR_REMOVER_IRRIGACAO";
    public const string ArquivarIrrigacao = "FUN_IRR_ARQUIVAR_IRRIGACAO";
    public const string RestaurarIrrigacao = "FUN_IRR_RESTAURAR_IRRIGACAO";

    public static IReadOnlyList<string> All { get; } =
    [
        GerenciarIrrigacoes,
        AdicionarIrrigacao,
        DetalhesIrrigacao,
        AlterarIdentificacao,
        RemoverIrrigacao,
        ArquivarIrrigacao,
        RestaurarIrrigacao,
    ];
}
