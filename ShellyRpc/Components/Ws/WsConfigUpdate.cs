using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ws;

/// <summary>
///		Changes to the configuration of the outbound websocket connection, as taken by Ws.SetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Ws#configuration
/// </summary>
public class WsConfigUpdate
{
	/// <summary>
	///		<c>true</c> to enable the outbound websocket connection, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }

	/// <summary>
	///		Url of the websocket server, <c>wss://</c> uses TLS.
	/// </summary>
	[JsonPropertyName("server")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Server { get; set; }

	/// <summary>
	///		Validation of the certificate of the server: <c>ca.pem</c> verifies the server with the built-in CA bundle,
	///		<c>user_ca.pem</c> with the CA uploaded by the user, <c>*</c> disables the validation.
	/// </summary>
	[JsonPropertyName("ssl_ca")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> SslCa { get; set; }
}
