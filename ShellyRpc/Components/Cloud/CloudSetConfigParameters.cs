using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Cloud;

internal sealed class CloudSetConfigParameters
{
	[JsonPropertyName("config")]
	public CloudConfigUpdate Config { get; set; } = new CloudConfigUpdate();
}
