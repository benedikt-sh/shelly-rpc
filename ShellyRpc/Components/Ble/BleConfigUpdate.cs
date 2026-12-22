using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

/// <summary>
///		Changes to the configuration of the Bluetooth Low Energy component, as taken by BLE.SetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#configuration
/// </summary>
public class BleConfigUpdate
{
	/// <summary>
	///		Changes to the configuration of the RPC over Bluetooth.
	/// </summary>
	[JsonPropertyName("rpc")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public BleConfigRpcUpdate? Rpc { get; set; }

	/// <summary>
	///		<c>true</c> to require a restart for changes of the configuration, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("keep_running")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> KeepRunning { get; set; }
}
