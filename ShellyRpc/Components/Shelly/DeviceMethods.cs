using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		RPC methods of the device, as returned by Shelly.ListMethods.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellylistmethods
/// </summary>
public class DeviceMethods
{
	/// <summary>
	///		Names of the methods the client is allowed to call.
	/// </summary>
	[JsonPropertyName("methods")]
	public string[] Methods { get; set; } = [];
}
