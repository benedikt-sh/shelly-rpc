using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

/// <summary>
///		Status of the Bluetooth Low Energy component, as returned by BLE.GetStatus.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#status
/// </summary>
public class BleStatus
{
	/// <summary>
	///		Bluetooth MAC address of the device, followed by its type: <c>,p</c> public, <c>,rs</c> random static,
	///		<c>,rn</c> random non-resolvable or <c>,rr</c> random resolvable. Available since firmware 2.0.0.
	/// </summary>
	[JsonPropertyName("addr")]
	public string? Address { get; set; }

	/// <summary>
	///		Current activities: <c>scanning</c>, <c>advertising</c> and <c>connected</c>. Only reported while Bluetooth
	///		is active. Available since firmware 2.0.0.
	/// </summary>
	[JsonPropertyName("flags")]
	public string[]? Flags { get; set; }

	/// <summary>
	///		State of the pairing mode. Only reported while it is active. Available since firmware 2.0.0.
	/// </summary>
	[JsonPropertyName("pairing")]
	public BlePairing? Pairing { get; set; }
}
