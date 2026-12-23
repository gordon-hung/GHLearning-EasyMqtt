# ghlearning-mqtt-sample

**English** | [繁體中文](README.zh-TW.md)

An **MQTT** publish/subscribe sample built on [MQTTnet](https://github.com/dotnet/MQTTnet) (managed client). A small reusable library wraps the client, a **Sensor** Web API publishes temperature and humidity readings, and a **CollectorCenter** subscribes and processes them. Both apps export OpenTelemetry traces and metrics.

## Projects

| Project | Role |
|---|---|
| `GHLearning.MqttSample` | Library: `IMqttClient`, `AddEasyMqttClient(...)`, topic **enqueue filters** for publishing and topic **received filters/handlers** for subscribing, plus a tracing message handler. |
| `GHLearning.MqttSample.Sensor` | Publisher Web API. `POST /api/Temperature` publishes to `home/temperature/data`; `POST /api/Humidity` publishes to `home/humidity/data`. |
| `GHLearning.MqttSample.CollectorCenter` | Subscriber. `TemperatureReceivedHandle` and `HumidityReceivedHandle` process the received messages. |

```
Sensor  --publish-->  MQTT broker (localhost:1883)  --subscribe-->  CollectorCenter
         home/temperature/data
         home/humidity/data
```

## Tech stack

- .NET 11 / ASP.NET Core
- MQTTnet (`MQTTnet.Extensions.ManagedClient`), Scrutor
- OpenTelemetry (OTLP, Prometheus), Swagger UI / ReDoc / Scalar

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and an MQTT broker on `localhost:1883`, for example Eclipse Mosquitto:

```bash
docker run -d --name mosquitto -p 1883:1883 eclipse-mosquitto
# or use the mosquitto service from ghlearning-easydocker
```

Run both apps in separate terminals and post readings to the Sensor API:

```bash
dotnet build
dotnet run --project src/GHLearning.MqttSample.CollectorCenter
dotnet run --project src/GHLearning.MqttSample.Sensor
```

The OTLP endpoint is configured with `OtelExporterOtlpEndpoint` in `appsettings.json`.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
