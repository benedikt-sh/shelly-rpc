using ShellyRpc.Components.Shelly;

namespace ShellyRpc.Tests.Models;

public class DeviceFirmwareUpdatesTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		DeviceFirmwareUpdates updates = Fixture.Deserialize(
			Fixture.Documentation,
			"Shelly.CheckForUpdate",
			ShellyRpcJsonSerializerContext.Default.DeviceFirmwareUpdates
		);

		Assert.Equal("1.5.0", updates.Stable?.Version);
		Assert.Null(updates.Beta);

		DeviceAlternativeFirmware alternative = updates.Alternatives["Mini1G4ZB"];

		Assert.Equal("Shelly Mini 1 Gen4 Zigbee", alternative.Name);
		Assert.Equal("20241010-123456/1.5.0-gabcdef1", alternative.Stable?.BuildId);
		Assert.Null(alternative.Beta);
	}
}
