using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

internal sealed class ScriptStartParameters
{
	[JsonPropertyName("id")]
	public int Id { get; set; }
}
