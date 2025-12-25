using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace IOT_Project
{
    public sealed class ChessApiRequest
    {
        [JsonPropertyName("fen")]
        public string Fen { get; set; } = "";

        [JsonPropertyName("depth")]
        public int? Depth { get; set; }

        [JsonPropertyName("variants")]
        public int? Variants { get; set; }

        [JsonPropertyName("maxThinkingTime")]
        public int? MaxThinkingTime { get; set; }

        [JsonPropertyName("searchmoves")]
        public string? SearchMoves { get; set; }

        // If you ever want to correlate requests/responses:
        [JsonPropertyName("taskId")]
        public string? TaskId { get; set; }
    }
}
