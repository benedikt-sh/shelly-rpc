using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Switch;

/// <summary>
///		Status of a Switch component instance, as returned by Switch.GetStatus.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Switch#status
/// </summary>
public class SwitchStatus
{
	/// <summary>
	///		<c>true</c> if the output channel is currently on, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("output")]
	public bool Output { get; set; }

	/// <summary>
	///		Last measured instantaneous active power in watts delivered to the attached load.
	///		Only reported by devices with power metering.
	/// </summary>
	[JsonPropertyName("apower")]
	public double Power { get; set; }

	/// <summary>
	///		Last measured voltage in volts. Only reported by devices with power metering.
	/// </summary>
	[JsonPropertyName("voltage")]
	public double Voltage { get; set; }

	/// <summary>
	///		Last measured current in amperes. Only reported by devices with power metering.
	/// </summary>
	[JsonPropertyName("current")]
	public double Current { get; set; }

	/// <summary>
	///		Last measured network frequency in hertz. Not reported by every device.
	/// </summary>
	[JsonPropertyName("freq")]
	public double Frequency { get; set; }

	/// <summary>
	///		Temperature of the device. Not reported by every device.
	/// </summary>
	[JsonPropertyName("temperature")]
	public SwitchStatusTemperature Temperature { get; set; } =  new SwitchStatusTemperature();
}
