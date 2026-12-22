using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Detected location of the device, as returned by Shelly.DetectLocation.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellydetectlocation
/// </summary>
public class DeviceLocation
{
	/// <summary>
	///		Timezone of the location, <c>null</c> if it is not available.
	/// </summary>
	[JsonPropertyName("tz")]
	public string? Timezone { get; set; }

	/// <summary>
	///		Latitude of the location in degrees, <c>null</c> if it is not available.
	/// </summary>
	[JsonPropertyName("lat")]
	public double? Latitude { get; set; }

	/// <summary>
	///		Longitude of the location in degrees, <c>null</c> if it is not available.
	/// </summary>
	[JsonPropertyName("lon")]
	public double? Longitude { get; set; }
}
