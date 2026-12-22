using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

/// <summary>
///		Configuration of a script, as returned by Script.GetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#configuration
/// </summary>
public class ScriptConfig
{
	/// <summary>
	///		Id of the script.
	/// </summary>
	[JsonPropertyName("id")]
	public int Id { get; set; }

	/// <summary>
	///		Name of the script.
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	/// <summary>
	///		<c>true</c> if the script is started when the device boots, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }
}
