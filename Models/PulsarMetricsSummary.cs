namespace Pulsar.Client.MetricsDashboard.Models;

public class PulsarMetricsSummary
{
    public int ActiveTopics { get; set; }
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
    public double CurrentProduceTps { get; set; }
    public double CurrentConsumeTps { get; set; }
    public double CurrentBatchTps { get; set; }
    public DateTimeOffset? LastActiveAt { get; set; }
}




