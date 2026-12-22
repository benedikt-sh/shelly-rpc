using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

/// <summary>
///		Changes to the configuration of a script, as taken by Script.SetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#configuration
/// </summary>
public class ScriptConfigUpdate
{
	/// <summary>
	///		Name of the script.
	/// </summary>
	[JsonPropertyName("name")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string> Name { get; set; }

	/// <summary>
	///		<c>true</c> to start the script when the device boots, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }
}
