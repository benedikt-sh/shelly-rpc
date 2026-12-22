using ShellyRpc.Components.Webhook;

namespace ShellyRpc.Tests.Models;

public class WebhookListTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		WebhookList list = Fixture.Deserialize(
			Fixture.Documentation,
			"Webhook.List",
			ShellyRpcJsonSerializerContext.Default.WebhookList
		);

		Assert.Equal(1, list.Revision);
		Assert.Equal(2, list.Webhooks.Length);

		WebhookInfo webhook = list.Webhooks[0];

		Assert.Equal(1, webhook.Id);
		Assert.Equal(0, webhook.ComponentInstanceId);
		Assert.False(webhook.Enabled);
		Assert.Equal("input.toggle_off", webhook.EventType);
		Assert.Equal("When input is OFF", webhook.Name);
		Assert.Equal(["http://10.33.55.167/rpc/Switch.Set?id=2&on=false"], webhook.Urls);
		Assert.Null(webhook.SslCa);
		Assert.Null(webhook.ActiveBetween);
		Assert.Null(webhook.Condition);
		Assert.Equal(0, webhook.RepeatPeriod);
	}
}
