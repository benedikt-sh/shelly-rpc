using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Changes to the configuration of a network the device connects to.
/// </summary>
public class WiFiConfigStationUpdate
{
	/// <summary>
	///		SSID of the network.
	/// </summary>
	[JsonPropertyName("ssid")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Ssid { get; set; }

	/// <summary>
	///		Password of the network. Required if <see cref="Ssid"/> is set to a protected network.
	/// </summary>
	[JsonPropertyName("pass")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Password { get; set; }

	/// <summary>
	///		<c>true</c> to enable the network, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }

	/// <summary>
	///		Assignment of the IP address: <c>dhcp</c> or <c>static</c>.
	/// </summary>
	[JsonPropertyName("ipv4mode")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string> Ipv4Mode { get; set; }

	/// <summary>
	///		Static IP address of the device.
	/// </summary>
	[JsonPropertyName("ip")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Ip { get; set; }

	/// <summary>
	///		Netmask of the static IP address.
	/// </summary>
	[JsonPropertyName("netmask")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Netmask { get; set; }

	/// <summary>
	///		Gateway used with the static IP address.
	/// </summary>
	[JsonPropertyName("gw")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Gateway { get; set; }

	/// <summary>
	///		Nameserver used with the static IP address.
	/// </summary>
	[JsonPropertyName("nameserver")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Nameserver { get; set; }
}
