using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Configuration of the WiFi connection, as returned by WiFi.GetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/WiFi#configuration
/// </summary>
public class WiFiConfig
{
	/// <summary>
	///		Configuration of the access point of the device.
	/// </summary>
	[JsonPropertyName("ap")]
	public WiFiConfigAccessPoint AccessPoint { get; set; } = new WiFiConfigAccessPoint();

	/// <summary>
	///		Configuration of the network the device connects to.
	/// </summary>
	[JsonPropertyName("sta")]
	public WiFiConfigStation Station { get; set; } = new WiFiConfigStation();

	/// <summary>
	///		Configuration of the network the device connects to if <see cref="Station"/> is not available.
	/// </summary>
	[JsonPropertyName("sta1")]
	public WiFiConfigStation FallbackStation { get; set; } = new WiFiConfigStation();

	/// <summary>
	///		Configuration of the roaming between access points.
	/// </summary>
	[JsonPropertyName("roam")]
	public WiFiConfigRoaming Roaming { get; set; } = new WiFiConfigRoaming();
}
