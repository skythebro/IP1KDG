using System.Text.Json;
using System.Text.Json.Serialization;
using Domain.Flows.FlowComponents;

namespace DAL.EF;

public class FlowNodeJsonConverter : JsonConverter<FlowNode>
{
    public override FlowNode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using (JsonDocument doc = JsonDocument.ParseValue(ref reader))
        {
            // Determine the type of FlowNode subclass based on the JSON data structure
            JsonElement root = doc.RootElement;
            string typeName = root.GetProperty("NodeType").GetString();

            // Deserialize JSON data into the appropriate subclass
            return typeName switch
            {
                "Question" => JsonSerializer.Deserialize<Question>(root.GetRawText(), options),
                "Information" => JsonSerializer.Deserialize<Information>(root.GetRawText(), options),
                _ => throw new JsonException($"Unsupported NodeType: {typeName}")
            };
        }
    }

    public override void Write(Utf8JsonWriter writer, FlowNode node, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, node, node.GetType(), options);
    }
}