namespace ShellyRpc.Components;

public class DeserializationException(string requestRoute)
	: Exception($"Could not deserialize response from {requestRoute}");
