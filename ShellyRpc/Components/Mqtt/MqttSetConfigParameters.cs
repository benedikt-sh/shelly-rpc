using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Mqtt;

internal sealed class MqttSetConfigParameters
{
	[JsonPropertyName("config")]
	public MqttConfigUpdate Config { get; set; } = new MqttConfigUpdate();
}
