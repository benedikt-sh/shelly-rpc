using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Script;

internal sealed class ScriptStopParameters
{
	[JsonPropertyName("id")]
	public int Id { get; set; }
}
