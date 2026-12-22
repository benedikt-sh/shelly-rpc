using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

/// <summary>
///		Scripts of the device, as returned by Script.List.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Script#scriptlist
/// </summary>
public class ScriptList
{
	/// <summary>
	///		Scripts of the device.
	/// </summary>
	[JsonPropertyName("scripts")]
	public ScriptInfo[] Scripts { get; set; } = [];
}
