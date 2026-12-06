using ShellyRpc.Components.Switch;

namespace ShellyRpc.Tests.Models;

public class SwitchConfigTests
{
	[Theory]
	[InlineData(Fixture.PlusPlugS, "restore_last")]
	[InlineData(Fixture.PlugSG3, "off")]
	public void Deserialize_ReadsCommonFields(string device, string initialState)
	{
		SwitchConfig config = Load(device);

		Assert.Equal(0, config.Id);
		Assert.Null(config.Name);
		Assert.Equal(initialState, config.InitialState);
		Assert.Equal(60.0, config.AutoOnDelay);
		Assert.Equal(60.0, config.AutoOffDelay);
		Assert.Equal(2500, config.PowerLimit);
		Assert.Equal(280, config.VoltageLimit);
		Assert.Equal(12.0, config.CurrentLimit);
	}

	[Fact]
	public void Deserialize_ReadsGen3OnlyFields()
	{
		SwitchConfig config = Load(Fixture.PlugSG3);

		Assert.False(config.PowerRestoreDelayEnabled);
		Assert.Equal(60.0, config.PowerRestoreDelay);
		Assert.True(config.AutorecoverVoltageErrors);
		Assert.False(config.Reverse);
		Assert.NotNull(config.Counts);
		Assert.True(config.Counts.Enabled);
		Assert.Equal(100, config.Counts.PowerThreshold);
	}

	[Fact]
	public void Deserialize_OptionalFieldsAreNull_WhenDeviceDoesNotReportThem()
	{
		SwitchConfig config = Load(Fixture.PlusPlugS);

		Assert.Null(config.InputMode);
		Assert.Null(config.InputLocked);
		Assert.Null(config.PowerRestoreDelayEnabled);
		Assert.Null(config.PowerRestoreDelay);
		Assert.Null(config.UndervoltageLimit);
		Assert.Null(config.Reverse);
		Assert.Null(config.Counts);
	}

	private static SwitchConfig Load(string device)
	{
		return Fixture.Deserialize(device, "Switch.GetConfig", ShellyRpcJsonSerializerContext.Default.SwitchConfig);
	}
}
