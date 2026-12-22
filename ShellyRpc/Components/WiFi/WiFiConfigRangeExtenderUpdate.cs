using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Changes to the configuration of the range extender of the device.
/// </summary>
public class WiFiConfigRangeExtenderUpdate
{
	/// <summary>
	///		<c>true</c> to enable the range extender, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }
}
