using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Mqtt;

/// <summary>
///		Configuration of the MQTT connection, as returned by MQTT.GetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Mqtt#configuration
/// </summary>
public class MqttConfig
{
	/// <summary>
	///		<c>true</c> if the MQTT connection is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }

	/// <summary>
	///		Host of the MQTT server, optionally with a port.
	/// </summary>
	[JsonPropertyName("server")]
	public string? Server { get; set; }

	/// <summary>
	///		Client id of the device, <c>null</c> if the id of the device is used.
	/// </summary>
	[JsonPropertyName("client_id")]
	public string? ClientId { get; set; }

	/// <summary>
	///		Username for the MQTT server.
	/// </summary>
	[JsonPropertyName("user")]
	public string? User { get; set; }

	/// <summary>
	///		Encryption of the connection: <c>ca.pem</c> verifies the server with the built-in CA bundle,
	///		<c>user_ca.pem</c> with the CA uploaded by the user, <c>*</c> disables the validation, <c>null</c> uses a
	///		connection without TLS.
	/// </summary>
	[JsonPropertyName("ssl_ca")]
	public string? SslCa { get; set; }

	/// <summary>
	///		Prefix of the topics, <c>null</c> if the id of the device is used.
	/// </summary>
	[JsonPropertyName("topic_prefix")]
	public string? TopicPrefix { get; set; }

	/// <summary>
	///		<c>true</c> if RPC notifications are published, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("rpc_ntf")]
	public bool RpcNotifications { get; set; }

	/// <summary>
	///		<c>true</c> if the complete status of a component is published when it changes, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("status_ntf")]
	public bool StatusNotifications { get; set; }

	/// <summary>
	///		<c>true</c> if the client certificate is used, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("use_client_cert")]
	public bool UseClientCertificate { get; set; }

	/// <summary>
	///		<c>true</c> if RPC over MQTT is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable_rpc")]
	public bool RpcEnabled { get; set; }

	/// <summary>
	///		<c>true</c> if the MQTT control feature is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable_control")]
	public bool ControlEnabled { get; set; }
}
