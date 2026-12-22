using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

internal sealed class BleSendBtHomeCommandParameters
{
	[JsonPropertyName("opcode")]
	public int Opcode { get; set; }

	[JsonPropertyName("key")]
	public string Key { get; set; } = string.Empty;

	[JsonPropertyName("args")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Arguments { get; set; }
}
