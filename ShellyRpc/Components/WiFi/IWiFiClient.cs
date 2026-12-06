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
}
