using ShellyRpc.Components.Shelly;

namespace ShellyRpc.Tests.Models;

public class DeviceComponentsTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		DeviceComponents components = Fixture.Deserialize(
			Fixture.Documentation,
			"Shelly.GetComponents",
			ShellyRpcJsonSerializerContext.Default.DeviceComponents
		);

		Assert.Equal(3, components.Components.Length);
		Assert.Equal(10, components.ConfigRevision);
		Assert.Equal(0, components.Offset);
		Assert.Equal(3, components.Total);

		DeviceComponent component = components.Components[2];

		Assert.Equal("boolean:201", component.Key);
		Assert.Equal("Has Power", component.Config?.GetProperty("name").GetString());
		Assert.Equal("service:0", component.Attributes?.GetProperty("owner").GetString());
		Assert.Null(component.Status);
	}
}
