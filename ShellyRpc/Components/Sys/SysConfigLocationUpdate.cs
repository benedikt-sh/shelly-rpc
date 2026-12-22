using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Changes to the location of the device in the system configuration.
/// </summary>
public class SysConfigLocationUpdate
{
	/// <summary>
	///		Timezone, for example <c>Europe/Berlin</c>.
	/// </summary>
	[JsonPropertyName("tz")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Timezone { get; set; }

	/// <summary>
	///		Latitude in degrees.
	/// </summary>
	[JsonPropertyName("lat")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double?> Latitude { get; set; }

	/// <summary>
	///		Longitude in degrees.
	/// </summary>
	[JsonPropertyName("lon")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<double?> Longitude { get; set; }
}
