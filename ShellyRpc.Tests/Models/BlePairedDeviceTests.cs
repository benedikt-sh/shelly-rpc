using ShellyRpc.Components.Ble;

namespace ShellyRpc.Tests.Models;

public class BlePairedDeviceTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		BlePairedDevice[] devices = Fixture.Deserialize(
			Fixture.Documentation,
			"BLE.ListPairedDevices",
			ShellyRpcJsonSerializerContext.Default.BlePairedDeviceArray
		);

		BlePairedDevice device = Assert.Single(devices);

		Assert.Equal("AA:BB:CC:DD:EE:FF", device.Address);
		Assert.Equal(1729259400, device.CreatedAt);
		Assert.Equal(1729259500, device.LastAccessedAt);
	}
}
