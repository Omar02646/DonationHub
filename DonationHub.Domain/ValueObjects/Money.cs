using DonationHub.Domain.Common;

namespace DonationHub.Domain.ValueObjects
{
    public sealed class Money : ValueObject
    {
        public decimal Amount { get; }
        public string Currency { get; }



        public Money(decimal amount, string currency)
        {
            if (amount <= 0)
            {
                throw new ArgumentException(
                    "Amount must be greater than zero.",
                    nameof(amount));
            }

            if (string.IsNullOrWhiteSpace(currency))
            {
                throw new ArgumentException(
                    "Currency is required.",
                    nameof(currency));
            }

            currency = currency.Trim().ToUpperInvariant();

            if (currency.Length != 3 ||
                currency.Any(c => c < 'A' || c > 'Z'))
            {
                throw new ArgumentException(
                    "Currency must be a 3-letter code.",
                    nameof(currency));
            }

            Amount = amount;
            Currency = currency;
        }


        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }
    }
}