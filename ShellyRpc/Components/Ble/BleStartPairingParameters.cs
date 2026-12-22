using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

internal sealed class BleStartPairingParameters
{
	[JsonPropertyName("timeout")]
	public int Duration { get; set; }
}
