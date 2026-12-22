using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Changes to the configuration of the access point of the device.
/// </summary>
public class WiFiConfigAccessPointUpdate
{
	/// <summary>
	///		SSID of the access point, up to 29 characters. <c>null</c> resets it to the id of the device.
	/// </summary>
	[JsonPropertyName("ssid")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Ssid { get; set; }

	/// <summary>
	///		Password of the access point, <c>null</c> removes it. Cannot be removed since firmware 1.7.5.
	/// </summary>
	[JsonPropertyName("pass")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Password { get; set; }

	/// <summary>
	///		<c>true</c> if the access point is not protected by a password, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("is_open")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> IsOpen { get; set; }

	/// <summary>
	///		<c>true</c> to enable the access point, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }

	/// <summary>
	///		Changes to the configuration of the range extender.
	/// </summary>
	[JsonPropertyName("range_extender")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public WiFiConfigRangeExtenderUpdate? RangeExtender { get; set; }
}
