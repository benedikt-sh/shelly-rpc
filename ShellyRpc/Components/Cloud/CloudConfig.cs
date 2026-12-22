using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Cloud;

/// <summary>
///		Configuration of the connection to the Shelly cloud, as returned by Cloud.GetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Cloud#configuration
/// </summary>
public class CloudConfig
{
	/// <summary>
	///		<c>true</c> if the connection to the cloud is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }

	/// <summary>
	///		Server the device connects to.
	/// </summary>
	[JsonPropertyName("server")]
	public string? Server { get; set; }
}
