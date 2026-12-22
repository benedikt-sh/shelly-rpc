using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Client connected to the access point of the device.
/// </summary>
public class WiFiAccessPointClient
{
	/// <summary>
	///		MAC address of the client.
	/// </summary>
	[JsonPropertyName("mac")]
	public string Mac { get; set; } = string.Empty;

	/// <summary>
	///		IP address of the client.
	/// </summary>
	[JsonPropertyName("ip")]
	public string Ip { get; set; } = string.Empty;

	/// <summary>
	///		<c>true</c> if the IP address is static, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("ip_static")]
	public bool IsIpStatic { get; set; }

	/// <summary>
	///		Port of the device that is mapped to port 80 of the client, <c>0</c> if there is none.
	/// </summary>
	[JsonPropertyName("mport")]
	public int MappedPort { get; set; }

	/// <summary>
	///		Unix timestamp (UTC) of the connection of the client.
	/// </summary>
	[JsonPropertyName("since")]
	public long ConnectedSince { get; set; }
}
