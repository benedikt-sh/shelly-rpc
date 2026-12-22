using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

internal sealed class BleAdvertiseOnceParameters
{
	[JsonPropertyName("adv_data")]
	public string AdvertisementData { get; set; } = string.Empty;

	[JsonPropertyName("scan_rsp")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? ScanResponse { get; set; }
}
