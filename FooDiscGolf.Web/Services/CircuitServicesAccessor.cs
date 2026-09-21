using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FooDiscGolf.Web.Services;

/// <summary>
/// IHttpClientFactory builds message handlers in their own DI scope, so a
/// DelegatingHandler cannot inject the Blazor circuit's services (for
/// example the circuit's AuthenticationStateProvider). This accessor
/// exposes the current circuit's service provider to code running inside
/// that circuit (including handlers), using an AsyncLocal that is set for
/// every inbound circuit activity.
///
/// Pattern from Microsoft's Blazor "additional security scenarios" docs
/// (circuit activity handler).
/// </summary>
public sealed class CircuitServicesAccessor
{
    private static readonly AsyncLocal<IServiceProvider?> BlazorServices = new();

    /// <summary>
    /// The current circuit's services, or null when the code is not
    /// running inside a Blazor circuit (static SSR, prerendering,
    /// minimal API endpoints).
    /// </summary>
    public IServiceProvider? Services
    {
        get => BlazorServices.Value;
        set => BlazorServices.Value = value;
    }
}

internal sealed class ServicesAccessorCircuitHandler : CircuitHandler
{
    private readonly IServiceProvider _services;
    private readonly CircuitServicesAccessor _accessor;

    public ServicesAccessorCircuitHandler(
        IServiceProvider services,
        CircuitServicesAccessor accessor)
    {
        _services = services;
        _accessor = accessor;
    }

    public override Func<CircuitInboundActivityContext, Task>
        CreateInboundActivityHandler(
            Func<CircuitInboundActivityContext, Task> next)
    {
        return async context =>
        {
            _accessor.Services = _services;

            try
            {
                await next(context);
            }
            finally
            {
                _accessor.Services = null;
            }
        };
    }
}

public static class CircuitServicesServiceCollectionExtensions
{
    public static IServiceCollection AddCircuitServicesAccessor(
        this IServiceCollection services)
    {
        services.TryAddSingleton<CircuitServicesAccessor>();

        services.TryAddEnumerable(
            ServiceDescriptor.Scoped<
                CircuitHandler,
                ServicesAccessorCircuitHandler>());

        return services;
    }
}
