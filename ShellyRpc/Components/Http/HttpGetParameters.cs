using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Http;

internal sealed class HttpGetParameters
{
	[JsonPropertyName("url")]
	public string Url { get; set; } = string.Empty;

	[JsonPropertyName("timeout")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public int? Timeout { get; set; }

	[JsonPropertyName("ssl_ca")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? SslCa { get; set; }
}
