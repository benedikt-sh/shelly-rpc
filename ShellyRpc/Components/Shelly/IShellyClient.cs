namespace ShellyRpc.Components.Shelly;

public interface IShellyClient
{
	/// <summary>
	///		Implements the Shelly.GetDeviceInfo API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellygetdeviceinfo
	/// </summary>
	/// <param name="includeExtraIdentifyingInformation">The flag specifying if extra identifying information should be displayed. Optional</param>
	///  <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DeviceInfo"/> encoded device information.</returns>
	Task<DeviceInfo> GetDeviceInfoAsync(
		bool includeExtraIdentifyingInformation = false,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.GetStatus API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellygetstatus
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DeviceStatus"/> encoded status of all components.</returns>
	Task<DeviceStatus> GetDeviceStatusAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Shelly.GetConfig API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellygetconfig
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DeviceConfig"/> encoded configuration of all components.</returns>
	Task<DeviceConfig> GetDeviceConfigAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Shelly.ListMethods API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellylistmethods
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DeviceMethods"/> encoded methods of the device.</returns>
	Task<DeviceMethods> ListMethodsAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Shelly.ListTimezones API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellylisttimezones
	/// </summary>
	/// <param name="offset">The index of the first timezone to return.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DeviceTimezones"/> encoded supported timezones.</returns>
	Task<DeviceTimezones> ListTimezonesAsync(
		int offset = 0,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.DetectLocation API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellydetectlocation
	/// </summary>
	/// <param name="requestTimeout">The timeout of this request. Defaults to <see cref="ShellyDeviceConfiguration.RequestTimeout"/>, which can be too short for this method.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DeviceLocation"/> encoded detected location.</returns>
	Task<DeviceLocation> DetectLocationAsync(
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.CheckForUpdate API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellycheckforupdate
	/// </summary>
	/// <param name="requestTimeout">The timeout of this request. Defaults to <see cref="ShellyDeviceConfiguration.RequestTimeout"/>, which can be too short for this method.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DeviceFirmwareUpdates"/> encoded available firmware updates.</returns>
	Task<DeviceFirmwareUpdates> CheckForUpdateAsync(
		TimeSpan? requestTimeout = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.Update API of the Shelly-RPC-API.
	///
	///		Takes either <paramref name="stage"/> or <paramref name="url"/>.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyupdate
	/// </summary>
	/// <param name="stage">The type of the new version: <c>stable</c> or <c>beta</c>. Defaults to <c>stable</c>. Optional</param>
	/// <param name="url">The url of the firmware. Optional</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task UpdateFirmwareAsync(
		string? stage = null,
		string? url = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.FactoryReset API of the Shelly-RPC-API.
	///
	///		Resets the configuration of the device. An installed default configuration is applied again afterwards.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyfactoryreset
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task FactoryResetAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Shelly.ResetWiFiConfig API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyresetwificonfig
	/// </summary>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task ResetWiFiConfigAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///		Implements the Shelly.Reboot API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyreboot
	/// </summary>
	/// <param name="delay">The milliseconds until the reboot, at least 500. Defaults to 1000. Optional</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task RebootAsync(
		int? delay = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.SetAuth API of the Shelly-RPC-API.
	///
	///		The client keeps using the password of its <see cref="ShellyDeviceConfiguration"/>.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellysetauth
	/// </summary>
	/// <param name="user">The name of the user, has to be <c>admin</c>.</param>
	/// <param name="realm">The id of the device.</param>
	/// <param name="ha1">The SHA-256 hash of <c>user:realm:password</c> as hex string. <c>null</c> to disable the authentication.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	Task SetAuthAsync(
		string user,
		string realm,
		string? ha1,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.PutUserCA API of the Shelly-RPC-API.
	///
	///		Uploads the CA bundle <c>user_ca.pem</c> for outbound connections.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyputuserca
	/// </summary>
	/// <param name="data">The CA bundle in PEM format, or a part of it. <c>null</c> to remove the existing file.</param>
	/// <param name="append"><c>true</c> to append the data to the existing file, <c>false</c> to replace it.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DevicePutFileResult"/> encoded size of the file.</returns>
	Task<DevicePutFileResult> PutUserCaAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.PutTLSClientCert API of the Shelly-RPC-API.
	///
	///		Uploads the client certificate for outbound connections.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyputtlsclientcert
	/// </summary>
	/// <param name="data">The certificate in PEM format, or a part of it. <c>null</c> to remove the existing file.</param>
	/// <param name="append"><c>true</c> to append the data to the existing file, <c>false</c> to replace it.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DevicePutFileResult"/> encoded size of the file.</returns>
	Task<DevicePutFileResult> PutTlsClientCertAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.PutTLSClientKey API of the Shelly-RPC-API.
	///
	///		Uploads the private key of the client certificate for outbound connections.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyputtlsclientkey
	/// </summary>
	/// <param name="data">The private key in PEM format, or a part of it. <c>null</c> to remove the existing file.</param>
	/// <param name="append"><c>true</c> to append the data to the existing file, <c>false</c> to replace it.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DevicePutFileResult"/> encoded size of the file.</returns>
	Task<DevicePutFileResult> PutTlsClientKeyAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.PutHTTPServerCert API of the Shelly-RPC-API.
	///
	///		Uploads the certificate of the HTTPS server. Removing it also removes the private key and the CA bundle.
	///		Available since firmware 2.0.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyputhttpservercert
	/// </summary>
	/// <param name="data">The certificate in PEM format, or a part of it. <c>null</c> to remove the existing file.</param>
	/// <param name="append"><c>true</c> to append the data to the existing file, <c>false</c> to replace it.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DevicePutServerFileResult"/> encoded result of the change.</returns>
	Task<DevicePutServerFileResult> PutHttpServerCertAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.PutHTTPServerKey API of the Shelly-RPC-API.
	///
	///		Uploads the private key of the HTTPS server. Removing it also removes the certificate and the CA bundle.
	///		Available since firmware 2.0.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyputhttpserverkey
	/// </summary>
	/// <param name="data">The private key in PEM format, or a part of it. <c>null</c> to remove the existing file.</param>
	/// <param name="append"><c>true</c> to append the data to the existing file, <c>false</c> to replace it.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DevicePutServerFileResult"/> encoded result of the change.</returns>
	Task<DevicePutServerFileResult> PutHttpServerKeyAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.PutHTTPServerCABundle API of the Shelly-RPC-API.
	///
	///		Uploads the CA bundle of the HTTPS server. With a CA bundle, the device only accepts HTTPS clients that have
	///		a certificate signed by it. Available since firmware 2.0.0.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyputhttpservercabundle
	/// </summary>
	/// <param name="data">The CA bundle in PEM format, or a part of it. <c>null</c> to remove the existing file.</param>
	/// <param name="append"><c>true</c> to append the data to the existing file, <c>false</c> to replace it.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DevicePutServerFileResult"/> encoded result of the change.</returns>
	Task<DevicePutServerFileResult> PutHttpServerCaBundleAsync(
		string? data,
		bool append = false,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	///		Implements the Shelly.GetComponents API of the Shelly-RPC-API.
	///
	///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellygetcomponents
	/// </summary>
	/// <param name="offset">The index of the first component to return.</param>
	/// <param name="include">The information to return for each component: <c>status</c>, <c>config</c> or both. Defaults to only the keys. Optional</param>
	/// <param name="keys">The keys of the components to return, for example <c>switch:0</c>. Defaults to all components. Optional</param>
	/// <param name="dynamicOnly"><c>true</c> to return only dynamic components, <c>false</c> otherwise.</param>
	/// <param name="cancellationToken">The <see cref="CancellationToken"/> encoded token to notify if the operation should be canceled.</param>
	/// <returns>The <see cref="DeviceComponents"/> encoded components of the device.</returns>
	Task<DeviceComponents> GetComponentsAsync(
		int offset = 0,
		string[]? include = null,
		string[]? keys = null,
		bool dynamicOnly = false,
		CancellationToken cancellationToken = default
	);
}
