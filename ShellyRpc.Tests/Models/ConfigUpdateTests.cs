using System.Reflection;
using System.Text.Json;

namespace ShellyRpc.Tests.Models;

public class ConfigUpdateTests
{
	public static TheoryData<Type> UpdateTypes =>
		new TheoryData<Type>(
			typeof(IShellyDevice)
				.Assembly
				.GetExportedTypes()
				.Where(type => type.Name.EndsWith("Update") && type.GetProperties().Any(IsOptional))
		);

	[Theory]
	[MemberData(nameof(UpdateTypes))]
	public void Serialize_OmitsFields_WhenTheyAreNotSet(Type updateType)
	{
		Assert.Equal("{}", Serialize(Activator.CreateInstance(updateType)!));
	}

	[Theory]
	[MemberData(nameof(UpdateTypes))]
	public void Serialize_WritesEveryField_WhenItIsSetToItsDefault(Type updateType)
	{
		object update = Activator.CreateInstance(updateType)!;

		PropertyInfo[] optionalProperties = updateType.GetProperties().Where(IsOptional).ToArray();

		foreach (PropertyInfo property in optionalProperties)
		{
			Type valueType = property.PropertyType.GetGenericArguments()[0];
			object? value  = valueType.IsValueType ? Activator.CreateInstance(valueType) : null;

			property.SetValue(update, Activator.CreateInstance(property.PropertyType, value));
		}

		using JsonDocument document = JsonDocument.Parse(Serialize(update));

		Assert.Equal(optionalProperties.Length, document.RootElement.EnumerateObject().Count());
	}

	private static bool IsOptional(PropertyInfo property)
	{
		return property.PropertyType.IsGenericType
			&& property.PropertyType.GetGenericTypeDefinition() == typeof(Optional<>);
	}

	private static string Serialize(object update)
	{
		return JsonSerializer.Serialize(update, update.GetType(), ShellyRpcJsonSerializerContext.Default);
	}
}
