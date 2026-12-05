using ShellyRpc.Components.Shelly;

namespace ShellyRpc.Tests.Models;

public class DeviceInfoTests
{
	[Theory]
	[InlineData(Fixture.PlusPlugS, 2, "1.7.6", "shellyplusplugs-aabbccddeeff", "AABBCCDDEEFF")]
	[InlineData(Fixture.PlugSG3, 3, "2.2.0", "shellyplugsg3-112233445566", "112233445566")]
	public void Deserialize_ReadsIdentification(string device, int generation, string version, string id, string mac)
	{
		DeviceInfo deviceInfo = Load(device);

		Assert.Equal(generation, deviceInfo.Generation);
		Assert.Equal(version, deviceInfo.Version);
		Assert.Equal(id, deviceInfo.Id);
		Assert.Equal(mac, deviceInfo.Mac);
		Assert.Equal(id, deviceInfo.AuthDomain);
	}

	[Fact]
	public void Deserialize_NameIsNull_WhenDeviceHasNoName()
	{
		DeviceInfo deviceInfo = Load(Fixture.PlugSG3);

		Assert.Null(deviceInfo.Name);
	}

	[Fact]
	public void Deserialize_Gen3OnlyFieldsAreNull_ForGen2Device()
	{
		DeviceInfo deviceInfo = Load(Fixture.PlusPlugS);

		Assert.Equal("test-plug", deviceInfo.Name);
		Assert.Null(deviceInfo.Matter);
		Assert.Null(deviceInfo.EnhancedSecurity);
	}

	private static DeviceInfo Load(string device)
	{
		return Fixture.Deserialize(device, "Shelly.GetDeviceInfo", ShellyRpcJsonSerializerContext.Default.DeviceInfo);
	}
}
