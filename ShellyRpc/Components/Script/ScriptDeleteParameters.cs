using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

internal sealed class ScriptDeleteParameters
{
	[JsonPropertyName("id")]
	public int Id { get; set; }
}
