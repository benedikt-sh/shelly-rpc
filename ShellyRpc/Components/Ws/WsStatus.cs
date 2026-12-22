using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ws;

/// <summary>
///		Status of the outbound websocket connection, as returned by Ws.GetStatus.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Ws#status
/// </summary>
public class WsStatus
{
	/// <summary>
	///		<c>true</c> if the device is connected to the websocket server, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("connected")]
	public bool Connected { get; set; }
}
