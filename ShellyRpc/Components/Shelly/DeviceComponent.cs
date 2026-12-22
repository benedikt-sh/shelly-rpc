using System.Text.Json;
using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Component of the device.
/// </summary>
public class DeviceComponent
{
	/// <summary>
	///		Key of the component, for example <c>switch:0</c>.
	/// </summary>
	[JsonPropertyName("key")]
	public string Key { get; set; } = string.Empty;

	/// <summary>
	///		Status of the component. Only reported when it is requested.
	/// </summary>
	[JsonPropertyName("status")]
	public JsonElement? Status { get; set; }

	/// <summary>
	///		Configuration of the component. Only reported when it is requested.
	/// </summary>
	[JsonPropertyName("config")]
	public JsonElement? Config { get; set; }

	/// <summary>
	///		Attributes of the component, <c>null</c> if there are none.
	/// </summary>
	[JsonPropertyName("attrs")]
	public JsonElement? Attributes { get; set; }
}
