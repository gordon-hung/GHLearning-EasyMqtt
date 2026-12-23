namespace GHLearning.MqttSample;

public interface IMqttMessage
{
    Task EnqueueAsync(string topic, string payload, CancellationToken cancellationToken = default);
}