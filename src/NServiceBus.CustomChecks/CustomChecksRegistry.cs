namespace NServiceBus.CustomChecks;

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

sealed class CustomChecksRegistry
{
    readonly HashSet<ICustomCheckWrapper> customChecks = [];

    [RequiresUnreferencedCode("Uses reflection to create instances of custom check types.")]
    public void AddScannedTypes(IEnumerable<Type> availableTypes)
    {
        ArgumentNullException.ThrowIfNull(availableTypes);

        foreach (var checkType in availableTypes.Where(IsCustomCheck))
        {
            _ = customChecks.Add(new CustomCheckWrapper(checkType));
        }
    }

    static bool IsCustomCheck(Type t) => typeof(ICustomCheck).IsAssignableFrom(t) && !(t.IsAbstract || t.IsInterface);

    public void AddCheck<[DynamicallyAccessedMembers(DynamicMemberTypeAccess.CustomCheck)] TCustomCheck>() where TCustomCheck : class, ICustomCheck => customChecks.Add(new CustomCheckWrapper(typeof(TCustomCheck)));

    public IReadOnlyCollection<Type> GetAllCheckTypes() => [.. customChecks.Select(w => w.CheckType)];

    public IReadOnlyCollection<ICustomCheckWrapper> Initialize(IServiceProvider provider)
    {
        foreach (var check in customChecks)
        {
            check.Initialize(provider);
        }
        return [.. customChecks];
    }
}