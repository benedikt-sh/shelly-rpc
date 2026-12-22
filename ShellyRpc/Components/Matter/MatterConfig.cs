using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Matter;

/// <summary>
///		Configuration of the Matter component, as returned by Matter.GetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Matter#configuration
/// </summary>
public class MatterConfig
{
	/// <summary>
	///		<c>true</c> if Matter is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }
}
