using ShellyRpc.Components.Webhook;

namespace ShellyRpc.Tests.Clients;

public class WebhookClientTests
{
	[Fact]
	public Task ListSupportedEventsAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Webhook.ListSupportedEventsAsync(cancellationToken),
			"GET /rpc/Webhook.ListSupported"
		);
	}

	[Fact]
	public Task ListAllSupportedEventsAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Webhook.ListAllSupportedEventsAsync(10, cancellationToken),
			"GET /rpc/Webhook.ListAllSupported?offset=10"
		);
	}

	[Fact]
	public Task ListWebhooksAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Webhook.ListWebhooksAsync(cancellationToken),
			"GET /rpc/Webhook.List"
		);
	}

	[Fact]
	public Task CreateWebhookAsync_OmitsOptionalParameters_WhenTheyAreNotSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Webhook.CreateWebhookAsync(
					"switch.on",
					0,
					["http://192.168.1.11/rpc/Switch.Set?id=0&on=true"],
					true,
					cancellationToken: cancellationToken
				),
			"POST /rpc/Webhook.Create",
			"""{"event":"switch.on","cid":0,"urls":["http://192.168.1.11/rpc/Switch.Set?id=0&on=true"],"enable":true,"repeat_period":0}"""
		);
	}

	[Fact]
	public Task CreateWebhookAsync_SendsOptionalParameters_WhenTheyAreSpecified()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Webhook.CreateWebhookAsync(
					"switch.active_power_change",
					0,
					["http://192.168.1.11"],
					true,
					"power",
					"*",
					["08:00", "20:00"],
					"ev.apower > 100",
					60,
					cancellationToken
				),
			"POST /rpc/Webhook.Create",
			"""{"event":"switch.active_power_change","cid":0,"urls":["http://192.168.1.11"],"enable":true,"name":"power","ssl_ca":"*","active_between":["08:00","20:00"],"condition":"ev.apower > 100","repeat_period":60}"""
		);
	}

	[Fact]
	public Task UpdateWebhookAsync_SendsOnlySpecifiedParameters()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) =>
				device.Webhook.UpdateWebhookAsync(
					3,
					enabled: false,
					name: "WebhookSwitchChain",
					condition: null,
					cancellationToken: cancellationToken
				),
			"POST /rpc/Webhook.Update",
			"""{"id":3,"enable":false,"name":"WebhookSwitchChain","condition":null}"""
		);
	}

	[Fact]
	public Task DeleteWebhookAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Webhook.DeleteWebhookAsync(3, cancellationToken),
			"POST /rpc/Webhook.Delete",
			"""{"id":3}"""
		);
	}

	[Fact]
	public Task DeleteAllWebhooksAsync_SendsRequest()
	{
		return RpcAssert.SendsAsync(
			(device, cancellationToken) => device.Webhook.DeleteAllWebhooksAsync(cancellationToken),
			"POST /rpc/Webhook.DeleteAll",
			"""{}"""
		);
	}
}
