using DonationHub.Application.Common.Abstractions;
using DonationHub.Infrastructure.Identity;
using DonationHub.Infrastructure.Interceptors;
using DonationHub.Infrastructure.Options;
using DonationHub.Infrastructure.Persistence;
using DonationHub.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;  
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure
{
    public static class DependencyInjection
    {





        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddScoped<SoftDeleteInterceptor>();
            services.AddOptions<SqlServerOptions>()
                .Bind(configuration.GetSection("ConnectionStrings"))
                .ValidateDataAnnotations()
                .Validate(
                    options => HasSqlServerDataSource(options.DefaultConnection),
                    "ConnectionStrings:DefaultConnection must specify a valid SQL Server data source.")
                .ValidateOnStart();

            services.AddDbContext<AppDbContext>((serviceProvider, options) =>
            {
                var database = serviceProvider.GetRequiredService<IOptions<SqlServerOptions>>().Value;
                options.UseSqlServer(database.DefaultConnection);

                options.AddInterceptors(
                    serviceProvider.GetRequiredService<SoftDeleteInterceptor>());
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped(
                typeof(IGenericRepository<,>),
                typeof(GenericRepository<,>));

            services.AddScoped<
                    IRefreshTokenRepository,
                    RefreshTokenRepository>();

            services.AddOptions<JwtOptions>()
     .BindConfiguration("Jwt")
     .ValidateDataAnnotations()
     .Validate<TimeProvider>(
         (options, timeProvider) =>
             options.CanSetRefreshTokenExpiry(
                 timeProvider.GetUtcNow().UtcDateTime),
         JwtOptions.InvalidRefreshTokenLifetime)
     .ValidateOnStart();


            services.AddOptions<SeedAdminOptions>()
                .BindConfiguration("SeedAdmin")
                .ValidateDataAnnotations()
                .ValidateOnStart();



            services.AddOptions<DonationOptions>()
                .BindConfiguration("Donation")
                .ValidateDataAnnotations()
                .Validate(
                    options => options.MinAmount > 0 &&
                               options.MaxAmount >= options.MinAmount,
                    "Donation amount limits are invalid.")
                .ValidateOnStart();



            services.AddIdentityCore<ApplicationUser>(options =>
            {
              
                options.Password.RequiredLength = 8;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric =false;
                options.User.RequireUniqueEmail = true;
            
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>();


            services.AddScoped<IApplicationDbContext>(sp =>
                     sp.GetRequiredService<AppDbContext>());


            services.AddSingleton<
                IDatabaseErrorClassifier,
                SqlServerErrorClassifier>();

            services.AddScoped<
                    IIdentityAccountService,
                    IdentityAccountService>();

            services.AddScoped<
            IIdentityUserService,
            IdentityUserService>();

            services.AddScoped<ITokenService, JwtTokenService>();



            return services;
        }

        private static bool HasSqlServerDataSource(string connectionString)
        {
            try
            {
                var connection = new SqlConnectionStringBuilder(connectionString);
                return !string.IsNullOrWhiteSpace(connection.DataSource);
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

    }
}
