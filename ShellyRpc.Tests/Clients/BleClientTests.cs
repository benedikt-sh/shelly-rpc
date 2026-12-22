using ShellyRpc.Components.Ble;

namespace ShellyRpc.Tests.Clients;

public class BleClientTests
{
	[Fact]
	public Task GetBleStatusAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Ble.GetBleStatusAsync(cancellationToken),
			"GET /rpc/BLE.GetStatus"
		);
	}

	[Fact]
	public Task GetBleConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Ble.GetBleConfigAsync(cancellationToken),
			"GET /rpc/BLE.GetConfig"
		);
	}

	[Fact]
	public Task SetBleConfigAsync_SendsOnlyFieldsThatAreSet()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Ble.SetBleConfigAsync(
					new BleConfigUpdate
					{
						Rpc = new BleConfigRpcUpdate
						{
							Enabled = true,
						},
					},
					cancellationToken
				),
			"POST /rpc/BLE.SetConfig",
			"""{"config":{"rpc":{"enable":true}}}"""
		);
	}

	[Fact]
	public Task ListCloudRelayDevicesAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Ble.ListCloudRelayDevicesAsync(cancellationToken),
			"GET /rpc/BLE.CloudRelay.List"
		);
	}

	[Fact]
	public Task ListCloudRelayInfosAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Ble.ListCloudRelayInfosAsync(10, cancellationToken),
			"GET /rpc/BLE.CloudRelay.ListInfos?offset=10"
		);
	}

	[Fact]
	public Task StartPairingAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Ble.StartPairingAsync(60, cancellationToken),
			"POST /rpc/BLE.StartPairing",
			"""{"timeout":60}"""
		);
	}

	[Fact]
	public Task StopPairingAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Ble.StopPairingAsync(cancellationToken),
			"POST /rpc/BLE.StopPairing",
			"""{}"""
		);
	}

	[Fact]
	public Task ListPairedDevicesAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Ble.ListPairedDevicesAsync(cancellationToken),
			"GET /rpc/BLE.ListPairedDevices"
		);
	}

	[Fact]
	public Task DeletePairedDeviceAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Ble.DeletePairedDeviceAsync("AA:BB:CC:DD:EE:FF", cancellationToken),
			"POST /rpc/BLE.DeletePairedDevice",
			"""{"addr":"AA:BB:CC:DD:EE:FF"}"""
		);
	}

	[Fact]
	public Task AdvertiseOnceAsync_OmitsScanResponse_WhenItIsNotSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Ble.AdvertiseOnceAsync("07095368656c6c79", cancellationToken: cancellationToken),
			"POST /rpc/BLE.AdvertiseOnce",
			"""{"adv_data":"07095368656c6c79"}"""
		);
	}

	[Fact]
	public Task AdvertiseOnceAsync_SendsScanResponse_WhenItIsSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Ble.AdvertiseOnceAsync("0709", "0a0b", cancellationToken),
			"POST /rpc/BLE.AdvertiseOnce",
			"""{"adv_data":"0709","scan_rsp":"0a0b"}"""
		);
	}

	[Fact]
	public Task SendBtHomeCommandAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Ble.SendBtHomeCommandAsync(3, "30313233343536373839414243444546", "05", cancellationToken),
			"POST /rpc/BLE.SendBTHomeCommand",
			"""{"opcode":3,"key":"30313233343536373839414243444546","args":"05"}"""
		);
	}
}
