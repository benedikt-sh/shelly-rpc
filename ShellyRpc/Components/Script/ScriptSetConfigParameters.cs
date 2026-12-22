using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

internal sealed class ScriptSetConfigParameters
{
	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonPropertyName("config")]
	public ScriptConfigUpdate Config { get; set; } = new ScriptConfigUpdate();
}
