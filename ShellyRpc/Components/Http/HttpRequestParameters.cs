using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Http;

internal sealed class HttpRequestParameters
{
	[JsonPropertyName("method")]
	public string Method { get; set; } = string.Empty;

	[JsonPropertyName("url")]
	public string Url { get; set; } = string.Empty;

	[JsonPropertyName("body")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Body { get; set; }

	[JsonPropertyName("body_b64")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public byte[]? BinaryBody { get; set; }

	[JsonPropertyName("headers")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public Dictionary<string, string>? Headers { get; set; }

	[JsonPropertyName("timeout")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public int? Timeout { get; set; }

	[JsonPropertyName("ssl_ca")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? SslCa { get; set; }
}
