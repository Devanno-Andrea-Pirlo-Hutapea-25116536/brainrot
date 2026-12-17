using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Security.Cryptography;

namespace Brainrot.Services
{
    public class AiService
    {
        private readonly AppSettings _settings;
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        public AiService() : this(AppSettings.Current) { }
        public AiService(AppSettings settings)
        {
            _settings = settings;
        }
        private string ChatUrl
        {
            get { return (_settings.AiBaseUrl ?? "").TrimEnd('/') + "/chat/completions"; }
        }
        public async Task<(bool Success, string Message)> TestConnectionAsync()
        {
            try
            {
                var body = new
                {
                    model = _settings.AiModel,
                    messages = new[]
                    {
                        new { role = "user", content = "Balas hanya dengan kata: OK" }
                    },
                    max_tokens = 5
                };
                using (var req = BuildRequest(body))
                using (var resp = await _http.SendAsync(req))
                {
                    string text = await resp.Content.ReadAsStringAsync();
                    if (resp.IsSuccessStatusCode)
                        return (true, "Koneksi AI BERHASIL (HTTP " + (int)resp.StatusCode + ") ke " + ChatUrl + " model '" + _settings.AiModel + "'.");
                    string snippet = text.Length > 300 ? text.Substring(0, 300) : text;
                    return (false, "Server menjawab HTTP " + (int)resp.StatusCode + ": " + snippet);
                }
            }
            catch (TaskCanceledException)
            {
                return (false, "Koneksi AI TIMEOUT: server tidak selesai menjawab dalam 60 detik. Servernya mungkin hidup tapi modelnya lambat, coba lagi.");
            }
            catch (Exception ex)
            {
                return (false, "Koneksi AI GAGAL: " + ex.Message);
            }
        }

        private HttpRequestMessage BuildRequest(object body)
        {
            var req = new HttpRequestMessage(HttpMethod.Post, ChatUrl);
            req.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            if (!string.IsNullOrWhiteSpace(_settings.AiApiKey))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.AiApiKey);
            return req;
        }

        public async Task<AiGenerateResult> GenerateQuestionsAsync(string materialText, int count, int difficulty)
        {
            try
            {
                var online = await GenerateOnlineAsync(materialText, count, difficulty);
                if (online.Count > 0)
                {
                    return new AiGenerateResult
                    {
                        Questions = online,
                        UsedOnline = true,
                        Message = "Berhasil membuat " + online.Count + " soal dengan AI online (" + _settings.AiModel + ")."
                    };
                }
                throw new Exception("AI tidak mengembalikan soal yang valid.");
            }
            catch (Exception ex)
            {
                var offline = OfflineGenerate(materialText, count);
                return new AiGenerateResult
                {
                    Questions = offline,
                    UsedOnline = false,
                    Message = (ex is TaskCanceledException
                    ? "AI online terlalu lambat: server tidak selesai menjawab dalam 60 detik, jadi soal dibuat offline. Coba lagi, atau kurangi jumlah soal."
                    : "AI online tidak terjangkau: " + DescribeOnlineFailure(ex) + ".") +
                    " Digunakan generator OFFLINE: " + offline.Count +
                    " soal dibuat dari kalimat materi. Periksa & edit soal sebelum dipakai."
                };
            }
        }

        private string DescribeOnlineFailure(Exception ex)
        {
            if (ex is HttpRequestException)
                return "koneksi ke server AI (" + ChatUrl + ") gagal - " + ex.Message;
            if (ex is TaskCanceledException)
                return "server AI tidak merespons sampai batas waktu habis";
            string msg = ex.Message ?? "";
            if (msg.StartsWith("HTTP ", StringComparison.Ordinal))
                return "server AI menjawab " + msg +
                    " - periksa API key & nama model di Pengaturan (kesalahan 503 dari bridge lokal biasanya berarti API key belum dipasang)";
            return msg;
        }

        private async Task<List<GeneratedQuestion>> GenerateOnlineAsync(string materialText, int count, int difficulty)
        {
            string material = materialText ?? "";
            if (material.Length > 6000) material = material.Substring(0, 6000);
            string diffText = difficulty <= 0 ? "campuran (mudah, sedang, sulit)" : "level " + difficulty + "(1=mudah, 2=sedang, 3=sulit)";
            string systemPrompt = 
                "Kamu adalah asisten dosen yang membuat soal quiz pilihan ganda berkualitas dari materi pembelajaran, " +
                "untuk topik/mata pelajaran apa pun.";
            string userPrompt =
                "Buat tepat " + count + " soal dari materi di bawah ini. Tingkat kesulitan: " + diffText + ".\n" +
                "Aturan WAJIB:\n" +
                "- Keluarkan HANYA JSON array murni tanpa teks pembuka/penutup, tanpa blok kode markdown.\n" +
                "- Setiap elemen adalah objek dengan field: questionText (string), questionType (\"MultipleChoice\" atau \"FillBlank\"), " +
                "optionA, OptionB, optionC, optionD (string), correctOption (\"A\"/\"B\"/\"C\"/\"D\"), " +
                "explanation (string, penjelasan singkat jawaban benar), difficulty (angka 1-3).\n" +
                "- Semua soal berbahasa Indonesia, punya tepat 4 opsi, hanya satu jawaban benar, pengecoh harus masuk akal.\n" +
                "- Untuk FillBlank, tulis soal dengan bagian kosong ditandai _____.\n\n" +
                "MATERI:\n" + material;

            var body = new
            {
                model = _settings.AiModel,
                messages = new[]
                {
                    new {role = "system", content = systemPrompt},
                    new {role = "user", content = userPrompt}
                },
                temperature = 0.7
            };
            using (var req = BuildRequest(body))
            using (var resp = await _http.SendAsync(req))
            {
                string text = await resp.Content.ReadAsStringAsync();
                if (!resp.IsSuccessStatusCode)
                {
                    string snippet = (text ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
                    if (snippet.Length > 160) snippet = snippet.Substring(0, 160);
                    throw new Exception("HTTP " + (int)resp.StatusCode +
                        (snippet.Length > 0 ? " - " + snippet : ""));
                }
                using (var doc = JsonDocument.Parse(text))
                {
                    var root = doc.RootElement;
                    string content = root.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
                    int start = content.IndexOf('[');
                    int end = content.LastIndexOf(']');
                    if (start < 0 || end <= start) throw new Exception("Format jawaban AI tidak mengandung JSON array.");
                    string json = RepairJsonControlChars(content.Substring(start, end - start + 1));
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var list = JsonSerializer.Deserialize<List<GeneratedQuestion>>(json, options);
                    var clean = new List<GeneratedQuestion>();
                    var seenQuestions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    foreach (var g in list ?? new List<GeneratedQuestion>())
                    {
                        if (clean.Count >= count) break;
                        if (string.IsNullOrWhiteSpace(g.QuestionText)) continue;
                        if (string.IsNullOrWhiteSpace(g.OptionA) || string.IsNullOrWhiteSpace(g.OptionB) ||
                            string.IsNullOrWhiteSpace(g.OptionC) || string.IsNullOrWhiteSpace(g.OptionD)) continue;

                        g.QuestionText = g.QuestionText.Trim();
                        g.OptionA = g.OptionA.Trim();
                        g.OptionB = g.OptionB.Trim();
                        g.OptionC = g.OptionC.Trim();
                        g.OptionD = g.OptionD.Trim();
                        g.Explanation = string.IsNullOrWhiteSpace(g.Explanation)
                            ? null
                            : g.Explanation.Trim();

                        var distinctOptions = new HashSet<string>(
                            new[] { g.OptionA, g.OptionB, g.OptionC, g.OptionD },
                            StringComparer.OrdinalIgnoreCase);
                        if (distinctOptions.Count != 4) continue;
                        if (!seenQuestions.Add(g.QuestionText)) continue;

                        g.CorrectOption = (g.CorrectOption ?? "").Trim().ToUpperInvariant();
                        if (g.CorrectOption != "A" && g.CorrectOption != "B" &&
                            g.CorrectOption != "C" && g.CorrectOption != "D")
                            continue;

                        if (g.QuestionType != "FillBlank") g.QuestionType = "MultipleChoice";
                        if (g.Difficulty < 1 || g.Difficulty > 3)
                            g.Difficulty = difficulty <= 0 ? 1 : difficulty;
                        clean.Add(g);
                    }
                    return clean;
                }
            }
        }

        private static string RepairJsonControlChars(string json)
        {
            var sb = new System.Text.StringBuilder(json.Length);
            bool inString = false;
            bool escaped = false;

            foreach (char c in json)
            {
                if (inString && c < 0x20)
                {
                    if (c == '\n') sb.Append("\\n");
                    else if (c == '\r') sb.Append("\\r");
                    else if (c == '\t') sb.Append("\\t");
                    else sb.Append(' ');
                    escaped = false;
                    continue;
                }

                sb.Append(c);
                if (escaped)
                {
                    escaped = false;
                }
                else if (c == '\\' && inString)
                {
                    escaped = true;
                }
                else if (c == '"')
                {
                    inString = !inString;
                }
            }
            return sb.ToString();
        }

        public static List<GeneratedQuestion> OfflineGenerate(string materialText, int count)
        {
            var result = new List<GeneratedQuestion>();
            if (string.IsNullOrWhiteSpace(materialText)) return result;
            var rng = new Random();

            var sentences = Regex.Split(materialText.Replace("\r", " ").Replace("\n", " "), @"(?<=[.!?])\s+")
                .Select(s => s.Trim())
                .Where(s => s.Length >= 40)
                .Distinct()
                .ToList();

            var longWords = new List<string>();
            foreach (Match m in Regex.Matches(materialText, @"\b[A-Za-zÀ-ÿ]{7,}\b"))
            {
                string w = m.Value;
                if (!longWords.Contains(w, StringComparer.OrdinalIgnoreCase)) longWords.Add(w);
            }

            foreach (string sentence in sentences)
            {
                if (result.Count >= count) break;
                var candidates = Regex.Matches(sentence, @"\b[A-Za-zÀ-ÿ]{7,}\b")
                    .Select(m => m.Value)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
                if (candidates.Count == 0) continue;
                string answer = candidates[rng.Next(candidates.Count)];

                var distractors = longWords
                    .Where(w => !string.Equals(w, answer, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(x => rng.Next())
                    .Take(3)
                    .ToList();
                if (distractors.Count < 3) continue;
                while (distractors.Count > 3) distractors.RemoveAt(3);

                var options = new List<string>(distractors) { answer };
                options = options.OrderBy(x => rng.Next()).ToList();
                int correctIdx = options.IndexOf(answer);
                string questionText = Regex.Replace(sentence, @"\b" + Regex.Escape(answer) + @"\b", "_____", RegexOptions.IgnoreCase);
                if (!questionText.Contains("_____")) continue;

                result.Add(new GeneratedQuestion
                {
                    QuestionText = "Lengkapi kalimat berikut dari materi: " + questionText,
                    QuestionType = "FillBlank",
                    OptionA = options[0], OptionB = options[1], OptionC = options[2], OptionD = options[3],
                    CorrectOption = new[] { "A", "B", "C", "D" }[correctIdx],
                    Explanation = "Jawaban dari materi: \"" + sentence + "\"",
                    Difficulty = 1
                });
            }


            return result;
        }

       
    }
}
