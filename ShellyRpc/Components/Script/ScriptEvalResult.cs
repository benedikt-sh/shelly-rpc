using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

/// <summary>
///		Result of the evaluation of code, as returned by Script.Eval.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scripteval
/// </summary>
public class ScriptEvalResult
{
	/// <summary>
	///		Result of the code.
	/// </summary>
	[JsonPropertyName("result")]
	public string? Result { get; set; }
}
