using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

/// <summary>
///		Result of the upload of code, as returned by Script.PutCode.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptputcode
/// </summary>
public class ScriptPutCodeResult
{
	/// <summary>
	///		Total length of the code of the script in bytes.
	/// </summary>
	[JsonPropertyName("len")]
	public int Length { get; set; }
}
