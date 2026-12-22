using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Mqtt;

/// <summary>
///		Status of the MQTT connection, as returned by MQTT.GetStatus.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Mqtt#status
/// </summary>
public class MqttStatus
{
	/// <summary>
	///		<c>true</c> if the device is connected to the MQTT server, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("connected")]
	public bool Connected { get; set; }
}
