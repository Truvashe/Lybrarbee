using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using document;

public class DocumentConverter : JsonConverter<document_abs>
{
    public override document_abs Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using (var jsonDoc = JsonDocument.ParseValue(ref reader))
        {
            var jsonObject = jsonDoc.RootElement;
            if (!jsonObject.TryGetProperty("Type", out JsonElement typeElement))
                throw new JsonException("Missing Type property");

            string type = typeElement.GetString() ?? throw new JsonException("Type property is null");

            //the nulle option is fixed dont worry
            return type switch
            {
                "Livre" => JsonSerializer.Deserialize<Livre>(jsonObject.GetRawText(), options),
                "Magazine" => JsonSerializer.Deserialize<Magazine>(jsonObject.GetRawText(), options),
                "DocumentPDF" => JsonSerializer.Deserialize<DocumentPDF>(jsonObject.GetRawText(), options),
                _ => throw new NotSupportedException($"Type {type} is not supported")
            };
        }
    }

    public override void Write(Utf8JsonWriter writer, document_abs value, JsonSerializerOptions options)
    {
        var type = value.GetType().Name;
        var json = JsonSerializer.Serialize(value, value.GetType(), options);

        using (JsonDocument doc = JsonDocument.Parse(json))
        {
            writer.WriteStartObject();
            writer.WriteString("Type", type);
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                prop.WriteTo(writer);
            }
            writer.WriteEndObject();
        }
    }
}
