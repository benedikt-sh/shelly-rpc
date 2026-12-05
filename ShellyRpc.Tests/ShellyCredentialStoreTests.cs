using System.Net;

namespace ShellyRpc.Tests;

public class ShellyCredentialStoreTests
{
	private static readonly NetworkCredential _credential = new("admin", "secret");

	[Fact]
	public void GetCredential_ReturnsCredential_ForDigestChallengeOfKnownDevice()
	{
		var store = new ShellyCredentialStore();
		store.Set(new Uri("http://192.168.1.10"), _credential);

		NetworkCredential? credential = store.GetCredential(
			new Uri("http://192.168.1.10/rpc/Switch.GetStatus?id=0"),
			"Digest"
		);

		Assert.Same(_credential, credential);
	}

	[Fact]
	public void GetCredential_ReturnsNull_ForBasicChallenge()
	{
		var store = new ShellyCredentialStore();
		store.Set(new Uri("http://192.168.1.10"), _credential);

		NetworkCredential? credential = store.GetCredential(new Uri("http://192.168.1.10/rpc"), "Basic");

		Assert.Null(credential);
	}

	[Fact]
	public void GetCredential_ReturnsNull_ForUnknownDevice()
	{
		var store = new ShellyCredentialStore();
		store.Set(new Uri("http://192.168.1.10"), _credential);

		NetworkCredential? credential = store.GetCredential(new Uri("http://192.168.1.11/rpc"), "Digest");

		Assert.Null(credential);
	}
}
