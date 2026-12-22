using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ws;

/// <summary>
///		Configuration of the outbound websocket connection, as returned by Ws.GetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Ws#configuration
/// </summary>
public class WsConfig
{
	/// <summary>
	///		<c>true</c> if the outbound websocket connection is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }

	/// <summary>
	///		Url of the websocket server, <c>wss://</c> uses TLS. <c>null</c> if no server is set.
	/// </summary>
	[JsonPropertyName("server")]
	public string? Server { get; set; }

	/// <summary>
	///		Validation of the certificate of the server: <c>ca.pem</c> verifies the server with the built-in CA bundle,
	///		<c>user_ca.pem</c> with the CA uploaded by the user, <c>*</c> disables the validation.
	/// </summary>
	[JsonPropertyName("ssl_ca")]
	public string? SslCa { get; set; }
}
