using System.Text.Json;

namespace ShellyRpc.Components.Ble;

internal sealed class BleClient(RpcHttpClient httpClient)
	: IBleClient
{
	private const string GetBleStatusRoute = "/rpc/BLE.GetStatus";

	private const string GetBleConfigRoute = "/rpc/BLE.GetConfig";

	private const string SetBleConfigRoute = "/rpc/BLE.SetConfig";

	private const string ListCloudRelayDevicesRoute = "/rpc/BLE.CloudRelay.List";

	private const string ListCloudRelayInfosRoute = "/rpc/BLE.CloudRelay.ListInfos?offset={0}";

	private const string StartPairingRoute = "/rpc/BLE.StartPairing";

	private const string StopPairingRoute = "/rpc/BLE.StopPairing";

	private const string ListPairedDevicesRoute = "/rpc/BLE.ListPairedDevices";

	private const string DeletePairedDeviceRoute = "/rpc/BLE.DeletePairedDevice";

	private const string AdvertiseOnceRoute = "/rpc/BLE.AdvertiseOnce";

	private const string SendBtHomeCommandRoute = "/rpc/BLE.SendBTHomeCommand";

	/// <inheritdoc />
	public async Task<BleStatus> GetBleStatusAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetBleStatusRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.BleStatus
			)
			?? throw new DeserializationException(GetBleStatusRoute);
	}

	/// <inheritdoc />
	public async Task<BleConfig> GetBleConfigAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				GetBleConfigRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.BleConfig
			)
			?? throw new DeserializationException(GetBleConfigRoute);
	}

	/// <inheritdoc />
	public async Task<SetConfigResult> SetBleConfigAsync(
		BleConfigUpdate config,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SetBleConfigRoute,
				new BleSetConfigParameters
				{
					Config = config,
				},
				ShellyRpcJsonSerializerContext.Default.BleSetConfigParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.SetConfigResult
			)
			?? throw new DeserializationException(SetBleConfigRoute);
	}

	/// <inheritdoc />
	public async Task<BleCloudRelayList> ListCloudRelayDevicesAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListCloudRelayDevicesRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.BleCloudRelayList
			)
			?? throw new DeserializationException(ListCloudRelayDevicesRoute);
	}

	/// <inheritdoc />
	public async Task<BleCloudRelayInfos> ListCloudRelayInfosAsync(
		int offset = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListCloudRelayInfosRoute.Replace(
					"{0}",
					offset.ToString()
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.BleCloudRelayInfos
			)
			?? throw new DeserializationException(ListCloudRelayInfosRoute);
	}

	/// <inheritdoc />
	public async Task<BleStartPairingResult> StartPairingAsync(
		int duration = 180,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				StartPairingRoute,
				new BleStartPairingParameters
				{
					Duration = duration,
				},
				ShellyRpcJsonSerializerContext.Default.BleStartPairingParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.BleStartPairingResult
			)
			?? throw new DeserializationException(StartPairingRoute);
	}

	/// <inheritdoc />
	public async Task StopPairingAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				StopPairingRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task<BlePairedDevice[]> ListPairedDevicesAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListPairedDevicesRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.BlePairedDeviceArray
			)
			?? throw new DeserializationException(ListPairedDevicesRoute);
	}

	/// <inheritdoc />
	public async Task DeletePairedDeviceAsync(
		string address,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				DeletePairedDeviceRoute,
				new BleDeletePairedDeviceParameters
				{
					Address = address,
				},
				ShellyRpcJsonSerializerContext.Default.BleDeletePairedDeviceParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task AdvertiseOnceAsync(
		string advertisementData,
		string? scanResponse = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				AdvertiseOnceRoute,
				new BleAdvertiseOnceParameters
				{
					AdvertisementData = advertisementData,
					ScanResponse      = scanResponse,
				},
				ShellyRpcJsonSerializerContext.Default.BleAdvertiseOnceParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}

	/// <inheritdoc />
	public async Task SendBtHomeCommandAsync(
		int opcode,
		string key,
		string? arguments = null,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				SendBtHomeCommandRoute,
				new BleSendBtHomeCommandParameters
				{
					Opcode    = opcode,
					Key       = key,
					Arguments = arguments,
				},
				ShellyRpcJsonSerializerContext.Default.BleSendBtHomeCommandParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();
	}
}
