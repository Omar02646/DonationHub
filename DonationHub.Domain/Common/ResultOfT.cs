
namespace DonationHub.Domain.Common
{
    public class Result<T> : Result, IResult<Result<T>>
    {
        private readonly T? _value;

        private Result(T? value, bool isSuccess, Error? error)
            : base(isSuccess, error)
        {
            _value = value;
        }

        public T Value
        {
            get
            {
                if (IsFailure)
                {
                    throw new InvalidOperationException(
                        "Cannot access the value of a failed result.");
                }

                return _value!;
            }
        }

        public static Result<T> Success(T value)
        {
            return new Result<T>(value, true, null);
        }

        public new static Result<T> Failure(Error error)
        {
            return new Result<T>(default, false, error);
        }

       

       
    }
}
