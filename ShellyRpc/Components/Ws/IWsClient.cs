namespace ShellyRpc.Components.Ws;

public interface IWsClient
{
	/// <summary>
	///		Implements the Ws.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Ws#wsgetstatus
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WsStatus"/> encoded websocket status.</returns>
	Task<WsStatus> GetWsStatusAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Ws.GetConfig API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Ws#wsgetconfig
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WsConfig"/> encoded websocket config.</returns>
	Task<WsConfig> GetWsConfigAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Ws.SetConfig API of the Shelly-RPC-API.
	///
	///		Fields that are not set keep their value.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Ws#wssetconfig
	/// </summary>
	/// <param name="config">The configuration fields to change.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SetConfigResult"/> encoded result of the configuration change.</returns>
	Task<SetConfigResult> SetWsConfigAsync(
		WsConfigUpdate config,
		CancellationToken cancellationToken = default
	);
}
