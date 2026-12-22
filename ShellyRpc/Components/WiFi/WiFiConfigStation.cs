using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Configuration of a network the device connects to.
/// </summary>
public class WiFiConfigStation
{
	/// <summary>
	///		SSID of the network, <c>null</c> if no network is configured.
	/// </summary>
	[JsonPropertyName("ssid")]
	public string? Ssid { get; set; }

	/// <summary>
	///		<c>true</c> if the network is not protected by a password, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("is_open")]
	public bool IsOpen { get; set; }

	/// <summary>
	///		<c>true</c> if the network is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }

	/// <summary>
	///		Assignment of the IP address: <c>dhcp</c> or <c>static</c>.
	/// </summary>
	[JsonPropertyName("ipv4mode")]
	public string Ipv4Mode { get; set; } = string.Empty;

	/// <summary>
	///		Static IP address of the device.
	/// </summary>
	[JsonPropertyName("ip")]
	public string? Ip { get; set; }

	/// <summary>
	///		Netmask of the static IP address.
	/// </summary>
	[JsonPropertyName("netmask")]
	public string? Netmask { get; set; }

	/// <summary>
	///		Gateway used with the static IP address.
	/// </summary>
	[JsonPropertyName("gw")]
	public string? Gateway { get; set; }

	/// <summary>
	///		Nameserver used with the static IP address.
	/// </summary>
	[JsonPropertyName("nameserver")]
	public string? Nameserver { get; set; }
}
