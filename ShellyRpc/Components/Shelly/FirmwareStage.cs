using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Type of a firmware version, as accepted by Shelly.Update.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellyupdate
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<FirmwareStage>))]
public enum FirmwareStage
{
	[JsonStringEnumMemberName("stable")]
	Stable,

	[JsonStringEnumMemberName("beta")]
	Beta,
}
