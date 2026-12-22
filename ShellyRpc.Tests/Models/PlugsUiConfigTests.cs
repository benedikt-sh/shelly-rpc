using ShellyRpc.Components.PlugsUi;

namespace ShellyRpc.Tests.Models;

public class PlugsUiConfigTests
{
	[Fact]
	public void Deserialize_ReadsDocumentedFields()
	{
		PlugsUiConfig config = Fixture.Deserialize(
			Fixture.Documentation,
			"PLUGS_UI.GetConfig",
			ShellyRpcJsonSerializerContext.Default.PlugsUiConfig
		);

		Assert.Equal("power", config.Leds.Mode);
		Assert.Equal([0, 100, 0], config.Leds.Colors.Switch0.On.Rgb!);
		Assert.Equal(100, config.Leds.Colors.Switch0.On.Brightness);
		Assert.Equal([100, 0, 0], config.Leds.Colors.Switch0.Off.Rgb!);
		Assert.Equal(100, config.Leds.Colors.Power.Brightness);
		Assert.False(config.Leds.NightMode.Enabled);
		Assert.Equal(10, config.Leds.NightMode.Brightness);
		Assert.Equal(["22:00", "06:00"], config.Leds.NightMode.ActiveBetween);
		Assert.Equal("momentary", config.Controls.Switch0.InputMode);
	}
}
