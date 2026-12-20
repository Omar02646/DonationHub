using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.Common
{
    public record Error(
        string Code,
        string Message,
        ErrorType Type
       
        );
   
    
}
