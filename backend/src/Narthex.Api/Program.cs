using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Narthex.Api.Health;
using Narthex.Api.Logging;
using Narthex.Api.Middleware;
using Narthex.Api.RateLimiting;
using Narthex.Api.Security;
using Narthex.Application;
using Narthex.Application.Abstractions;
using Narthex.Infrastructure;
using Narthex.Infrastructure.Jobs;
using Quartz;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Structured logging with a redaction policy: SensitiveDataMaskingEnricher masks emails and bearer/JWT tokens
// in every log property so no PII reaches the logs (L2-031 c4).
builder.Host.UseSerilog((context, loggerConfiguration) => loggerConfiguration
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.With(new SensitiveDataMaskingEnricher())
    .WriteTo.Console());

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpContextCurrentUser>();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// /health reports the database (NpgSql) and the Quartz scheduler (L2-041 c1). The connection string is
// resolved lazily from the final configuration so test hosts can override it (WebApplicationFactory applies
// its config after Program's setup runs).
builder.Services
    .AddHealthChecks()
    .AddNpgSql(
        sp => sp.GetRequiredService<IConfiguration>().GetConnectionString(InfrastructureConnections.Runtime)!,
        name: "database",
        timeout: TimeSpan.FromSeconds(5))
    .AddCheck<QuartzSchedulerHealthCheck>(QuartzSchedulerHealthCheck.Name, timeout: TimeSpan.FromSeconds(5));

// JWT bearer is the only authentication flow. No cookies, so no CSRF surface (L2-026, L2-036 c2).
var jwtSection = builder.Configuration.GetSection("Jwt");
var signingKey = jwtSection["SigningKey"]
    ?? throw new InvalidOperationException("Jwt:SigningKey is not configured.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Keep custom claim names (notably workspace_id) intact instead of remapping to legacy URIs.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtSection["Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
        };
    });

builder.Services.AddAuthorization();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:4200" };

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()));

// IP rate limit for the OTP-request endpoints (L2-033 c4).
builder.Services.AddOtpRateLimiter();

// Quartz hosting. The occurrence-materialization job (L2-015) runs hourly to keep the rolling 90-day window
// filled; new gatherings are also materialized inline at creation, so the first run is deferred an hour rather
// than firing at startup. The reminder-dispatch job is added in week 3 (L2-021).
builder.Services.AddQuartz(quartz =>
{
    var materializationJob = new JobKey(OccurrenceMaterializationJob.JobName);
    quartz.AddJob<OccurrenceMaterializationJob>(materializationJob);
    quartz.AddTrigger(trigger => trigger
        .ForJob(materializationJob)
        .WithIdentity($"{OccurrenceMaterializationJob.JobName}-trigger")
        .StartAt(DateBuilder.FutureDate(1, IntervalUnit.Hour))
        .WithSimpleSchedule(schedule => schedule.WithIntervalInHours(1).RepeatForever()));
});
builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

var app = builder.Build();

app.UseSerilogRequestLogging();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();

if (!app.Environment.IsEnvironment("Testing"))
{
    app.UseHttpsRedirection();
}

app.UseCors();
app.UseAuthentication();
app.UseMiddleware<TenantContextMiddleware>();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

app.Run();

/// <summary>Exposed so the acceptance-test <c>WebApplicationFactory&lt;Program&gt;</c> can bootstrap the host.</summary>
public partial class Program
{
}
