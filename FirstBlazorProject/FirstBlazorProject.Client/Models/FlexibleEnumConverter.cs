using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class FlexibleEnumConverter<T> : JsonConverter<T> where T : struct, Enum
{
    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out int intVal))
        {
            // Convert number to enum
            return (T)Enum.ToObject(typeof(T), intVal);
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            var strVal = reader.GetString();
            if (Enum.TryParse<T>(strVal, out var result))
                return result;
        }

        throw new JsonException($"Unable to convert value to {typeof(T)}");
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        // Serialize enum as string for frontend
        writer.WriteStringValue(value.ToString());
    }
}
