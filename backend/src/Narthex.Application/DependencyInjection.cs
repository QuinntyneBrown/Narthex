using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Narthex.Application.Behaviors;

namespace Narthex.Application;

/// <summary>
/// Registers the Application layer: MediatR 12 (the last Apache-2.0 line), every FluentValidation validator
/// in this assembly, and the validation pipeline behavior.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
