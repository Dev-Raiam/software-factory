using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace Irrigacao.Api.Infra.Results;

public static class BoundaryValidationMvcBuilderExtensions
{
    public const string InvalidValueMessage = "O valor informado é inválido.";

    public static IMvcBuilder AddBoundaryValidation(this IMvcBuilder builder)
    {
        builder.AddMvcOptions(options =>
        {
            options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            SetPortugueseModelBindingMessages(options.ModelBindingMessageProvider);
        });
        builder.AddJsonOptions(options => options.AllowInputFormatterExceptionMessages = false);
        builder.ConfigureApiBehaviorOptions(options =>
            options.InvalidModelStateResponseFactory = context =>
                ResponseResult.BadRequest(Errors(context.ModelState)).ToActionResult()
        );

        return builder;
    }

    public static IEnumerable<KeyValuePair<string, string[]>> Errors(
        ModelStateDictionary modelState
    ) =>
        modelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .Select(entry =>
                KeyValuePair.Create(
                    entry.Key,
                    entry
                        .Value!.Errors.Select(error =>
                            string.IsNullOrEmpty(error.ErrorMessage)
                                ? InvalidValueMessage
                                : error.ErrorMessage
                        )
                        .ToArray()
                )
            );

    private static void SetPortugueseModelBindingMessages(
        DefaultModelBindingMessageProvider provider
    )
    {
        provider.SetMissingBindRequiredValueAccessor(field => $"O campo {field} é obrigatório.");
        provider.SetMissingKeyOrValueAccessor(() => "Um valor é obrigatório.");
        provider.SetMissingRequestBodyRequiredValueAccessor(() =>
            "O corpo da requisição é obrigatório."
        );
        provider.SetValueMustNotBeNullAccessor(value => $"O valor '{value}' é inválido.");
        provider.SetAttemptedValueIsInvalidAccessor(
            (value, field) => $"O valor '{value}' não é válido para o campo {field}."
        );
        provider.SetNonPropertyAttemptedValueIsInvalidAccessor(value =>
            $"O valor '{value}' é inválido."
        );
        provider.SetUnknownValueIsInvalidAccessor(field =>
            $"O valor informado para o campo {field} é inválido."
        );
        provider.SetNonPropertyUnknownValueIsInvalidAccessor(() => InvalidValueMessage);
        provider.SetValueIsInvalidAccessor(value => $"O valor '{value}' é inválido.");
        provider.SetValueMustBeANumberAccessor(field => $"O campo {field} deve ser um número.");
        provider.SetNonPropertyValueMustBeANumberAccessor(() => "O valor deve ser um número.");
    }
}
