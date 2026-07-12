namespace Pulsar.Client.MetricsDashboard.Models;

public class PulsarMetricsDashboardOptions
{
    public List<PulsarMetricsServiceOptions> Services { get; set; } = new();
}
