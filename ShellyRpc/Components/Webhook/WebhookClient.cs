using System.Text.Json;

namespace ShellyRpc.Components.Webhook;

internal sealed class WebhookClient(RpcHttpClient httpClient)
	: IWebhookClient
{
	private const string ListSupportedEventsRoute = "/rpc/Webhook.ListSupported";

	private const string ListAllSupportedEventsRoute = "/rpc/Webhook.ListAllSupported?offset={0}";

	private const string ListWebhooksRoute = "/rpc/Webhook.List";

	private const string CreateWebhookRoute = "/rpc/Webhook.Create";

	private const string UpdateWebhookRoute = "/rpc/Webhook.Update";

	private const string DeleteWebhookRoute = "/rpc/Webhook.Delete";

	private const string DeleteAllWebhooksRoute = "/rpc/Webhook.DeleteAll";

	/// <inheritdoc />
	public async Task<WebhookSupportedEvents> ListSupportedEventsAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListSupportedEventsRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WebhookSupportedEvents
			)
			?? throw new DeserializationException(ListSupportedEventsRoute);
	}

	/// <inheritdoc />
	public async Task<WebhookAllSupportedEvents> ListAllSupportedEventsAsync(
		int offset = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListAllSupportedEventsRoute.Replace(
					"{0}",
					offset.ToString()
				),
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WebhookAllSupportedEvents
			)
			?? throw new DeserializationException(ListAllSupportedEventsRoute);
	}

	/// <inheritdoc />
	public async Task<WebhookList> ListWebhooksAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.GetAsync(
				ListWebhooksRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WebhookList
			)
			?? throw new DeserializationException(ListWebhooksRoute);
	}

	/// <inheritdoc />
	public async Task<WebhookCreateResult> CreateWebhookAsync(
		string eventType,
		int componentInstanceId,
		string[] urls,
		bool enabled = false,
		string? name = null,
		string? sslCa = null,
		string[]? activeBetween = null,
		string? condition = null,
		int repeatPeriod = 0,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				CreateWebhookRoute,
				new WebhookCreateParameters
				{
					EventType           = eventType,
					ComponentInstanceId = componentInstanceId,
					Urls                = urls,
					Enabled             = enabled,
					Name                = name,
					SslCa               = sslCa,
					ActiveBetween       = activeBetween,
					Condition           = condition,
					RepeatPeriod        = repeatPeriod,
				},
				ShellyRpcJsonSerializerContext.Default.WebhookCreateParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WebhookCreateResult
			)
			?? throw new DeserializationException(CreateWebhookRoute);
	}

	/// <inheritdoc />
	public async Task<WebhookChangeResult> UpdateWebhookAsync(
		int webhookId,
		Optional<string> eventType = default,
		Optional<int> componentInstanceId = default,
		Optional<string[]> urls = default,
		Optional<bool> enabled = default,
		Optional<string?> name = default,
		Optional<string?> sslCa = default,
		Optional<string[]?> activeBetween = default,
		Optional<string?> condition = default,
		Optional<int> repeatPeriod = default,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				UpdateWebhookRoute,
				new WebhookUpdateParameters
				{
					Id                  = webhookId,
					EventType           = eventType,
					ComponentInstanceId = componentInstanceId,
					Urls                = urls,
					Enabled             = enabled,
					Name                = name,
					SslCa               = sslCa,
					ActiveBetween       = activeBetween,
					Condition           = condition,
					RepeatPeriod        = repeatPeriod,
				},
				ShellyRpcJsonSerializerContext.Default.WebhookUpdateParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WebhookChangeResult
			)
			?? throw new DeserializationException(UpdateWebhookRoute);
	}

	/// <inheritdoc />
	public async Task<WebhookChangeResult> DeleteWebhookAsync(
		int webhookId,
		CancellationToken cancellationToken = default
	)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				DeleteWebhookRoute,
				new WebhookDeleteParameters
				{
					Id = webhookId,
				},
				ShellyRpcJsonSerializerContext.Default.WebhookDeleteParameters,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WebhookChangeResult
			)
			?? throw new DeserializationException(DeleteWebhookRoute);
	}

	/// <inheritdoc />
	public async Task<WebhookChangeResult> DeleteAllWebhooksAsync(CancellationToken cancellationToken = default)
	{
		using HttpResponseMessage result = await httpClient
			.PostAsync(
				DeleteAllWebhooksRoute,
				cancellationToken
			);

		result.EnsureSuccessStatusCode();

		return JsonSerializer.Deserialize(
				await result.Content.ReadAsStringAsync(cancellationToken),
				ShellyRpcJsonSerializerContext.Default.WebhookChangeResult
			)
			?? throw new DeserializationException(DeleteAllWebhooksRoute);
	}
}
