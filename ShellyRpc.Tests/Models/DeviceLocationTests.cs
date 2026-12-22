using ShellyRpc.Components.Shelly;

namespace ShellyRpc.Tests.Models;

public class DeviceLocationTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		DeviceLocation location = Fixture.Deserialize(
			Fixture.Documentation,
			"Shelly.DetectLocation",
			ShellyRpcJsonSerializerContext.Default.DeviceLocation
		);

		Assert.Equal("Europe/Sofia", location.Timezone);
		Assert.Equal(42.67236, location.Latitude);
		Assert.Equal(23.38738, location.Longitude);
	}
}
