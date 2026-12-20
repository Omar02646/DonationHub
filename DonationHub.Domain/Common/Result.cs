using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.Common
{
    public class Result : IResult<Result>
    {
        protected Result(bool isSuccess, Error? error)
        {

            if ((isSuccess&&error !=null)
                ||(!isSuccess&&error is null))
            {

                throw new ArgumentException();
            
            
            }



            IsSuccess = isSuccess;
            Error = error;
        }

        public bool IsSuccess {get;}
        public bool IsFailure => !IsSuccess;
        public Error? Error {get;}





        public static Result Success() {



            
            return new Result(true,null);
        
            
        
        
        }
        public static Result Failure(Error error) {



            return new Result(false,error );
        
            
        
        
        }
    }
}
