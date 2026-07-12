namespace Pulsar.Client.MetricsDashboard.Models;

public class PulsarMetricsDashboardSnapshot
{
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public PulsarMetricsSettings Settings { get; set; } = new();
    public PulsarMetricsSummary Summary { get; set; } = new();
    public IReadOnlyCollection<TopicMetricsSnapshot> Topics { get; set; } = Array.Empty<TopicMetricsSnapshot>();
}

