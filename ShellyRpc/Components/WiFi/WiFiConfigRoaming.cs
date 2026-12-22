using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Configuration of the roaming between access points.
/// </summary>
public class WiFiConfigRoaming
{
	/// <summary>
	///		Signal strength in dBm below which the device looks for a better access point.
	/// </summary>
	[JsonPropertyName("rssi_thr")]
	public double RssiThreshold { get; set; }

	/// <summary>
	///		Seconds between scans for better access points, <c>0</c> disables the roaming.
	/// </summary>
	[JsonPropertyName("interval")]
	public int Interval { get; set; }
}
