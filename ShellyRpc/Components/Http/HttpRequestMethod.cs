using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Http;

/// <summary>
///		Method of a request sent by the device, as accepted by HTTP.Request.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/HTTP#httprequest
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<HttpRequestMethod>))]
public enum HttpRequestMethod
{
	[JsonStringEnumMemberName("GET")]
	Get,

	[JsonStringEnumMemberName("POST")]
	Post,

	[JsonStringEnumMemberName("PUT")]
	Put,

	[JsonStringEnumMemberName("HEAD")]
	Head,

	[JsonStringEnumMemberName("DELETE")]
	Delete,
}
