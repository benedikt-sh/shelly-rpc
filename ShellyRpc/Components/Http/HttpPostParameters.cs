using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Http;

internal sealed class HttpPostParameters
{
	[JsonPropertyName("url")]
	public string Url { get; set; } = string.Empty;

	[JsonPropertyName("body")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Body { get; set; }

	[JsonPropertyName("body_b64")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public byte[]? BinaryBody { get; set; }

	[JsonPropertyName("content_type")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? ContentType { get; set; }

	[JsonPropertyName("timeout")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public int? Timeout { get; set; }

	[JsonPropertyName("ssl_ca")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? SslCa { get; set; }
}
