using System.Text.Json;
using FluentValidation.Results;

namespace Api.Common;

public static class ValidationExtensions
{
    public static Error ToError(this ValidationResult v) => Error.Validation("Dados inválidos.",
        v.Errors.GroupBy(e => JsonNamingPolicy.CamelCase.ConvertName(e.PropertyName))
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
}
