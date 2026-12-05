using ShellyRpc.Components.Switch;

namespace ShellyRpc.Tests.Models;

public class SwitchStatusTests
{
	[Theory]
	[InlineData(Fixture.PlusPlugS, true, 26.4, 236.1, 0.142, 32.9)]
	[InlineData(Fixture.PlugSG3, true, 0.0, 235.8, 0.0, 40.3)]
	public void Deserialize_ReadsMeasurements(
		string device,
		bool output,
		double power,
		double voltage,
		double current,
		double celsius
	)
	{
		SwitchStatus status = Load(device);

		Assert.Equal(output, status.Output);
		Assert.Equal(power, status.Power);
		Assert.Equal(voltage, status.Voltage);
		Assert.Equal(current, status.Current);
		Assert.Equal(celsius, status.Temperature.Celsius);
	}

	[Fact]
	public void Deserialize_ReadsFrequency_WhenDeviceReportsIt()
	{
		SwitchStatus status = Load(Fixture.PlugSG3);

		Assert.Equal(49.9, status.Frequency);
	}

	private static SwitchStatus Load(string device)
	{
		return Fixture.Deserialize(device, "Switch.GetStatus", ShellyRpcJsonSerializerContext.Default.SwitchStatus);
	}
}
