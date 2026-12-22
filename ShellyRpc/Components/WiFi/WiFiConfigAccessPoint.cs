using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Configuration of the access point of the device.
/// </summary>
public class WiFiConfigAccessPoint
{
	/// <summary>
	///		SSID of the access point.
	/// </summary>
	[JsonPropertyName("ssid")]
	public string? Ssid { get; set; }

	/// <summary>
	///		<c>true</c> if the access point is not protected by a password, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("is_open")]
	public bool IsOpen { get; set; }

	/// <summary>
	///		<c>true</c> if the access point is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }

	/// <summary>
	///		Configuration of the range extender. Only reported by devices with range extender functionality.
	/// </summary>
	[JsonPropertyName("range_extender")]
	public WiFiConfigRangeExtender? RangeExtender { get; set; }
}
