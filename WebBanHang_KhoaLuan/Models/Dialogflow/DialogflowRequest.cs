using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebBanHang_KhoaLuan.Models.Dialogflow
{
    public class DialogflowRequest
    {
        [JsonPropertyName("responseId")]
        public string? ResponseId { get; set; }

        [JsonPropertyName("session")]
        public string? Session { get; set; }

        [JsonPropertyName("queryResult")]
        public QueryResult? QueryResult { get; set; }
    }

    public class QueryResult
    {
        [JsonPropertyName("queryText")]
        public string? QueryText { get; set; }

        // parameters: map key -> JsonElement để xử lý linh hoạt (string hoặc object)
        [JsonPropertyName("parameters")]
        public Dictionary<string, JsonElement>? Parameters { get; set; }

        [JsonPropertyName("intent")]
        public IntentInfo? Intent { get; set; }
    }

    public class IntentInfo
    {
        [JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }
    }
}
