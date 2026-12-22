using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

/// <summary>
///		Result of the creation of a script, as returned by Script.Create.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptcreate
/// </summary>
public class ScriptCreateResult
{
	/// <summary>
	///		Id of the created script.
	/// </summary>
	[JsonPropertyName("id")]
	public int Id { get; set; }
}
