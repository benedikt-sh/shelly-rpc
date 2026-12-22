using ShellyRpc.Components.Webhook;

namespace ShellyRpc.Tests.Models;

public class WebhookAllSupportedEventsTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		WebhookAllSupportedEvents events = Fixture.Deserialize(
			Fixture.Documentation,
			"Webhook.ListAllSupported",
			ShellyRpcJsonSerializerContext.Default.WebhookAllSupportedEvents
		);

		Assert.Equal(3, events.Types.Length);
		Assert.Equal("value", events.Types[0]["bthomesensor.value_change"].Attributes[0].Name);
		Assert.Equal(0, events.Offset);
		Assert.Equal(35, events.Total);
	}
}
