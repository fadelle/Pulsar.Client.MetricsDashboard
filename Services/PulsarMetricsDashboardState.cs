using Microsoft.Extensions.Options;
using Pulsar.Client.MetricsDashboard.Models;

namespace Pulsar.Client.MetricsDashboard.Services;

public sealed class PulsarMetricsDashboardState : IAsyncDisposable
{
    private readonly PulsarMetricsApiClient _apiClient;
    private readonly PulsarMetricsSignalRClient _signalRClient;

    public PulsarMetricsDashboardState(
        IOptions<PulsarMetricsDashboardOptions> options,
        PulsarMetricsApiClient apiClient,
        PulsarMetricsSignalRClient signalRClient)
    {
        _apiClient = apiClient;
        _signalRClient = signalRClient;

        Services = options.Value.Services
            .Where(service => !string.IsNullOrWhiteSpace(service.Name))
            .ToArray();

        _signalRClient.SnapshotReceived += OnSnapshotReceived;
        _signalRClient.ErrorChanged += OnSignalRErrorChanged;
        _signalRClient.ConnectionChanged += NotifyChanged;
    }

    public event Action? Changed;

    public IReadOnlyList<PulsarMetricsServiceOptions> Services { get; }
    public PulsarMetricsServiceOptions? SelectedService { get; private set; }
    public PulsarMetricsDashboardSnapshot? Snapshot { get; private set; }
    public string? Error { get; private set; }
    public bool IsLoading { get; private set; }
    public bool IsResetting { get; private set; }
    public bool IsUpdatingSettings { get; private set; }
    public bool IsLiveConnected => _signalRClient.IsConnected;
    public string ConnectionState => _signalRClient.ConnectionState;

    public IReadOnlyCollection<TopicMetricsSnapshot> Topics => Snapshot?.Topics ?? Array.Empty<TopicMetricsSnapshot>();

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (SelectedService is null && Services.Count > 0)
        {
            await SelectServiceAsync(Services[0], cancellationToken);
        }
    }

    public async Task SelectServiceAsync(PulsarMetricsServiceOptions service, CancellationToken cancellationToken = default)
    {
        if (ReferenceEquals(SelectedService, service) && Snapshot is not null)
            return;

        await _signalRClient.StopAsync();

        SelectedService = service;
        Snapshot = null;
        Error = null;
        IsLoading = true;
        NotifyChanged();

        await LoadSnapshotFromRestAsync(service, cancellationToken);
        await ConnectHubAsync(service, cancellationToken);

        IsLoading = false;
        NotifyChanged();
    }

    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        if (SelectedService is null)
            return;

        IsLoading = true;
        NotifyChanged();

        await LoadSnapshotFromRestAsync(SelectedService, cancellationToken);

        IsLoading = false;
        NotifyChanged();
    }

    public async Task ResetCountersAsync(CancellationToken cancellationToken = default)
    {
        if (SelectedService is null)
            return;

        IsResetting = true;
        Error = null;
        NotifyChanged();

        try
        {
            await _apiClient.ResetCountersAsync(SelectedService, cancellationToken);
            await LoadSnapshotFromRestAsync(SelectedService, cancellationToken);
        }
        catch (Exception ex)
        {
            Error = $"Reset counters failed for {SelectedService.Name}: {ex.Message}";
        }
        finally
        {
            IsResetting = false;
            NotifyChanged();
        }
    }

    public async Task ResetTopicCountersAsync(string topic, CancellationToken cancellationToken = default)
    {
        if (SelectedService is null || string.IsNullOrWhiteSpace(topic))
            return;

        IsResetting = true;
        Error = null;
        NotifyChanged();

        try
        {
            await _apiClient.ResetTopicCountersAsync(SelectedService, topic, cancellationToken);
            await LoadSnapshotFromRestAsync(SelectedService, cancellationToken);
        }
        catch (Exception ex)
        {
            Error = $"Reset topic counters failed for {topic}: {ex.Message}";
        }
        finally
        {
            IsResetting = false;
            NotifyChanged();
        }
    }
    public async Task SetLastMessageCaptureAsync(bool enabled, CancellationToken cancellationToken = default)
    {
        if (SelectedService is null)
            return;

        IsUpdatingSettings = true;
        Error = null;
        NotifyChanged();

        try
        {
            PulsarMetricsSettings settings = await _apiClient.SetLastMessageCaptureAsync(SelectedService, enabled, cancellationToken);

            if (Snapshot is not null)
            {
                Snapshot.Settings = settings;
            }

            await LoadSnapshotFromRestAsync(SelectedService, cancellationToken);
        }
        catch (Exception ex)
        {
            Error = $"Updating last message capture failed for {SelectedService.Name}: {ex.Message}";
        }
        finally
        {
            IsUpdatingSettings = false;
            NotifyChanged();
        }
    }

    private async Task LoadSnapshotFromRestAsync(PulsarMetricsServiceOptions service, CancellationToken cancellationToken)
    {
        try
        {
            Snapshot = await _apiClient.GetSnapshotAsync(service, cancellationToken);
            Error = null;
        }
        catch (Exception ex)
        {
            Error = $"REST load failed for {service.Name}: {ex.Message}";
        }
    }

    private async Task ConnectHubAsync(PulsarMetricsServiceOptions service, CancellationToken cancellationToken)
    {
        try
        {
            PulsarMetricsDashboardSnapshot? hubSnapshot = await _signalRClient.ConnectAsync(service, cancellationToken);

            if (hubSnapshot is not null)
            {
                Snapshot = hubSnapshot;
                Error = null;
            }
        }
        catch (Exception ex)
        {
            Error = $"SignalR connection failed for {service.Name}: {ex.Message}";
        }
    }

    private void OnSnapshotReceived(PulsarMetricsDashboardSnapshot snapshot)
    {
        Snapshot = snapshot;
        Error = null;
        NotifyChanged();
    }

    private void OnSignalRErrorChanged(string? error)
    {
        Error = error;
        NotifyChanged();
    }

    private void NotifyChanged() => Changed?.Invoke();

    public async ValueTask DisposeAsync()
    {
        _signalRClient.SnapshotReceived -= OnSnapshotReceived;
        _signalRClient.ErrorChanged -= OnSignalRErrorChanged;
        _signalRClient.ConnectionChanged -= NotifyChanged;
        await _signalRClient.DisposeAsync();
    }
}


