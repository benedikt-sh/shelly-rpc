using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Location of the device in the system configuration.
/// </summary>
public class SysConfigLocation
{
	/// <summary>
	///		Timezone, <c>null</c> if unavailable.
	/// </summary>
	[JsonPropertyName("tz")]
	public string? Timezone { get; set; }

	/// <summary>
	///		Latitude in degrees, <c>null</c> if unavailable.
	/// </summary>
	[JsonPropertyName("lat")]
	public double? Latitude { get; set; }

	/// <summary>
	///		Longitude in degrees, <c>null</c> if unavailable.
	/// </summary>
	[JsonPropertyName("lon")]
	public double? Longitude { get; set; }
}
