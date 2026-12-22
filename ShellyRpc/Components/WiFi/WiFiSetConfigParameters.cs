using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

internal sealed class WiFiSetConfigParameters
{
	[JsonPropertyName("config")]
	public WiFiConfigUpdate Config { get; set; } = new WiFiConfigUpdate();
}
