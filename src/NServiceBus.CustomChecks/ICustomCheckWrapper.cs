namespace NServiceBus.CustomChecks;

using System;
using System.Diagnostics.CodeAnalysis;

interface ICustomCheckWrapper : ICustomCheck, IAsyncDisposable, IEquatable<ICustomCheckWrapper>
{
    [DynamicallyAccessedMembers(DynamicMemberTypeAccess.CustomCheck)]
    Type CheckType { get; }
    void Initialize(IServiceProvider provider);
}