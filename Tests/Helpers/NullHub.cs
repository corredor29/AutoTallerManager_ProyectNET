using Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace AutoTallerManager.Tests.Helpers;

/// <summary>Canal de notificaciones que no envía nada.</summary>
internal sealed class NullHub : IHubContext<NotificationHub>, IHubClients, IClientProxy, IGroupManager
{
    public static readonly NullHub Instance = new();

    public IHubClients Clients => this;
    public IGroupManager Groups => this;
    public IClientProxy All => this;

    public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => this;
    public IClientProxy Client(string connectionId) => this;
    IClientProxy IHubClients<IClientProxy>.Clients(IReadOnlyList<string> connectionIds) => this;
    public IClientProxy Group(string groupName) => this;
    public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => this;
    IClientProxy IHubClients<IClientProxy>.Groups(IReadOnlyList<string> groupNames) => this;
    public IClientProxy User(string userId) => this;
    public IClientProxy Users(IReadOnlyList<string> userIds) => this;

    public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task AddToGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task RemoveFromGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default) => Task.CompletedTask;
}
