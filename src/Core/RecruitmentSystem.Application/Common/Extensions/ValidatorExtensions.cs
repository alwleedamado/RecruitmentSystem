using FluentValidation;
using ValidationException = RecruitmentSystem.Domain.Exceptions.ValidationException;

namespace RecruitmentSystem.Application.Common.Extensions;

public static class ValidatorExtensions
{
    /// <summary>
    /// Validates the given instance and throws the project's domain ValidationException
    /// (caught by the global exception handler) if validation fails.
    /// </summary>
    public static async Task ValidateAndThrowDomainAsync<T>(
        this IValidator<T> validator,
        T instance,
        CancellationToken cancellationToken = default)
    {
        var result = await validator.ValidateAsync(instance, cancellationToken);

        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());

            throw new ValidationException(errors);
        }
    }
}
