using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Narthex.Application.Abstractions;

namespace Narthex.AcceptanceTests.Fixtures;

/// <summary>
/// Boots the real API host against the throwaway PostgreSQL container, pointing the runtime and system
/// connection strings at their respective roles. Replaces the SMTP sender with a <see cref="CapturingEmailSender"/>
/// so tests can read OTP codes and assert channel discipline without touching a mail server. Runs in the
/// "Testing" environment so HTTPS redirection is skipped.
/// </summary>
public sealed class NarthexApiFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;
    private readonly string _systemConnectionString;

    public NarthexApiFactory(string connectionString, string systemConnectionString)
    {
        _connectionString = connectionString;
        _systemConnectionString = systemConnectionString;
    }

    /// <summary>Captures every email the host sends, for OTP retrieval and channel-discipline assertions.</summary>
    public CapturingEmailSender EmailSender { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Narthex"] = _connectionString,
                ["ConnectionStrings:NarthexSystem"] = _systemConnectionString,
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEmailSender>();
            services.AddSingleton<IEmailSender>(EmailSender);
        });
    }
}
