using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Auth.Refresh
{
    public record RefreshOutcome(
        bool Succeeded,
        string? ErrorCode=null,
        string? AccessToken=null,
        string? RefreshToken = null


       );
    
   
}
