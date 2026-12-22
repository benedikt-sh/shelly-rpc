using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace ShellyRpc;

internal sealed class OptionalJsonConverter<T>
	: JsonConverter<Optional<T>>
{
	public override bool HandleNull => true;

	public override Optional<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return new Optional<T>(JsonSerializer.Deserialize(ref reader, GetValueTypeInfo(options))!);
	}

	public override void Write(Utf8JsonWriter writer, Optional<T> value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.Value!, GetValueTypeInfo(options));
	}

	private static JsonTypeInfo<T> GetValueTypeInfo(JsonSerializerOptions options)
	{
		return (JsonTypeInfo<T>)options.GetTypeInfo(typeof(T));
	}
}
