
namespace DonationHub.Domain.Common
{
    public static class Errors
    {
        public static class Validation
        {
            public static readonly Error Failed = new(
                "Validation.Failed",
                "One or more validation errors occurred.",
                ErrorType.Validation);
        }

        public static class Auth
        {
            public static readonly Error InvalidCredentials = new(
                "Auth.InvalidCredentials",
                "Invalid email or password.",
                ErrorType.Unauthorized);

            public static readonly Error EmailAlreadyExists = new(
                "Auth.EmailAlreadyExists",
                "The email address is already registered.",
                ErrorType.Conflict);

            public static readonly Error RefreshTokenInvalid = new(
                "Auth.RefreshTokenInvalid",
                "The refresh token is invalid, expired or revoked.",
                ErrorType.Unauthorized);

            public static readonly Error AccountDeactivated = new(
                "Auth.AccountDeactivated",
                "The account is deactivated.",
                ErrorType.Forbidden);
        }

        public static class Category
        {
            public static readonly Error NotFound = new(
                "Category.NotFound",
                "The specified category was not found.",
                ErrorType.NotFound);

            public static readonly Error HasCampaigns = new(
                "Category.HasCampaigns",
                "The category cannot be deleted because it has associated campaigns.",
                ErrorType.Conflict);

            public static readonly Error NameAlreadyExists = new(
                "Category.NameAlreadyExists",
                "A category with the same name already exists.",
                ErrorType.Conflict);
        }

        public static class Campaign
        {
            public static readonly Error NotFound = new(
                "Campaign.NotFound",
                "The specified campaign was not found.",
                ErrorType.NotFound);

            public static readonly Error NotActive = new(
                "Campaign.NotActive",
                "The campaign is not active.",
                ErrorType.Conflict);

            public static readonly Error GoalBelowRaised = new(
                "Campaign.GoalBelowRaised",
                "The goal amount cannot be lower than the raised amount.",
                ErrorType.UnprocessableEntity);

            public static readonly Error EndDateInPast = new(
                "Campaign.EndDateInPast",
                "The campaign end date must be in the future.",
                ErrorType.UnprocessableEntity);

            public static readonly Error ConcurrencyConflict = new(
                "Campaign.ConcurrencyConflict",
                "The campaign has been modified by another request.",
                ErrorType.Conflict);
        }

        public static class Donation
        {
            public static readonly Error NotFound = new(
                "Donation.NotFound",
                "The specified donation was not found.",
                ErrorType.NotFound);

            public static readonly Error AmountOutOfRange = new(
                "Donation.AmountOutOfRange",
                "The donation amount is outside the allowed range.",
                ErrorType.UnprocessableEntity);

            public static readonly Error InvalidState = new(
                "Donation.InvalidState",
                "The donation is already in a final state.",
                ErrorType.Conflict);
        }

        public static class Common
        {
            public static readonly Error RateLimited = new(
                "Common.RateLimited",
                "Too many requests.",
                ErrorType.TooManyRequests);

            public static readonly Error UnexpectedError = new(
                "Common.UnexpectedError",
                "An unexpected error occurred.",
                ErrorType.Failure);
        }

        public static class File
        {
            public static readonly Error InvalidType = new(
                "File.InvalidType",
                "The file type is not allowed.",
                ErrorType.Validation);

            public static readonly Error TooLarge = new(
                "File.TooLarge",
                "The file exceeds the maximum allowed size.",
                ErrorType.PayloadTooLarge);
        }

        public static class Payment
        {
            public static readonly Error InvalidSignature = new(
                "Payment.InvalidSignature",
                "The payment webhook signature is invalid.",
                ErrorType.Validation);
        }

        public static class Idempotency
        {
            public static readonly Error KeyReusedWithDifferentRequest = new(
                "Idempotency.KeyReusedWithDifferentRequest",
                "The idempotency key was already used with a different request.",
                ErrorType.UnprocessableEntity);
        }
    }
}
