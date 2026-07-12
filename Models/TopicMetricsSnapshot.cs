namespace Pulsar.Client.MetricsDashboard.Models;

public class TopicMetricsSnapshot
{
    public string Topic { get; set; } = string.Empty;
    public string? TopicMetricsCreationType { get; set; }
    public long ProducedCount { get; set; }
    public long ReceivedCount { get; set; }
    public long AckedCount { get; set; }
    public long FailedCount { get; set; }
    public long ReceivedBatchCount { get; set; }
    public long ReceivedBatchMessageCount { get; set; }
    public long AckedBatchCount { get; set; }
    public long FailedBatchCount { get; set; }
    public double AverageReceivedBatchSize { get; set; }
    public long InFlightCount { get; set; }
    public int LocalProducerCount { get; set; }
    public int LocalConsumerCount { get; set; }
    public IReadOnlyCollection<string> LocalProducerScopes { get; set; } = Array.Empty<string>();
    public IReadOnlyCollection<string> LocalConsumerHandlers { get; set; } = Array.Empty<string>();
    public string? TopicCreationStatus { get; set; }
    public DateTimeOffset? TopicCreationTime { get; set; }
    public string? LastProducedMessage { get; set; }
    public string? LastReceivedMessage { get; set; }
    public double CurrentProduceTps { get; set; }
    public double CurrentConsumeTps { get; set; }
    public double CurrentBatchTps { get; set; }
    public DateTimeOffset? LastProducedAt { get; set; }
    public DateTimeOffset? LastReceivedAt { get; set; }
    public DateTimeOffset? LastAckedAt { get; set; }
    public DateTimeOffset? LastFailedAt { get; set; }
    public DateTimeOffset? LastBatchReceivedAt { get; set; }
    public DateTimeOffset? LastBatchAckedAt { get; set; }
    public DateTimeOffset? LastBatchFailedAt { get; set; }
    public DateTimeOffset? LastActiveAt { get; set; }
}








