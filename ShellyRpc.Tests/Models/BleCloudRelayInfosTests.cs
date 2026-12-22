using ShellyRpc.Components.Ble;

namespace ShellyRpc.Tests.Models;

public class BleCloudRelayInfosTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		BleCloudRelayInfos infos = Fixture.Deserialize(
			Fixture.Documentation,
			"BLE.CloudRelay.ListInfos",
			ShellyRpcJsonSerializerContext.Default.BleCloudRelayInfos
		);

		Assert.Equal(1732804839, infos.Timestamp);
		Assert.Equal(1, infos.Count);
		Assert.Equal(1, infos.Total);

		BleCloudRelayInfo info = Assert.Single(infos.Devices)["5c:c7:c1:f0:db:60"];

		Assert.Null(info.Name);
		Assert.Equal("RAAVAWQ6AQ==", info.ServiceData["fcd2"]);
		Assert.Empty(info.ManufacturerData);
		Assert.Equal(1732804835, info.LastSeen);
	}
}
