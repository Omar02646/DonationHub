
using Azure.Core;
using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Features.Admin.Staff;
using DonationHub.Application.Features.Auth.Login;
using DonationHub.Application.Features.Auth.Logout;
using DonationHub.Application.Features.Auth.Me;
using DonationHub.Application.Features.Auth.Refresh;
using DonationHub.Application.Features.Auth.Register;
using DonationHub.Domain.Entities;
using DonationHub.Infrastructure.Options;
using DonationHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace DonationHub.Infrastructure.Identity
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _dbContext;

        private readonly JwtOptions _jwtOptions;

        private readonly IGenericRepository<RefreshToken, Guid>
         _refreshTokenRepository;

        private readonly IUnitOfWork _unitOfWork;

        private readonly IRefreshTokenRepository _refreshTokenLookupRepository;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            AppDbContext dbContext,
            IOptions<JwtOptions> options,
            IGenericRepository<RefreshToken, Guid> refreshTokenRepository,
            IRefreshTokenRepository refreshTokenLookupRepository,
              IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _dbContext = dbContext;
            _jwtOptions = options.Value;
            _refreshTokenRepository = refreshTokenRepository;
            _refreshTokenLookupRepository = refreshTokenLookupRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<LoginOutcome> LoginAsync(LoginRequest request)
        {

            var user = await _userManager.FindByEmailAsync(
                                          request.Email);

           

            if (user is null)
            {
                return new LoginOutcome(
                    
                    false,
                    "Auth.InvalidCredentials"

                    ); 
                
                    
                
            
            }

           

           var flag = await _userManager.CheckPasswordAsync(user,request.Password);

            if (!flag)
            {
                return new LoginOutcome(

                   false,
                   "Auth.InvalidCredentials"

                   );


            }

           

            if (!user.IsActive) {

                return new LoginOutcome(

                 false,
                 "Auth.AccountDeactivated"

                 );


            }


            var accessToken = await GenerateAccessTokenAsync(user);

            var nowUtc = DateTime.UtcNow;

           
            var refreshToken = GenerateRefreshToken();

           
            var refreshTokenHash = HashRefreshToken(refreshToken);

            
            var refreshTokenEntity = new RefreshToken(
                user.Id,
                refreshTokenHash,
                nowUtc,
                _jwtOptions.GetRefreshTokenExpiry(nowUtc)
            );


            
            await _refreshTokenRepository.AddAsync(refreshTokenEntity);

            await _unitOfWork.CompleteAsync();

            
            return new LoginOutcome(
                true,
                AccessToken: accessToken,
                RefreshToken: refreshToken);





        }

        public Task<RegisterOutcome> RegisterAsync(RegisterRequest request) =>
            RetryUserCreationAfterDeadlockAsync(() => RegisterUserAsync(request));

        private async Task<RegisterOutcome> RegisterUserAsync(
            RegisterRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is not null)
            {
                return new RegisterOutcome(
                    false,
                    "Auth.EmailAlreadyExists");
            }

          await using var transaction =
                await _dbContext.Database.BeginTransactionAsync();


            var Appuser = new ApplicationUser(request.Email,
                request.FullName,
                DateTime.UtcNow,
                request.PreferredLanguage);

            var result = await CreateUserAsync(Appuser, request.Password);

            if (!result.Succeeded)
            {
                var duplicateEmail = result.Errors.Any(error =>
                         error.Code == "DuplicateEmail" ||
                         error.Code == "DuplicateUserName");

                if (duplicateEmail)
                {
                    return new RegisterOutcome(
                        false,
                        "Auth.EmailAlreadyExists");
                }

                return new RegisterOutcome(
                    false,
                    Errors: result.Errors
                        .Select(error => error.Description)
                        .ToList());
            }

           var roleResult= await _userManager.AddToRoleAsync(Appuser,"Donor");

            if (!roleResult.Succeeded)
            {

                return new RegisterOutcome(
                        false,
                        Errors: roleResult.Errors
                            .Select(error => error.Description)
                            .ToList());

            }

            await transaction.CommitAsync();

            return new RegisterOutcome(true);

        }




        private async Task<TResult> RetryUserCreationAfterDeadlockAsync<TResult>(
            Func<Task<TResult>> createUser)
        {
            const int maxRetries = 3;

            for (var attempt = 0; ; attempt++)
            {
                try
                {
                    return await createUser();
                }
                catch (Exception exception) when (attempt < maxRetries &&
                    exception.GetBaseException() is SqlException { Number: 1205 })
                {
                    // SQL Server rolled back the victim transaction. Retry the full operation
                    // so the next lookup can see an account committed by the winning request.
                    _dbContext.ChangeTracker.Clear();
                    await Task.Delay(Random.Shared.Next(20, 60) * (attempt + 1));
                }
            }
        }

        private async Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password)
        {
            try
            {
                return await _userManager.CreateAsync(user, password);
            }
            catch (DbUpdateException exception) when (IsDuplicateUserEmail(exception))
            {
                _dbContext.Entry(user).State = EntityState.Detached;
                return IdentityResult.Failed(_userManager.ErrorDescriber.DuplicateEmail(user.Email!));
            }
        }

        private static bool IsDuplicateUserEmail(DbUpdateException exception)
        {
            if (exception.InnerException is not SqlException sqlException)
            {
                return false;
            }

            foreach (SqlError error in sqlException.Errors)
            {
                if (error.Number is not (2601 or 2627))
                {
                    continue;
                }

                // SQL Server quotes the object and index or constraint before the duplicate value.
                var fields = error.Message.Split('\'', 5);
                if (fields.Length != 5)
                {
                    continue;
                }

                var table = error.Number == 2601 ? fields[1] : fields[3];
                var index = error.Number == 2601 ? fields[3] : fields[1];
                if ((table == "AspNetUsers" || table.EndsWith(".AspNetUsers", StringComparison.Ordinal)) &&
                    index is "EmailIndex" or "UserNameIndex")
                {
                    return true;
                }
            }

            return false;
        }

        private async Task<string> GenerateAccessTokenAsync(
            ApplicationUser user)
        {
            // 1. Create claims: UserId, Email


            var authClaims = new List<Claim>
{
                        new Claim(
                             ClaimTypes.NameIdentifier,
                             user.Id.ToString()),

                        new Claim(
                            ClaimTypes.Email,
                            user.Email ?? throw new InvalidOperationException(
                                "User email is missing."))
                             };

            var userRoles = await _userManager.GetRolesAsync(user);

            foreach (var role in userRoles)
            {
                authClaims.Add(
                    new Claim(ClaimTypes.Role, role));
            }


            // 3. Create signing key
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
            // 4. Create JWT with 15-minute default expiry
            //    using JwtOptions.ExpiryMinutes
          
            var AccessToken = new JwtSecurityToken(

                  issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: authClaims,
                expires: DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes),
                signingCredentials: new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256Signature)
                
                


                );




            // 5. Return serialized JWT

            return new JwtSecurityTokenHandler().WriteToken(AccessToken);
        }



        private static string GenerateRefreshToken()
        {
            byte[] randomBytes = RandomNumberGenerator.GetBytes(64);

            string refreshToken = Convert.ToBase64String(randomBytes);

            return refreshToken;
        }




        private static string HashRefreshToken(string refreshToken)
        {
            var bytes = Encoding.UTF8.GetBytes(refreshToken);

            var hash = SHA256.HashData(bytes);

            var hashString = Convert.ToHexString(hash);

            return hashString;
        }

        public async Task<MeResponse?> GetMeAsync(Guid userId)
        {

          

          var user =  await _userManager.FindByIdAsync(userId.ToString());

          
            if (user is null) return null;
           
         var userRoles =   await _userManager.GetRolesAsync(user);




            return new MeResponse(
                          user.Id,
                          user.Email ?? throw new InvalidOperationException(
                             "User email is missing."),
                         user.FullName,
                         user.PreferredLanguage,
                         userRoles.ToList());

        }




        public async Task<RefreshOutcome> RefreshAsync(
            RefreshRequest request)
        {
            
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return new RefreshOutcome(
                    false,
                    "Auth.RefreshTokenInvalid");
            }

        
            var tokenHash = HashRefreshToken(request.RefreshToken);

          
            var storedToken = await _refreshTokenLookupRepository
                .GetByTokenHashAsync(tokenHash);

            if (storedToken is null)
            {
                return new RefreshOutcome(
                    false,
                    "Auth.RefreshTokenInvalid");
            }

            
            var nowUtc = DateTime.UtcNow;

            if (!storedToken.IsActive(nowUtc))
            {
                return new RefreshOutcome(
                    false,
                    "Auth.RefreshTokenInvalid");
            }

            
            var user = await _userManager.FindByIdAsync(
                storedToken.UserId.ToString());

            if (user is null)
            {
                return new RefreshOutcome(
                    false,
                    "Auth.RefreshTokenInvalid");
            }

           
            if (!user.IsActive)
            {
                return new RefreshOutcome(
                    false,
                    "Auth.AccountDeactivated");
            }

          
            var newAccessToken =
                await GenerateAccessTokenAsync(user);

            
            var newRefreshToken = GenerateRefreshToken();

           
            var newRefreshTokenHash =
                HashRefreshToken(newRefreshToken);

            
            var newRefreshTokenEntity = new RefreshToken(
                user.Id,
                newRefreshTokenHash,
                nowUtc,
                _jwtOptions.GetRefreshTokenExpiry(nowUtc)
            );

         
            await using var transaction =
                await _dbContext.Database.BeginTransactionAsync();

            
            await _refreshTokenRepository.AddAsync(
                newRefreshTokenEntity);

            await _unitOfWork.CompleteAsync();

            
            var revoked = await _refreshTokenLookupRepository
                .TryRevokeAsync(
                    storedToken.Id,
                    nowUtc,
                    newRefreshTokenEntity.Id);

            if (!revoked)
            {
                
                
                return new RefreshOutcome(
                    false,
                    "Auth.RefreshTokenInvalid");
            }

            
            await transaction.CommitAsync();

           
            return new RefreshOutcome(
                true,
                AccessToken: newAccessToken,
                RefreshToken: newRefreshToken);
        }




        public async Task<LogoutOutcome> LogoutAsync(
            Guid userId,
            LogoutRequest request)
        {
            if (userId == Guid.Empty ||
                string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return new LogoutOutcome(
                    false,
                    "Auth.RefreshTokenInvalid");
            }

            var tokenHash = HashRefreshToken(request.RefreshToken);

       
            var revoked = await _unitOfWork.RefreshTokens
                .TryRevokeForLogoutAsync(
                    tokenHash,
                    userId,
                    DateTime.UtcNow);

            
            if (!revoked)
            {
                return new LogoutOutcome(
                    false,
                    "Auth.RefreshTokenInvalid");
            }

            return new LogoutOutcome(true);
        }



        public Task<CreateStaffOutcome> CreateStaffAsync(CreateStaffRequest request) =>
            RetryUserCreationAfterDeadlockAsync(() => CreateStaffUserAsync(request));

        private async Task<CreateStaffOutcome> CreateStaffUserAsync(
            CreateStaffRequest request)
        {
  

            var isValidRole =
                request.Role == "Admin" ||
                request.Role == "CampaignManager";

            if (!isValidRole)
            {
                return new CreateStaffOutcome(
                    false,
                    Errors: new[]
                    {
                "Role must be Admin or CampaignManager."
                    });
            }

           

            var existingUser = await _userManager.FindByEmailAsync(
              request.Email);

            if (existingUser is not null)
            {
                return new CreateStaffOutcome(
                    false,
                    "Auth.EmailAlreadyExists");
            }

           
            await using var transaction =
                await _dbContext.Database.BeginTransactionAsync();
            var appUser = new ApplicationUser(
                
                request.Email,
                request.FullName,
                DateTime.UtcNow,
                request.PreferredLanguage
               
                );

         

            var userResult = await CreateUserAsync(appUser, request.TemporaryPassword);

            if (!userResult.Succeeded)
            {
                var duplicateEmail = userResult.Errors.Any(
                    error => error.Code == "DuplicateEmail" ||
                             error.Code == "DuplicateUserName");

                if (duplicateEmail)
                {
                    return new CreateStaffOutcome(
                        false,
                        "Auth.EmailAlreadyExists");
                }

                return new CreateStaffOutcome(
                    false,
                    Errors: userResult.Errors
                        .Select(error => error.Description)
                        .ToList());
            }


            var userInRoleResult = await _userManager.AddToRoleAsync(appUser, request.Role);

            if (!userInRoleResult.Succeeded)
            {
                return new CreateStaffOutcome(
                    false,
                    Errors: userInRoleResult.Errors
                        .Select(error => error.Description)
                        .ToList());
            }



            await transaction.CommitAsync();

            return new CreateStaffOutcome(
                true,
                UserId: appUser.Id);

            
        }



    }
}
