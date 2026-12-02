using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Auth.Login
{
    public record LoginOutcome(
       bool Succeeded,
        string? ErrorCode = null,
        string? AccessToken = null,
        string? RefreshToken = null
        );
    
}
