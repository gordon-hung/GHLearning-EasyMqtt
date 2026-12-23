namespace GHLearning.MqttSample;

public interface IMqttTopicReceivedHandle
{
    Task ReceivedHandledAsync(IReadOnlyCollection<byte> bytes, CancellationToken cancellationToken = default);
}