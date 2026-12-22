using System.Text.Json.Serialization;

namespace ShellyRpc.Components.PlugsUi;

/// <summary>
///		Effect of the button of the plug on the output.
/// </summary>
public class PlugsUiConfigSwitchControl
{
	/// <summary>
	///		Mode of the button: <c>momentary</c> switches the output, <c>detached</c> has no effect on it.
	/// </summary>
	[JsonPropertyName("in_mode")]
	public string InputMode { get; set; } = string.Empty;
}
