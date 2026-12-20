using DonationHub.Domain.Common;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace DonationHub.Application.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse>
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
        where TResponse : Result, IResult<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(
            IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            // 1. Collect validation failures
            var failures = new List<ValidationFailure>();

            // 2. Execute all registered validators
            foreach (var validator in _validators)
            {
                var validationResult = await validator.ValidateAsync(
                    request,
                    cancellationToken);

                failures.AddRange(validationResult.Errors);
            }

            cancellationToken.ThrowIfCancellationRequested();

            // 3. Continue if validation succeeds
            if (failures.Count == 0)
            {
                return await next();
            }

            // 4. Group errors by property name
            var fieldErrors = failures
                .GroupBy(f => f.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(f => f.ErrorMessage)
                          .Distinct()
                          .ToArray());

            // 5. Return failure without executing the handler
            var error = new ValidationError(fieldErrors);

            return TResponse.Failure(error);
        }
    }
}