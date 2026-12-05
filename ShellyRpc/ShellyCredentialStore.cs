using System.Collections.Concurrent;
using System.Net;

namespace ShellyRpc;

internal sealed class ShellyCredentialStore
	: ICredentials
{
	private const string DigestAuthenticationType = "Digest";

	private readonly ConcurrentDictionary<string, NetworkCredential> _credentials =
		new ConcurrentDictionary<string, NetworkCredential>();

	public void Set(Uri baseAddress, NetworkCredential credential)
	{
		_credentials[GetAuthority(baseAddress)] = credential;
	}

	public NetworkCredential? GetCredential(Uri uri, string authType)
	{
		// Only answer digest challenges so the password is never sent as basic auth over plain HTTP.
		return !string.Equals(authType, DigestAuthenticationType, StringComparison.OrdinalIgnoreCase)
			? null
			: _credentials.GetValueOrDefault(GetAuthority(uri));
	}

	private static string GetAuthority(Uri uri)
	{
		return uri.GetLeftPart(UriPartial.Authority);
	}
}
