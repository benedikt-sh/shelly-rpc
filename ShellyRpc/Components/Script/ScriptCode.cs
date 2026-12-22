using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

/// <summary>
///		Chunk of the code of a script, as returned by Script.GetCode.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptgetcode
/// </summary>
public class ScriptCode
{
	/// <summary>
	///		Content of the chunk.
	/// </summary>
	[JsonPropertyName("data")]
	public string Data { get; set; } = string.Empty;

	/// <summary>
	///		Number of bytes remaining after the chunk.
	/// </summary>
	[JsonPropertyName("left")]
	public int Left { get; set; }
}
