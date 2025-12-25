using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace IOT_Project
{
    public sealed class EspBestMoveRequest
    {
        [JsonPropertyName("bestMove")]
        public string BestMove { get; set; } = "";
    }
}
