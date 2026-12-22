using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ws;

internal sealed class WsSetConfigParameters
{
	[JsonPropertyName("config")]
	public WsConfigUpdate Config { get; set; } = new WsConfigUpdate();
}
