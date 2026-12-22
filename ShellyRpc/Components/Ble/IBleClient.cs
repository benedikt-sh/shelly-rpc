namespace ShellyRpc.Components.Ble;

public interface IBleClient
{
	/// <summary>
	///		Implements the BLE.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blegetstatus
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="BleStatus"/> encoded Bluetooth Low Energy status.</returns>
	Task<BleStatus> GetBleStatusAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the BLE.GetConfig API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blegetconfig
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="BleConfig"/> encoded Bluetooth Low Energy config.</returns>
	Task<BleConfig> GetBleConfigAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the BLE.SetConfig API of the Shelly-RPC-API.
	///
	///		Fields that are not set keep their value.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blesetconfig
	/// </summary>
	/// <param name="config">The configuration fields to change.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="SetConfigResult"/> encoded result of the configuration change.</returns>
	Task<SetConfigResult> SetBleConfigAsync(
		BleConfigUpdate config,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the BLE.CloudRelay.List API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blecloudrelaylist
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="BleCloudRelayList"/> encoded devices managed by the cloud.</returns>
	Task<BleCloudRelayList> ListCloudRelayDevicesAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the BLE.CloudRelay.ListInfos API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blecloudrelaylistinfos
	/// </summary>
	/// <param name="offset">The index of the first device to return.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="BleCloudRelayInfos"/> encoded data received from the devices.</returns>
	Task<BleCloudRelayInfos> ListCloudRelayInfosAsync(
		int offset = 0,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the BLE.StartPairing API of the Shelly-RPC-API.
	///
	///		Available since firmware 2.0.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blestartpairing
	/// </summary>
	/// <param name="duration">The duration of the pairing mode in seconds.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="BleStartPairingResult"/> encoded result of the start.</returns>
	Task<BleStartPairingResult> StartPairingAsync(
		int duration = 180,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the BLE.StopPairing API of the Shelly-RPC-API.
	///
	///		Available since firmware 2.0.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blestoppairing
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task StopPairingAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the BLE.ListPairedDevices API of the Shelly-RPC-API.
	///
	///		Available since firmware 2.0.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blelistpaireddevices
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="BlePairedDevice"/> encoded paired devices.</returns>
	Task<BlePairedDevice[]> ListPairedDevicesAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the BLE.DeletePairedDevice API of the Shelly-RPC-API.
	///
	///		Available since firmware 2.0.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#bledeletepaireddevice
	/// </summary>
	/// <param name="address">The MAC address of the paired device.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task DeletePairedDeviceAsync(
		string address,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the BLE.AdvertiseOnce API of the Shelly-RPC-API.
	///
	///		Sends the advertisement for about three seconds and replaces an active one. Available since firmware 2.0.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#bleadvertiseonce
	/// </summary>
	/// <param name="advertisementData">The hex encoded advertisement data without the Flags entry, up to 28 bytes.</param>
	/// <param name="scanResponse">The hex encoded scan response, up to 31 bytes. Optional</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task AdvertiseOnceAsync(
		string advertisementData,
		string? scanResponse = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the BLE.SendBTHomeCommand API of the Shelly-RPC-API.
	///
	///		Sends the encrypted command to a group of BTHome devices. Available since firmware 2.2.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blesendbthomecommand
	/// </summary>
	/// <param name="opcode">The command: <c>0</c> off, <c>1</c> on, <c>2</c> toggle, <c>3</c> step up or <c>4</c> step down.</param>
	/// <param name="key">The hex encoded AES-128 key configured on the receiving devices.</param>
	/// <param name="arguments">The hex encoded arguments of the command, up to 2 bytes. Optional</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task SendBtHomeCommandAsync(
		int opcode,
		string key,
		string? arguments = null,
		CancellationToken cancellationToken = default
	);
}
