using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Information to return for each component, as accepted by Shelly.GetComponents.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellygetcomponents
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<DeviceComponentInclude>))]
public enum DeviceComponentInclude
{
	[JsonStringEnumMemberName("status")]
	Status,

	[JsonStringEnumMemberName("config")]
	Config,
}
