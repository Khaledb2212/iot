using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;


namespace IOT_Project
{
    public sealed class ChessApiResponse
    {
        [JsonPropertyName("text")] public string? Text { get; set; }
        [JsonPropertyName("eval")] public double? Eval { get; set; }

        // Best move (LAN/UCI like "b7b8q")
        [JsonPropertyName("move")] public string? Move { get; set; }
        [JsonPropertyName("lan")] public string? Lan { get; set; }
        [JsonPropertyName("san")] public string? San { get; set; }

        // Some APIs echo current fen; don’t depend on it to advance the game.
        [JsonPropertyName("fen")] public string? Fen { get; set; }

        [JsonPropertyName("depth")] public int? Depth { get; set; }
        [JsonPropertyName("winChance")] public double? WinChance { get; set; }
        [JsonPropertyName("mate")] public int? Mate { get; set; }

        [JsonPropertyName("from")] public string? From { get; set; }
        [JsonPropertyName("to")] public string? To { get; set; }

        [JsonPropertyName("taskId")] public string? TaskId { get; set; }
        [JsonPropertyName("type")] public string? Type { get; set; }
    }
}
