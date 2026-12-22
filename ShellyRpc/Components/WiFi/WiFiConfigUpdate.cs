using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Changes to the configuration of the WiFi connection, as taken by WiFi.SetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/WiFi#configuration
/// </summary>
public class WiFiConfigUpdate
{
	/// <summary>
	///		Changes to the configuration of the access point of the device.
	/// </summary>
	[JsonPropertyName("ap")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public WiFiConfigAccessPointUpdate? AccessPoint { get; set; }

	/// <summary>
	///		Changes to the configuration of the network the device connects to.
	/// </summary>
	[JsonPropertyName("sta")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public WiFiConfigStationUpdate? Station { get; set; }

	/// <summary>
	///		Changes to the configuration of the network the device connects to if <see cref="Station"/> is not
	///		available.
	/// </summary>
	[JsonPropertyName("sta1")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public WiFiConfigStationUpdate? FallbackStation { get; set; }

	/// <summary>
	///		Changes to the configuration of the roaming between access points.
	/// </summary>
	[JsonPropertyName("roam")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public WiFiConfigRoamingUpdate? Roaming { get; set; }
}
