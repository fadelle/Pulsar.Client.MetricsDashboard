namespace Pulsar.Client.MetricsDashboard.Models;

public class PulsarMetricsServiceOptions
{
    public string Name { get; set; } = string.Empty;
    public string PulsarMetricsApi { get; set; } = string.Empty;
    public string SignalRHub { get; set; } = string.Empty;
}
