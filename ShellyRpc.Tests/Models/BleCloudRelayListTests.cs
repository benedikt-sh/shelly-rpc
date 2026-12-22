using ShellyRpc.Components.Ble;

namespace ShellyRpc.Tests.Models;

public class BleCloudRelayListTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		BleCloudRelayList list = Fixture.Deserialize(
			Fixture.Documentation,
			"BLE.CloudRelay.List",
			ShellyRpcJsonSerializerContext.Default.BleCloudRelayList
		);

		Assert.Equal(8, list.Revision);
		Assert.Equal(["5c:c7:c1:f0:db:60"], list.Addresses);
	}
}
