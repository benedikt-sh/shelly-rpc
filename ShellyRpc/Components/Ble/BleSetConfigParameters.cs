using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

internal sealed class BleSetConfigParameters
{
	[JsonPropertyName("config")]
	public BleConfigUpdate Config { get; set; } = new BleConfigUpdate();
}
