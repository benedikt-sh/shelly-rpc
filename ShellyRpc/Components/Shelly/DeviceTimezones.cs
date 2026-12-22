using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Timezones supported by the device, as returned by Shelly.ListTimezones.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellylisttimezones
/// </summary>
public class DeviceTimezones
{
	/// <summary>
	///		Names of the timezones, for example <c>Europe/Berlin</c>.
	/// </summary>
	[JsonPropertyName("timezones")]
	public string[] Timezones { get; set; } = [];

	/// <summary>
	///		Index of the first timezone in the response.
	/// </summary>
	[JsonPropertyName("offset")]
	public int Offset { get; set; }

	/// <summary>
	///		Total number of timezones.
	/// </summary>
	[JsonPropertyName("total")]
	public int Total { get; set; }
}
