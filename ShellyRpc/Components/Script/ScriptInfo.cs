using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

/// <summary>
///		Script of the device.
/// </summary>
public class ScriptInfo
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

	/// <summary>
	///		<c>true</c> if the script is running, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("running")]
	public bool Running { get; set; }
}
