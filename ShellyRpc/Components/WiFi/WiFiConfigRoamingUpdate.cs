using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Changes to the configuration of the roaming between access points.
/// </summary>
public class WiFiConfigRoamingUpdate
{
	/// <summary>
	///		Signal strength in dBm below which the device looks for a better access point.
	/// </summary>
	[JsonPropertyName("rssi_thr")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double> RssiThreshold { get; set; }

	/// <summary>
	///		Seconds between scans for better access points, <c>0</c> disables the roaming.
	/// </summary>
	[JsonPropertyName("interval")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<int> Interval { get; set; }
}
