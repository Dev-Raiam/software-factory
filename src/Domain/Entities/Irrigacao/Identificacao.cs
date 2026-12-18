using System.Globalization;
using System.Text;

namespace Irrigacao.Api.Domain.Entities.Irrigacao;

public sealed record Identificacao
{
    public const int TamanhoMaximo = 40;
    public const int TamanhoMaximoArmazenado = 400;
    public const string ObrigatoriaMessage = "A identificação é obrigatória.";
    public const string CaractereInvalidoMessage =
        "A identificação não pode ter quebra de linha nem caractere de controle.";
    public const string TamanhoExcedidoMessage = "A identificação pode ter até 40 caracteres.";

    private Identificacao(string valor, string chaveComparacao)
    {
        Valor = valor;
        ChaveComparacao = chaveComparacao;
    }

    public string Valor { get; }

    public string ChaveComparacao { get; }

    public static Identificacao Criar(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            throw new ArgumentException(ObrigatoriaMessage, nameof(texto));
        }

        if (texto.Any(EhQuebraOuControle))
        {
            throw new ArgumentException(CaractereInvalidoMessage, nameof(texto));
        }

        var valor = texto.Trim();
        if (
            new StringInfo(valor).LengthInTextElements > TamanhoMaximo
            || valor.Length > TamanhoMaximoArmazenado
        )
        {
            throw new ArgumentException(TamanhoExcedidoMessage, nameof(texto));
        }

        return new Identificacao(valor, ChaveDe(valor));
    }

    private static bool EhQuebraOuControle(char caractere) =>
        char.IsControl(caractere) || caractere is '\u2028' or '\u2029';

    private static string ChaveDe(string valor)
    {
        var semAcentos = new StringBuilder(valor.Length);
        foreach (var caractere in valor.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
            {
                semAcentos.Append(caractere);
            }
        }

        return semAcentos.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
    }
}
