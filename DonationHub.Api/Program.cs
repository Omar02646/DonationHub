using DonationHub.Api.ExceptionHandling;
using DonationHub.Api.Extensions;
using DonationHub.Api.OpenApi;
using DonationHub.Application;
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.Infrastructure;
using DonationHub.Infrastructure.Identity;
using DonationHub.Infrastructure.Options;
using DonationHub.Infrastructure.Persistence;
using DonationHub.Infrastructure.Seeding;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter<CampaignStatus>()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var fieldErrors = context.ModelState
            .Where(entry => entry.Value != null &&
                            entry.Value.Errors.Count > 0)
            .GroupBy(entry =>
                string.IsNullOrWhiteSpace(entry.Key)
                    ? "body"
                    : entry.Key)
            .ToDictionary(
                group => group.Key,
                _ => new[]
                {
                    "The supplied value is invalid or missing."
                });

        var error = new ValidationError(fieldErrors);

        return error.ToProblemDetailsResult(context.HttpContext);
    };
});


builder.Services.AddOpenApi(options =>
{
    // 1. Register Bearer security scheme
    options.AddDocumentTransformer<
        BearerSecuritySchemeTransformer>();

    // 2. Apply Bearer requirement to protected endpoints
    options.AddOperationTransformer(
        (operation, context, cancellationToken) =>
        {
            var metadata = context.Description
                .ActionDescriptor.EndpointMetadata;

            var requiresAuthorization = metadata
                .OfType<IAuthorizeData>()
                .Any();

            var allowsAnonymous = metadata
                .OfType<IAllowAnonymous>()
                .Any();

            if (requiresAuthorization && !allowsAnonymous)
            {
                operation.Security ??=
                    new List<OpenApiSecurityRequirement>();

                operation.Security.Add(
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(
                            "Bearer",
                            context.Document)] = []
                    });
            }

            return Task.CompletedTask;
        });
});



builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddJwtAuthentication();


builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails =
        ErrorExtensions.CustomizeFrameworkProblemDetails;
});


if (builder.Environment.IsDevelopment())
{
    builder.Services
        .AddOptions<DevelopmentSeedOptions>()
        .Bind(builder.Configuration.GetSection(
            DevelopmentSeedOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();
}




var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}



using (var scope = app.Services.CreateScope())
{
    // Seeding runs before the host starts, so validate required options here first.
    app.Services.GetRequiredService<IStartupValidator>().Validate();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    var adminOptions = scope.ServiceProvider
        .GetRequiredService<IOptions<SeedAdminOptions>>();
    var developmentOptions = app.Environment.IsDevelopment()
        ? scope.ServiceProvider.GetRequiredService<IOptions<DevelopmentSeedOptions>>().Value
        : null;

    var timeProvider = scope.ServiceProvider
    .GetRequiredService<TimeProvider>();

    var admin = adminOptions.Value;
    await IdentitySeeder.ValidateSeedPasswordAsync(
        userManager, admin.Email, admin.FullName, admin.Password, "SeedAdmin:Password",timeProvider);

    if (developmentOptions is not null)
    {
        await DevelopmentSeeder.ValidatePasswordsAsync(userManager, developmentOptions,timeProvider);
    }

    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

    await IdentitySeeder.SeedRolesAsync(roleManager);

    var dbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await IdentitySeeder.SeedAdminAsync(
        userManager,
        adminOptions,
        dbContext,
        timeProvider);



    if (developmentOptions is not null)
    {
        var categoryRepository = scope.ServiceProvider
            .GetRequiredService<IGenericRepository<Category, Guid>>();

        var unitOfWork = scope.ServiceProvider
            .GetRequiredService<IUnitOfWork>();

        await DevelopmentSeeder.SeedAsync(
            userManager,
            dbContext,
            categoryRepository,
            unitOfWork,
            developmentOptions,
            timeProvider,
            CancellationToken.None
            );
    }

}



// Configure the HTTP request pipeline.

app.UseExceptionHandler();

app.UseStatusCodePages(async statusCodeContext =>
{
    var httpContext = statusCodeContext.HttpContext;

    var problemDetails = new ProblemDetails
    {
        Status = httpContext.Response.StatusCode
    };

    ErrorExtensions.CustomizeFrameworkProblemDetails(
        new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        });

    await httpContext.Response.WriteAsJsonAsync(
        problemDetails,
        options: null,
        contentType: "application/problem+json",
        cancellationToken: httpContext.RequestAborted);
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();




app.Run();
