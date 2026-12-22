using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

internal sealed class ShellySetAuthParameters
{
	[JsonPropertyName("user")]
	public string User { get; set; } = string.Empty;

	[JsonPropertyName("realm")]
	public string Realm { get; set; } = string.Empty;

	[JsonPropertyName("ha1")]
	public string? Ha1 { get; set; }
}
