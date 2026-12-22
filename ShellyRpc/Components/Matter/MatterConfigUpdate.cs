using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Matter;

/// <summary>
///		Changes to the configuration of the Matter component, as taken by Matter.SetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Matter#configuration
/// </summary>
public class MatterConfigUpdate
{
	/// <summary>
	///		<c>true</c> to enable Matter, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }
}
