using ShellyRpc.Components.Ble;

namespace ShellyRpc.Tests.Models;

public class BleConfigTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		BleConfig config = Fixture.Deserialize(
			Fixture.Documentation,
			"BLE.GetConfig",
			ShellyRpcJsonSerializerContext.Default.BleConfig
		);

		Assert.True(config.Rpc.Enabled);
		Assert.Null(config.KeepRunning);
	}
}
