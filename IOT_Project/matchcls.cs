using Chess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace IOT_Project
{
    public class matchcls
    {
        // Current position you want to analyze
        public string FEN { get; set; } = "";

        // If you want to send a move-list text instead of FEN 
        public string? inputText { get; set; }

        // Your app-level info
        public string? inputMove { get; set; }
        public string? lastMove { get; set; }

        // Engine options (optional)
        public int? variants { get; set; }
        public int? depth { get; set; }
        public int? maxThinkingTime { get; set; }
        public string? searchmoves { get; set; }

        /// <summary>
        /// Build the exact request object that matches chess-api.com JSON.
        /// Use FEN mode by default; use Input mode if inputText is set.
        /// </summary>
        public ChessApiRequest ToChessApiRequest()
        {
            // Basic choice: send fen OR input (not both)
            bool hasFen = !string.IsNullOrWhiteSpace(FEN);
            bool hasInput = !string.IsNullOrWhiteSpace(inputText);

            if (!hasFen && !hasInput)
                throw new InvalidOperationException("Provide either FEN or inputText before calling the API.");

            if (hasFen && hasInput)
                throw new InvalidOperationException("Provide only one: FEN or inputText (not both).");

            //API limits 
            int? v = variants.HasValue ? Math.Clamp(variants.Value, 1, 5) : null;
            int? d = depth.HasValue ? Math.Clamp(depth.Value, 1, 18) : null;
            int? t = maxThinkingTime.HasValue ? Math.Clamp(maxThinkingTime.Value, 1, 100) : null;

            return new ChessApiRequest
            {
                Fen = hasFen ? FEN : null,
                //Input = hasInput ? inputText : null,
                Variants = v,
                Depth = d,
                MaxThinkingTime = t,
                SearchMoves = string.IsNullOrWhiteSpace(searchmoves) ? null : searchmoves
            };
        }
    }
}
