namespace ShellyRpc.Components.WiFi;

public interface IWiFiClient
{
	/// <summary>
	///		Implements the WiFi.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/WiFi#wifigetstatus
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WiFiStatus"/> encoded WiFi status.</returns>
	Task<WiFiStatus> GetWiFiStatusAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the WiFi.GetConfig API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/WiFi#wifigetconfig
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WiFiConfig"/> encoded WiFi config.</returns>
	Task<WiFiConfig> GetWiFiConfigAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the WiFi.SetConfig API of the Shelly-RPC-API.
	///
	///		Fields that are not set keep their value. The device reconnects about a second after a change of the
	///		network.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/WiFi#wifisetconfig
	/// </summary>
	/// <param name="config">The configuration fields to change.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SetConfigResult"/> encoded result of the configuration change.</returns>
	Task<SetConfigResult> SetWiFiConfigAsync(
		WiFiConfigUpdate config,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the WiFi.Scan API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/WiFi#wifiscan
	/// </summary>
	/// <param name="requestTimeout">The timeout of this request. Defaults to <see cref="ShellyDeviceConfiguration.RequestTimeout"/>, which can be too short for this method.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WiFiScanResult"/> encoded networks found by the scan.</returns>
	Task<WiFiScanResult> ScanAsync(
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the WiFi.ListAPClients API of the Shelly-RPC-API.
	///
	///		Only available if the access point and the range extender are enabled.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/WiFi#wifilistapclients
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WiFiAccessPointClients"/> encoded connected clients.</returns>
	Task<WiFiAccessPointClients> ListAccessPointClientsAsync(CancellationToken cancellationToken = default);
}
