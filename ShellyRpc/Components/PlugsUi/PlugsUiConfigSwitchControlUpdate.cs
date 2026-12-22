using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Changes to the effect of the button of the plug on the output.
/// </summary>
public class PlugsUiConfigSwitchControlUpdate
{
	/// <summary>
	///		Mode of the button: <c>momentary</c> switches the output, <c>detached</c> has no effect on it.
	/// </summary>
	[JsonPropertyName("in_mode")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public Optional<string> InputMode { get; set; }
}
