using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace ShellyRpc.Tests;

internal static class Fixture
{
	public const string PlusPlugS = "PlusPlugS-1.7.6";

	public const string PlugSG3 = "PlugSG3-2.2.0";

	public static T Deserialize<T>(string device, string method, JsonTypeInfo<T> typeInfo)
	{
		string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", device, $"{method}.json");

		return JsonSerializer.Deserialize(File.ReadAllText(path), typeInfo)
			?? throw new InvalidOperationException($"Fixture {path} deserialized to null");
	}
}
