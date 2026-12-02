using DonationHub.Application.Features.Admin.Staff;
using DonationHub.Application.Features.Auth.Login;
using DonationHub.Application.Features.Auth.Logout;
using DonationHub.Application.Features.Auth.Me;
using DonationHub.Application.Features.Auth.Refresh;
using DonationHub.Application.Features.Auth.Register;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.Abstractions
{
    public interface IAuthService
    {

        Task<RegisterOutcome> RegisterAsync(RegisterRequest request);

        Task<LoginOutcome> LoginAsync(LoginRequest request);

        Task<MeResponse?> GetMeAsync(Guid userId);

        Task<RefreshOutcome> RefreshAsync(RefreshRequest request);


        Task<LogoutOutcome> LogoutAsync(
            Guid userId,
            LogoutRequest request);



        Task<CreateStaffOutcome> CreateStaffAsync(
            CreateStaffRequest request);
    }
}
