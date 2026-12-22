using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Configuration of the range extender of the device.
/// </summary>
public class WiFiConfigRangeExtender
{
	/// <summary>
	///		<c>true</c> if the range extender is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }
}
