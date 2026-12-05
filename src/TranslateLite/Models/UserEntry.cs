namespace TranslateLite.Models;

using System.Globalization;
using System.Text.Json;

public sealed record UserEntry(
    int Id,
    string Word,
    string Language,
    string? Phonetic,
    string Definition,
    string Translation,
    string? Example,
    string TagsJson,
    string? Note,
    string CreatedAt,
    string UpdatedAt)
{
    /// <summary>标签列的展示文本：把存储用的 JSON 数组还原成逗号分隔；损坏数据退化为空。</summary>
    public string TagsDisplay
    {
        get
        {
            try
            {
                var tags = JsonSerializer.Deserialize<string[]>(TagsJson);
                return tags is null ? "" : string.Join(", ", tags);
            }
            catch (JsonException)
            {
                return "";
            }
        }
    }

    /// <summary>更新时间列的展示文本：UTC ISO 时间转本地短格式；解析失败时原样显示。</summary>
    public string UpdatedAtDisplay =>
        DateTimeOffset.TryParse(UpdatedAt, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed)
            ? parsed.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.CurrentCulture)
            : UpdatedAt;
}
