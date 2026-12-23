using MQTTnet.Client;

namespace GHLearning.MqttSample;

public interface IMqttApplicationMessageReceivedHandler
{
    Task HandleMessageAsync(MqttApplicationMessageReceivedEventArgs arg);
}