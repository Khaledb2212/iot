using Chess;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.Json.Serialization;

namespace IOT_Project
{
    public partial class Form1 : Form
    {
        // --- CONFIG ---
        private const string ChessApiUrl = "https://chess-api.com/v1"; // engine API :contentReference[oaicite:2]{index=2}
        private const string EspBestMoveUrl = "http://192.168.150.85/bestmove"; // change to your ESP IP endpoint
        private const int EngineDepth = 12;

        // Starting position FEN:
        private const string StartFen = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

        private static readonly HttpClient _http = new HttpClient();

        // We keep the game state here (no Firebase, no local DB)
        private string _currentFen = StartFen;


        public Form1()
        {
            InitializeComponent();

            sendbtn.Text = "Send";
            sendbtn.Click += sendbtn_Click;

            OutPut_txt.ReadOnly = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private async void sendbtn_Click(object? sender, EventArgs e)
        {
            sendbtn.Enabled = false;

            try
            {
                OutPut_txt.Text = "";

                var playerMove = (input_txt.Text ?? "").Trim().ToLowerInvariant();

                if (!IsUciLikeMove(playerMove))
                {
                    MessageBox.Show(
                        "Move must be LAN/UCI like: e2e4, g1f3, b7b8q (promotion).",
                        "Invalid move",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // 1) Load board from current FEN and apply PLAYER move
                var board = ChessBoard.LoadFromFen(_currentFen); // :contentReference[oaicite:3]{index=3}
                ApplyUciMove(board, playerMove);                        // SAN/LAN supported :contentReference[oaicite:4]{index=4}

                // Update fen after player move
                _currentFen = GetFenFromBoard(board);

                // 2) Call chess-api.com with FEN to get BEST MOVE :contentReference[oaicite:5]{index=5}
                var req = new ChessApiRequest
                {
                    Fen = _currentFen,
                    Depth = EngineDepth,
                };

                var engineResp = await PostJson<ChessApiRequest, ChessApiResponse>(ChessApiUrl, req);

                var bestMove = (engineResp?.Move ?? engineResp?.Lan ?? "").Trim().ToLowerInvariant();
                if (string.IsNullOrWhiteSpace(bestMove))
                    throw new InvalidOperationException("Engine response did not contain 'move'/'lan'.");

                // 3) Apply ENGINE move locally so your game state continues
                ApplyUciMove(board, bestMove);
                _currentFen = GetFenFromBoard(board);

                textBox1.Text = _currentFen;

                // 4) Show best move in the UI
                OutPut_txt.Text = bestMove;

                // 5) Send best move to ESP as JSON: { "bestMove": "..." }
                // (If ESP is not ready yet, you can comment this block out.)
                var espReq = new EspBestMoveRequest { BestMove = bestMove };
                await PostJson<EspBestMoveRequest, object>(EspBestMoveUrl, espReq);

                

                input_txt.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                sendbtn.Enabled = true;
            }
        }

        // ---- helpers ----

        private static bool IsUciLikeMove(string s)
        {
            // e2e4, g1f3, b7b8q
            return Regex.IsMatch(s, "^[a-h][1-8][a-h][1-8][qrbn]?$");
        }

        private static async Task<TResponse> PostJson<TRequest, TResponse>(string url, TRequest payload)
        {
            using var resp = await _http.PostAsJsonAsync(url, payload);
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
                throw new HttpRequestException($"POST {url} failed: {(int)resp.StatusCode} {resp.ReasonPhrase}\n{body}");

            var parsed = JsonSerializer.Deserialize<TResponse>(body, _jsonOpts);
            if (parsed == null)
                throw new InvalidOperationException($"Could not parse JSON from {url}.\nRaw response:\n{body}");

            return parsed;
        }
        private static string GetFenFromBoard(ChessBoard board)
        {
            // Gera.Chess supports FEN “vice versa” and loading from FEN. :contentReference[oaicite:6]{index=6}
            // Different versions name the method differently; we use reflection so your build won’t break.
            var t = board.GetType();

            // Common method names
            foreach (var name in new[] { "ToFen", "ToFEN", "GetFen", "GetFEN" })
            {
                var m = t.GetMethod(name, Type.EmptyTypes);
                if (m != null && m.ReturnType == typeof(string))
                {
                    var v = (string?)m.Invoke(board, null);
                    if (!string.IsNullOrWhiteSpace(v)) return v!;
                }
            }

            // Common property names
            foreach (var name in new[] { "Fen", "FEN" })
            {
                var p = t.GetProperty(name);
                if (p != null && p.PropertyType == typeof(string))
                {
                    var v = (string?)p.GetValue(board);
                    if (!string.IsNullOrWhiteSpace(v)) return v!;
                }
            }

            throw new InvalidOperationException(
                "Could not extract FEN from ChessBoard. " +
                "Check if your Gera.Chess version exposes ToFen()/Fen property."
            );
        }
        private static readonly JsonSerializerOptions _jsonOpts = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private static void ApplyUciMove(ChessBoard board, string uci)
        {
            uci = (uci ?? "").Trim().ToLowerInvariant();
            if (uci.Length < 4) throw new ArgumentException($"Invalid UCI: {uci}");

            var from = uci.Substring(0, 2);
            var to = uci.Substring(2, 2);

            // Gera.Chess way:
            board.Move(new Move(from, to)); // example in their README: board.Move(new Move("b1","c3"))
        }
    }
}
