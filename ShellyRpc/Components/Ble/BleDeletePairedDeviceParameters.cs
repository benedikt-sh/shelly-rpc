using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

internal sealed class BleDeletePairedDeviceParameters
{
	[JsonPropertyName("addr")]
	public string Address { get; set; } = string.Empty;
}
