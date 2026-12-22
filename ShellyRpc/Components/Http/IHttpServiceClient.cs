namespace ShellyRpc.Components.Http;

public interface IHttpServiceClient
{
	/// <summary>
	///		Implements the HTTP.GET API of the Shelly-RPC-API.
	///
	///		Lets the device send a GET request.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/HTTP#httpget
	/// </summary>
	/// <param name="url">The url of the request.</param>
	/// <param name="timeout">The seconds after which the device aborts the request. Optional</param>
	/// <param name="sslCa">The validation of the certificate of the server: <c>null</c> verifies it with the built-in CA bundle, <c>user_ca.pem</c> with the CA uploaded by the user, <c>*</c> disables the validation. Optional</param>
	/// <param name="requestTimeout">The timeout of this request. Defaults to <see cref="ShellyDeviceConfiguration.RequestTimeout"/>, which can be too short for this method.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="HttpResult"/> encoded response received by the device.</returns>
	Task<HttpResult> GetAsync(
		string url,
		int? timeout = null,
		string? sslCa = null,
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the HTTP.POST API of the Shelly-RPC-API.
	///
	///		Lets the device send a POST request.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/HTTP#httppost
	/// </summary>
	/// <param name="url">The url of the request.</param>
	/// <param name="body">The body of the request. Optional</param>
	/// <param name="binaryBody">The binary body of the request, cannot be combined with <paramref name="body"/>. Optional</param>
	/// <param name="contentType">The content type of the request. Defaults to <c>application/json</c>. Optional</param>
	/// <param name="timeout">The seconds after which the device aborts the request. Optional</param>
	/// <param name="sslCa">The validation of the certificate of the server: <c>null</c> verifies it with the built-in CA bundle, <c>user_ca.pem</c> with the CA uploaded by the user, <c>*</c> disables the validation. Optional</param>
	/// <param name="requestTimeout">The timeout of this request. Defaults to <see cref="ShellyDeviceConfiguration.RequestTimeout"/>, which can be too short for this method.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="HttpResult"/> encoded response received by the device.</returns>
	Task<HttpResult> PostAsync(
		string url,
		string? body = null,
		byte[]? binaryBody = null,
		string? contentType = null,
		int? timeout = null,
		string? sslCa = null,
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the HTTP.Request API of the Shelly-RPC-API.
	///
	///		Lets the device send a request with any of the supported methods.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/HTTP#httprequest
	/// </summary>
	/// <param name="method">The method of the request: <c>GET</c>, <c>POST</c>, <c>PUT</c>, <c>HEAD</c> or <c>DELETE</c>.</param>
	/// <param name="url">The url of the request.</param>
	/// <param name="body">The body of the request. Optional</param>
	/// <param name="binaryBody">The binary body of the request, cannot be combined with <paramref name="body"/>. Optional</param>
	/// <param name="headers">The headers of the request, up to 15. Optional</param>
	/// <param name="timeout">The seconds after which the device aborts the request. Optional</param>
	/// <param name="sslCa">The validation of the certificate of the server: <c>null</c> verifies it with the built-in CA bundle, <c>user_ca.pem</c> with the CA uploaded by the user, <c>*</c> disables the validation. Optional</param>
	/// <param name="requestTimeout">The timeout of this request. Defaults to <see cref="ShellyDeviceConfiguration.RequestTimeout"/>, which can be too short for this method.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="HttpResult"/> encoded response received by the device.</returns>
	Task<HttpResult> RequestAsync(
		string method,
		string url,
		string? body = null,
		byte[]? binaryBody = null,
		Dictionary<string, string>? headers = null,
		int? timeout = null,
		string? sslCa = null,
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	);
}
