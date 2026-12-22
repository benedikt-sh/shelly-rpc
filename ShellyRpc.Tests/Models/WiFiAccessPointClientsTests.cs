using ShellyRpc.Components.WiFi;

namespace ShellyRpc.Tests.Models;

public class WiFiAccessPointClientsTests
{
	[Fact]
	public void Deserialize_ReadsClients()
	{
		WiFiAccessPointClients clients = Fixture.Deserialize(
			Fixture.Documentation,
			"WiFi.ListAPClients",
			ShellyRpcJsonSerializerContext.Default.WiFiAccessPointClients
		);

		Assert.Equal(1655723139, clients.Timestamp);

		WiFiAccessPointClient client = Assert.Single(clients.Clients);

		Assert.Equal("a4:97:b1:d0:59:65", client.Mac);
		Assert.Equal("192.168.33.64", client.Ip);
		Assert.False(client.IsIpStatic);
		Assert.Equal(0, client.MappedPort);
		Assert.Equal(1655723070, client.ConnectedSince);
	}
}
