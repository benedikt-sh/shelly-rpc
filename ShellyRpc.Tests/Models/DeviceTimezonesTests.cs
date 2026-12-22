using ShellyRpc.Components.Shelly;

namespace ShellyRpc.Tests.Models;

public class DeviceTimezonesTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		DeviceTimezones timezones = Fixture.Deserialize(
			Fixture.Documentation,
			"Shelly.ListTimezones",
			ShellyRpcJsonSerializerContext.Default.DeviceTimezones
		);

		Assert.Equal(6, timezones.Timezones.Length);
		Assert.Equal("Africa/Abidjan", timezones.Timezones[0]);
		Assert.Equal(0, timezones.Offset);
		Assert.Equal(597, timezones.Total);
	}
}
