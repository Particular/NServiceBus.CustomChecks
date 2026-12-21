namespace NServiceBus.CustomChecks;

using System;
using System.Diagnostics.CodeAnalysis;
using Features;
using Hosting;
using Microsoft.Extensions.DependencyInjection;
using NServiceBus;
using Transport;

sealed class CustomChecksFeature : Feature
{
    public CustomChecksFeature() => Defaults(s => s.SetDefault(new CustomChecksRegistry()));

    protected override void Setup(FeatureConfigurationContext context)
    {
        var registry = context.Settings.Get<CustomChecksRegistry>();

        if (IsReflectionEnabled)
        {
            registry.AddScannedTypes(context.Settings.GetAvailableTypes());
        }

        context.Settings.TryGet("NServiceBus.CustomChecks.Ttl", out TimeSpan? ttl);

        var serviceControlQueue = context.Settings.Get<string>("NServiceBus.CustomChecks.Queue");

        context.RegisterStartupTask(sp =>
        {
            var wrappers = registry.Initialize(sp);

            // ReceiveAddresses is not registered on send-only endpoints
            var backend = new ServiceControlBackend(serviceControlQueue, sp.GetService<ReceiveAddresses>());

            return new CustomChecksStartup(
                wrappers,
                sp.GetRequiredService<IMessageDispatcher>(),
                backend,
                sp.GetRequiredService<HostInformation>(),
                context.Settings.EndpointName(),
                ttl);
        });
    }

    [FeatureSwitchDefinition("NServiceBus.IsReflectionEnabled")]
    [FeatureGuard(typeof(RequiresUnreferencedCodeAttribute))]
#pragma warning disable IL4000 // NServiceBus.targets turns the switch off for trimmed and Native AOT publishing.
    static bool IsReflectionEnabled => !AppContext.TryGetSwitch("NServiceBus.IsReflectionEnabled", out var enabled) || enabled;
#pragma warning restore IL4000
}