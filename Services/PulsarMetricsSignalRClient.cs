using Microsoft.AspNetCore.SignalR.Client;
using Pulsar.Client.MetricsDashboard.Models;

namespace Pulsar.Client.MetricsDashboard.Services;

public sealed class PulsarMetricsSignalRClient : IAsyncDisposable
{
    private HubConnection? _hubConnection;

    public event Action<PulsarMetricsDashboardSnapshot>? SnapshotReceived;
    public event Action<string?>? ErrorChanged;
    public event Action? ConnectionChanged;

    public bool IsConnected => _hubConnection?.State == HubConnectionState.Connected;
    public string ConnectionState => _hubConnection?.State.ToString() ?? "Disconnected";

    public async Task<PulsarMetricsDashboardSnapshot?> ConnectAsync(
        PulsarMetricsServiceOptions service,
        CancellationToken cancellationToken = default)
    {
        await StopAsync();

        if (string.IsNullOrWhiteSpace(service.SignalRHub))
            return null;

        _hubConnection = new HubConnectionBuilder()
            .WithUrl(service.SignalRHub)
            .WithAutomaticReconnect()
            .Build();

        _hubConnection.On<PulsarMetricsDashboardSnapshot>("metricsSnapshot", snapshot =>
        {
            SnapshotReceived?.Invoke(snapshot);
            ErrorChanged?.Invoke(null);
        });

        _hubConnection.Reconnecting += ex =>
        {
            ErrorChanged?.Invoke(ex is null ? "SignalR reconnecting." : $"SignalR reconnecting: {ex.Message}");
            ConnectionChanged?.Invoke();
            return Task.CompletedTask;
        };

        _hubConnection.Reconnected += _ =>
        {
            ErrorChanged?.Invoke(null);
            ConnectionChanged?.Invoke();
            return Task.CompletedTask;
        };

        _hubConnection.Closed += ex =>
        {
            ErrorChanged?.Invoke(ex is null ? "SignalR disconnected." : $"SignalR disconnected: {ex.Message}");
            ConnectionChanged?.Invoke();
            return Task.CompletedTask;
        };

        await _hubConnection.StartAsync(cancellationToken);
        ConnectionChanged?.Invoke();

        return await _hubConnection.InvokeAsync<PulsarMetricsDashboardSnapshot>(
            "GetSnapshot",
            cancellationToken);
    }

    public async Task StopAsync()
    {
        if (_hubConnection is null)
            return;

        await _hubConnection.DisposeAsync();
        _hubConnection = null;
        ConnectionChanged?.Invoke();
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync();
    }
}
