using ShellyRpc.Components.Ble;

namespace ShellyRpc.Tests.Models;

public class BleStatusTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		BleStatus status = Fixture.Deserialize(
			Fixture.Documentation,
			"BLE.GetStatus",
			ShellyRpcJsonSerializerContext.Default.BleStatus
		);

		Assert.Equal("44:17:93:ce:3f:08,p", status.Address);
		Assert.NotNull(status.Flags);
		Assert.Equal(["scanning", "advertising"], status.Flags);
		Assert.Null(status.Pairing);
	}
}
