#nullable enable

namespace NServiceBus.CustomChecks;

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

sealed class CustomCheckWrapper : ICustomCheckWrapper
{
    ICustomCheck? instance;

    public CustomCheckWrapper([DynamicallyAccessedMembers(DynamicMemberTypeAccess.CustomCheck)] Type checkType) => CheckType = checkType;

    [DynamicallyAccessedMembers(DynamicMemberTypeAccess.CustomCheck)]
    public Type CheckType { get; }

    public string Category
    {
        get
        {
            ArgumentNullException.ThrowIfNull(instance);
            return instance.Category;
        }
    }

    public string Id
    {
        get
        {
            ArgumentNullException.ThrowIfNull(instance);
            return instance.Id;
        }
    }

    public TimeSpan? Interval
    {
        get
        {
            ArgumentNullException.ThrowIfNull(instance);
            return instance.Interval;
        }
    }

    [MemberNotNull(nameof(instance))]
    public void Initialize(IServiceProvider provider) => instance = (ICustomCheck)ActivatorUtilities.CreateInstance(provider, CheckType);

    [DebuggerNonUserCode]
    public Task<CheckResult> PerformCheck(CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return instance.PerformCheck(cancellationToken);
    }

    public bool Equals(ICustomCheckWrapper? other) => other?.CheckType == CheckType;

    public override int GetHashCode() => CheckType.GetHashCode();

    public async ValueTask DisposeAsync()
    {
        if (instance is IAsyncDisposable asyncDisposable)
        {
            await asyncDisposable.DisposeAsync().ConfigureAwait(false);
        }
        else if (instance is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }
}