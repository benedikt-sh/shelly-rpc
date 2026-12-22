using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Cloud;

/// <summary>
///		Changes to the configuration of the connection to the Shelly cloud, as taken by Cloud.SetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Cloud#configuration
/// </summary>
public class CloudConfigUpdate
{
	/// <summary>
	///		<c>true</c> to enable the connection to the cloud, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }

	/// <summary>
	///		Server the device connects to.
	/// </summary>
	[JsonPropertyName("server")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Server { get; set; }
}
