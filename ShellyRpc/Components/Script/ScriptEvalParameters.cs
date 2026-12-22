using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

internal sealed class ScriptEvalParameters
{
	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonPropertyName("code")]
	public string Code { get; set; } = string.Empty;
}
