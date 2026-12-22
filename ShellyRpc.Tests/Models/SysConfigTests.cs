using ShellyRpc.Components.Sys;

namespace ShellyRpc.Tests.Models;

public class SysConfigTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		SysConfig config = Fixture.Deserialize(
			Fixture.Documentation,
			"Sys.GetConfig",
			ShellyRpcJsonSerializerContext.Default.SysConfig
		);

		Assert.Null(config.Device.Name);
		Assert.Equal("A8032AB636EC", config.Device.Mac);
		Assert.True(config.Device.TlsCheckCertificateValidityTime);
		Assert.False(config.Device.EnhancedSecurity);
		Assert.Equal("Europe/Sofia", config.Location.Timezone);
		Assert.Equal(42.6534, config.Location.Latitude);
		Assert.Equal(23.31119, config.Location.Longitude);
		Assert.False(config.Debug.Websocket.Enabled);
		Assert.Null(config.Debug.Udp.Address);
		Assert.Null(config.Debug.FileLog);
		Assert.NotNull(config.UiData);
		Assert.Null(config.RpcUdp.ListenPort);
		Assert.Equal("time.google.com", config.Sntp.Server);
		Assert.Equal(10, config.ConfigRevision);
	}
}
