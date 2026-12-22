using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Http;

/// <summary>
///		Response received by the device, as returned by HTTP.GET, HTTP.POST and HTTP.Request.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/HTTP#response
/// </summary>
public class HttpResult
{
	/// <summary>
	///		Status code of the response.
	/// </summary>
	[JsonPropertyName("code")]
	public int Code { get; set; }

	/// <summary>
	///		Status message of the response.
	/// </summary>
	[JsonPropertyName("message")]
	public string Message { get; set; } = string.Empty;

	/// <summary>
	///		Headers of the response.
	/// </summary>
	[JsonPropertyName("headers")]
	public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();

	/// <summary>
	///		Body of the response. Only reported for text and JSON.
	/// </summary>
	[JsonPropertyName("body")]
	public string? Body { get; set; }

	/// <summary>
	///		Body of the response, up to 16 KB. Only reported for binary data.
	/// </summary>
	[JsonPropertyName("body_b64")]
	public byte[]? BinaryBody { get; set; }
}
