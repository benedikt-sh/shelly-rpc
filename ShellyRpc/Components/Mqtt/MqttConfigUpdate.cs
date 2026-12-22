using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Mqtt;

/// <summary>
///		Changes to the configuration of the MQTT connection, as taken by MQTT.SetConfig.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Mqtt#configuration
/// </summary>
public class MqttConfigUpdate
{
	/// <summary>
	///		<c>true</c> to enable the MQTT connection, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> Enabled { get; set; }

	/// <summary>
	///		Host of the MQTT server, optionally with a port.
	/// </summary>
	[JsonPropertyName("server")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Server { get; set; }

	/// <summary>
	///		Client id of the device, <c>null</c> uses the id of the device.
	/// </summary>
	[JsonPropertyName("client_id")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> ClientId { get; set; }

	/// <summary>
	///		Username for the MQTT server.
	/// </summary>
	[JsonPropertyName("user")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> User { get; set; }

	/// <summary>
	///		Password for the MQTT server. Has to be set together with <see cref="User"/>.
	/// </summary>
	[JsonPropertyName("pass")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> Password { get; set; }

	/// <summary>
	///		Encryption of the connection: <c>ca.pem</c> verifies the server with the built-in CA bundle,
	///		<c>user_ca.pem</c> with the CA uploaded by the user, <c>*</c> disables the validation, <c>null</c> uses a
	///		connection without TLS.
	/// </summary>
	[JsonPropertyName("ssl_ca")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> SslCa { get; set; }

	/// <summary>
	///		Prefix of the topics, up to 300 characters. <c>null</c> uses the id of the device.
	/// </summary>
	[JsonPropertyName("topic_prefix")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string?> TopicPrefix { get; set; }

	/// <summary>
	///		<c>true</c> to publish RPC notifications, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("rpc_ntf")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> RpcNotifications { get; set; }

	/// <summary>
	///		<c>true</c> to publish the complete status of a component when it changes, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("status_ntf")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> StatusNotifications { get; set; }

	/// <summary>
	///		<c>true</c> to use the client certificate, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("use_client_cert")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> UseClientCertificate { get; set; }

	/// <summary>
	///		<c>true</c> to enable RPC over MQTT, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable_rpc")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> RpcEnabled { get; set; }

	/// <summary>
	///		<c>true</c> to enable the MQTT control feature, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable_control")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<bool> ControlEnabled { get; set; }
}
