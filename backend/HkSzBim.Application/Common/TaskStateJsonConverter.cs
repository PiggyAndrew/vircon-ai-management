using System.Text.Json;
using System.Text.Json.Serialization;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.Common;

public class TaskStateJsonConverter : JsonConverter<TaskState>
{
    public override TaskState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var s = reader.GetString();
            if (int.TryParse(s, out var n) && Enum.IsDefined(typeof(TaskState), n))
                return (TaskState)n;
            if (Enum.TryParse<TaskState>(s, ignoreCase: true, out var parsed))
                return parsed;
            throw new JsonException($"无法解析 TaskState：{s}");
        }

        if (reader.TokenType == JsonTokenType.Number)
            return (TaskState)reader.GetInt32();

        throw new JsonException("TaskState 必须是数字或状态名");
    }

    public override void Write(Utf8JsonWriter writer, TaskState value, JsonSerializerOptions options) =>
        writer.WriteNumberValue((int)value);
}