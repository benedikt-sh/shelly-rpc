using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

internal sealed class ScriptCreateParameters
{
	[JsonPropertyName("name")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Name { get; set; }
}
