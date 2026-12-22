using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Clients connected to the access point of the device, as returned by WiFi.ListAPClients.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/WiFi#wifilistapclients
/// </summary>
public class WiFiAccessPointClients
{
	/// <summary>
	///		Unix timestamp (UTC) of the request, <c>null</c> if the time is not synced.
	/// </summary>
	[JsonPropertyName("ts")]
	public long? Timestamp { get; set; }

	/// <summary>
	///		Clients connected to the access point.
	/// </summary>
	[JsonPropertyName("ap_clients")]
	public WiFiAccessPointClient[] Clients { get; set; } = [];
}
