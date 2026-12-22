using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

/// <summary>
///		Configuration of the Bluetooth Low Energy component, as returned by BLE.GetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#configuration
/// </summary>
public class BleConfig
{
	/// <summary>
	///		Configuration of the RPC over Bluetooth.
	/// </summary>
	[JsonPropertyName("rpc")]
	public BleConfigRpc Rpc { get; set; } = new BleConfigRpc();

	/// <summary>
	///		<c>true</c> if a change of the configuration requires a restart, <c>false</c> otherwise. Not reported by
	///		every device.
	/// </summary>
	[JsonPropertyName("keep_running")]
	public bool? KeepRunning { get; set; }
}
