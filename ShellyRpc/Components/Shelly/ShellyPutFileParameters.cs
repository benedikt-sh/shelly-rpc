using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

internal sealed class ShellyPutFileParameters
{
	[JsonPropertyName("data")]
	public string? Data { get; set; }

	[JsonPropertyName("append")]
	public bool Append { get; set; }
}
