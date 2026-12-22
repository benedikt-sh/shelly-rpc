using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

/// <summary>
///		Configuration of the RPC over Bluetooth.
/// </summary>
public class BleConfigRpc
{
	/// <summary>
	///		<c>true</c> if the RPC over Bluetooth is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }
}
