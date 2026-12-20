namespace DonationHub.Domain.Common
{
    public interface IResult<TSelf>
        where TSelf : Result
    {
        static abstract TSelf Failure(Error error);
    }
}