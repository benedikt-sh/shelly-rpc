using ShellyRpc.Components.Webhook;

namespace ShellyRpc.Tests.Models;

public class WebhookSupportedEventsTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		WebhookSupportedEvents events = Fixture.Deserialize(
			Fixture.Documentation,
			"Webhook.ListSupported",
			ShellyRpcJsonSerializerContext.Default.WebhookSupportedEvents
		);

		Assert.Equal(8, events.Types.Count);
		Assert.Empty(events.Types["switch.on"].Attributes);

		WebhookEventAttribute attribute = events.Types["temperature.change"].Attributes[0];

		Assert.Equal("tC", attribute.Name);
		Assert.Equal("number", attribute.Type);
		Assert.Equal("New temperature in Celsius", attribute.Description);
	}
}
