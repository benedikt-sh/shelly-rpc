using ShellyRpc.Components.PlugsUi;

namespace ShellyRpc.Tests.Clients;

public class PlugsUiClientTests
{
	[Fact]
	public Task GetPlugsUiStatusAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.PlugsUi.GetPlugsUiStatusAsync(cancellationToken),
			"GET /rpc/PLUGS_UI.GetStatus"
		);
	}

	[Fact]
	public Task GetPlugsUiConfigAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.PlugsUi.GetPlugsUiConfigAsync(cancellationToken),
			"GET /rpc/PLUGS_UI.GetConfig"
		);
	}

	[Fact]
	public Task SetPlugsUiConfigAsync_SendsOnlyFieldsThatAreSet()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.PlugsUi.SetPlugsUiConfigAsync(
					new PlugsUiConfigUpdate
					{
						Leds = new PlugsUiConfigLedsUpdate
						{
							Mode = "switch",
							Colors = new PlugsUiConfigColorsUpdate
							{
								Switch0 = new PlugsUiConfigSwitchColorsUpdate
								{
									On = new PlugsUiConfigColorUpdate
									{
										Rgb = new double[] { 0, 100, 0 },
									},
								},
							},
						},
						Controls = new PlugsUiConfigControlsUpdate
						{
							Switch0 = new PlugsUiConfigSwitchControlUpdate
							{
								InputMode = "detached",
							},
						},
					},
					cancellationToken
				),
			"POST /rpc/PLUGS_UI.SetConfig",
			"""{"config":{"leds":{"mode":"switch","colors":{"switch:0":{"on":{"rgb":[0,100,0]}}}},"controls":{"switch:0":{"in_mode":"detached"}}}}"""
		);
	}
}
