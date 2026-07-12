using Pulsar.Client.MetricsDashboard.Models;

namespace Pulsar.Client.MetricsDashboard.Services;

public sealed class PulsarMetricsApiClient
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PulsarMetricsApiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<PulsarMetricsDashboardSnapshot> GetSnapshotAsync(
        PulsarMetricsServiceOptions service,
        CancellationToken cancellationToken = default)
    {
        using HttpClient client = CreateClient(service);

        PulsarMetricsSummary? summary = await client.GetFromJsonAsync<PulsarMetricsSummary>(
            "api/pulsar-metrics/summary",
            cancellationToken);

        IReadOnlyCollection<TopicMetricsSnapshot>? topics = await client.GetFromJsonAsync<IReadOnlyCollection<TopicMetricsSnapshot>>(
            "api/pulsar-metrics/topics",
            cancellationToken);

        PulsarMetricsSettings? settings = await client.GetFromJsonAsync<PulsarMetricsSettings>(
            "api/pulsar-metrics/settings",
            cancellationToken);

        return new PulsarMetricsDashboardSnapshot
        {
            CreatedAt = DateTimeOffset.UtcNow,
            Settings = settings ?? new PulsarMetricsSettings(),
            Summary = summary ?? new PulsarMetricsSummary(),
            Topics = topics ?? Array.Empty<TopicMetricsSnapshot>()
        };
    }

    public async Task ResetCountersAsync(
        PulsarMetricsServiceOptions service,
        CancellationToken cancellationToken = default)
    {
        using HttpClient client = CreateClient(service);
        using HttpResponseMessage response = await client.PostAsync("api/pulsar-metrics/reset", null, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task ResetTopicCountersAsync(
        PulsarMetricsServiceOptions service,
        string topic,
        CancellationToken cancellationToken = default)
    {
        using HttpClient client = CreateClient(service);
        string escapedTopic = Uri.EscapeDataString(topic);
        using HttpResponseMessage response = await client.PostAsync($"api/pulsar-metrics/topic/reset?topic={escapedTopic}", null, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
    public async Task<PulsarMetricsSettings> SetLastMessageCaptureAsync(
        PulsarMetricsServiceOptions service,
        bool enabled,
        CancellationToken cancellationToken = default)
    {
        using HttpClient client = CreateClient(service);
        using HttpResponseMessage response = await client.PutAsJsonAsync(
            "api/pulsar-metrics/settings/last-message-capture",
            new PulsarMetricsSettings { CaptureLastMessage = enabled },
            cancellationToken);
        response.EnsureSuccessStatusCode();

        PulsarMetricsSettings? settings = await response.Content.ReadFromJsonAsync<PulsarMetricsSettings>(cancellationToken: cancellationToken);
        return settings ?? new PulsarMetricsSettings { CaptureLastMessage = enabled };
    }

    private HttpClient CreateClient(PulsarMetricsServiceOptions service)
    {
        HttpClient client = _httpClientFactory.CreateClient();
        client.BaseAddress = EnsureTrailingSlash(service.PulsarMetricsApi);
        return client;
    }

    private static Uri EnsureTrailingSlash(string url)
    {
        if (!url.EndsWith('/'))
            url += "/";

        return new Uri(url, UriKind.Absolute);
    }
}


