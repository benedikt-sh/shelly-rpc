using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Networks found by a scan, as returned by WiFi.Scan.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/WiFi#wifiscan
/// </summary>
public class WiFiScanResult
{
	/// <summary>
	///		Networks found by the scan.
	/// </summary>
	[JsonPropertyName("results")]
	public WiFiNetwork[] Results { get; set; } = [];
}
