namespace DonationHub.Domain.Common
{
    public sealed record ValidationError(
        IReadOnlyDictionary<string, string[]> FieldErrors)
        : Error(
            Errors.Validation.Failed.Code,
            Errors.Validation.Failed.Message,
            Errors.Validation.Failed.Type);
}