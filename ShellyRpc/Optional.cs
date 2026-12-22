using System.Text.Json.Serialization;

namespace ShellyRpc;

/// <summary>
///		Field of a configuration update. A field that is not set is not sent, so the device keeps its value. A field
///		set to <c>null</c> is sent as <c>null</c>, which resets it on the device.
/// </summary>
/// <typeparam name="T">Type of the value.</typeparam>
[JsonConverter(typeof(OptionalJsonConverter<>))]
public readonly record struct Optional<T>
{
	/// <summary>
	///		Creates a field that is sent to the device.
	/// </summary>
	/// <param name="value">The value to send.</param>
	public Optional(T value)
	{
		Value = value;
		IsSet = true;
	}

	/// <summary>
	///		<c>true</c> if the field is sent to the device, <c>false</c> otherwise.
	/// </summary>
	public bool IsSet { get; }

	/// <summary>
	///		Value to send, the default of <typeparamref name="T"/> if the field is not set.
	/// </summary>
	public T? Value { get; }

	/// <summary>
	///		Creates a field that is sent to the device.
	/// </summary>
	/// <param name="value">The value to send.</param>
	public static implicit operator Optional<T>(T value)
	{
		return new Optional<T>(value);
	}
}
