using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

/// <summary>
///		Changes to the configuration of the RPC over Bluetooth.
/// </summary>
public class BleConfigRpcUpdate
{
	/// <summary>
	///		<c>true</c> to enable the RPC over Bluetooth, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }
}
