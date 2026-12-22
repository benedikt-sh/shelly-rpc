using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Components of the device, as returned by Shelly.GetComponents.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellygetcomponents
/// </summary>
public class DeviceComponents
{
	/// <summary>
	///		Components of the device.
	/// </summary>
	[JsonPropertyName("components")]
	public DeviceComponent[] Components { get; set; } = [];

	/// <summary>
	///		Revision number of the configuration.
	/// </summary>
	[JsonPropertyName("cfg_rev")]
	public int ConfigRevision { get; set; }

	/// <summary>
	///		Index of the first component in the response.
	/// </summary>
	[JsonPropertyName("offset")]
	public int Offset { get; set; }

	/// <summary>
	///		Total number of components that match the filters.
	/// </summary>
	[JsonPropertyName("total")]
	public int Total { get; set; }
}
