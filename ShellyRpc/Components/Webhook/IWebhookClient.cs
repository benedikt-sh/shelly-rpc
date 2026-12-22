namespace ShellyRpc.Components.Webhook;

public interface IWebhookClient
{
	/// <summary>
	///		Implements the Webhook.ListSupported API of the Shelly-RPC-API.
	///
	///		Deprecated since firmware 2.0.0 in favor of Webhook.ListAllSupported.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhooklistsupported
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WebhookSupportedEvents"/> encoded supported events.</returns>
	Task<WebhookSupportedEvents> ListSupportedEventsAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Webhook.ListAllSupported API of the Shelly-RPC-API.
	///
	///		Available since firmware 2.0.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhooklistallsupported
	/// </summary>
	/// <param name="offset">The index of the first event to return.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WebhookAllSupportedEvents"/> encoded supported events.</returns>
	Task<WebhookAllSupportedEvents> ListAllSupportedEventsAsync(
		int offset = 0,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Webhook.List API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhooklist
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WebhookList"/> encoded webhooks of the device.</returns>
	Task<WebhookList> ListWebhooksAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Webhook.Create API of the Shelly-RPC-API.
	///
	///		A device supports up to 20 webhooks.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhookcreate
	/// </summary>
	/// <param name="eventType">The event that triggers the webhook, for example <c>switch.on</c>.</param>
	/// <param name="componentInstanceId">The id of the component instance that triggers the event.</param>
	/// <param name="urls">The urls to call, up to 5 with up to 300 characters each.</param>
	/// <param name="enabled"><c>true</c> to enable the webhook, <c>false</c> otherwise.</param>
	/// <param name="name">The name of the webhook.</param>
	/// <param name="sslCa">The validation of certificates: <c>null</c> verifies them with the built-in CA bundle, <c>user_ca.pem</c> with the CA uploaded by the user, <c>*</c> disables the validation.</param>
	/// <param name="activeBetween">The start and end of the period in which the webhook is active, in the format <c>HH:MM</c>. <c>null</c> for always.</param>
	/// <param name="condition">The expression that has to be true for the webhook to be called, for example <c>ev.apower > 100</c>.</param>
	/// <param name="repeatPeriod">The minimum seconds between two calls. <c>0</c> calls the webhook for every event, a negative value only when the condition becomes true.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WebhookCreateResult"/> encoded id of the created webhook.</returns>
	Task<WebhookCreateResult> CreateWebhookAsync(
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
	);

	/// <summary>
	///		Implements the Webhook.Update API of the Shelly-RPC-API.
	///
	///		Parameters that are not specified keep their value.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhookupdate
	/// </summary>
	/// <param name="webhookId">The id of the webhook.</param>
	/// <param name="eventType">The event that triggers the webhook, for example <c>switch.on</c>.</param>
	/// <param name="componentInstanceId">The id of the component instance that triggers the event.</param>
	/// <param name="urls">The urls to call, up to 5 with up to 300 characters each.</param>
	/// <param name="enabled"><c>true</c> to enable the webhook, <c>false</c> otherwise.</param>
	/// <param name="name">The name of the webhook.</param>
	/// <param name="sslCa">The validation of certificates: <c>null</c> verifies them with the built-in CA bundle, <c>user_ca.pem</c> with the CA uploaded by the user, <c>*</c> disables the validation.</param>
	/// <param name="activeBetween">The start and end of the period in which the webhook is active, in the format <c>HH:MM</c>. <c>null</c> for always.</param>
	/// <param name="condition">The expression that has to be true for the webhook to be called, for example <c>ev.apower > 100</c>.</param>
	/// <param name="repeatPeriod">The minimum seconds between two calls. <c>0</c> calls the webhook for every event, a negative value only when the condition becomes true.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WebhookChangeResult"/> encoded result of the change.</returns>
	Task<WebhookChangeResult> UpdateWebhookAsync(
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
	);

	/// <summary>
	///		Implements the Webhook.Delete API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhookdelete
	/// </summary>
	/// <param name="webhookId">The id of the webhook.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WebhookChangeResult"/> encoded result of the change.</returns>
	Task<WebhookChangeResult> DeleteWebhookAsync(
		int webhookId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Webhook.DeleteAll API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Webhook#webhookdeleteall
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="WebhookChangeResult"/> encoded result of the change.</returns>
	Task<WebhookChangeResult> DeleteAllWebhooksAsync(CancellationToken cancellationToken = default);
}
