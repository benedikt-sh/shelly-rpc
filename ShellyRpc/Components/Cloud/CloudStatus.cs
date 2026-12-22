using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Cloud;

/// <summary>
///		Status of the connection to the Shelly cloud, as returned by Cloud.GetStatus.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Cloud#status
/// </summary>
public class CloudStatus
{
	/// <summary>
	///		<c>true</c> if the device is connected to the Shelly cloud, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("connected")]
	public bool Connected { get; set; }
}
