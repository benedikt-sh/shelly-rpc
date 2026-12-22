namespace ShellyRpc.Components.PlugsUi;

public interface IPlugsUiClient
{
	/// <summary>
	///		Implements the PLUGS_UI.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/Devices/Gen3/ShellyPlugSG3#plugs_uigetstatus
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="PlugsUiStatus"/> encoded PLUGS_UI status.</returns>
	Task<PlugsUiStatus> GetPlugsUiStatusAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the PLUGS_UI.GetConfig API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/Devices/Gen3/ShellyPlugSG3#plugs_uigetconfig
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="PlugsUiConfig"/> encoded PLUGS_UI config.</returns>
	Task<PlugsUiConfig> GetPlugsUiConfigAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the PLUGS_UI.SetConfig API of the Shelly-RPC-API.
	///
	///		Fields that are not set keep their value.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/Devices/Gen3/ShellyPlugSG3#plugs_uisetconfig
	/// </summary>
	/// <param name="config">The configuration fields to change.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SetConfigResult"/> encoded result of the configuration change.</returns>
	Task<SetConfigResult> SetPlugsUiConfigAsync(
		PlugsUiConfigUpdate config,
		CancellationToken cancellationToken = default
	);
}
