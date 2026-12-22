using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

/// <summary>
///		Result of the start of the pairing mode, as returned by BLE.StartPairing.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blestartpairing
/// </summary>
public class BleStartPairingResult
{
	/// <summary>
	///		Duration of the pairing mode in seconds.
	/// </summary>
	[JsonPropertyName("timeout")]
	public int Duration { get; set; }
}
