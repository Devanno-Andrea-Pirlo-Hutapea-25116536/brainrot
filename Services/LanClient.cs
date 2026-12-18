using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Brainrot.Services
{
    // Error dari server lokal Brainrot. Code dipakai form untuk membedakan
    // keadaan (mis. nickname_exists, kicked, already_answered) tanpa
    // menebak-nebak dari teks pesan.
    public class LanException : Exception
    {
        public string Code { get; private set; }

        public LanException(string code, string message) : base(message)
        {
            Code = code ?? "error";
        }
    }

    // Client mode server lokal: player TIDAK membuka file database sama
    // sekali. Semua data (status quiz, soal tanpa kunci, skor) diminta ke
    // program Brainrot di PC host lewat TCP LAN, protokol JSON satu baris
    // per request/response, satu koneksi per request.
    //
    // Mode ditentukan dari field database di Pengaturan (SqliteDbPath):
    //   isi IP polos (boleh "ip:port")  -> mode server lokal (file ini)
    //   isi path file / UNC             -> mode SQLite lama (DatabaseService)
    public static class LanClient
    {
        public const int DefaultPort = 5055;

        private const int ConnectTimeoutMs = 2000;
        private const int ReadTimeoutMs = 3000;
        private const int MaxResponseBytes = 1024 * 1024;

        private static string _token;

        public static bool HasSession
        {
            get { return !string.IsNullOrEmpty(_token); }
        }

        public static void ClearSession()
        {
            _token = null;
        }

        // True bila field database berisi IP host, bukan path file.
        public static bool IsServerMode
        {
            get { return TryParseHost(AppSettings.Current.SqliteDbPath, out _, out _); }
        }

        // Menerima "192.168.18.111" atau "192.168.18.111:5055".
        // Path file (C:\..., \\host\share\...) dan teks lain ditolak,
        // supaya mode lama tidak berubah arti.
        public static bool TryParseHost(string text, out string host, out int port)
        {
            host = null;
            port = DefaultPort;
            if (string.IsNullOrWhiteSpace(text)) return false;
            string t = text.Trim();
            if (t.IndexOf('\\') >= 0 || t.IndexOf('/') >= 0 || t.IndexOf(' ') >= 0)
                return false;

            string ipPart = t;
            int colon = t.IndexOf(':');
            if (colon >= 0)
            {
                if (t.IndexOf(':', colon + 1) >= 0) return false;
                ipPart = t.Substring(0, colon);
                string portPart = t.Substring(colon + 1);
                if (!int.TryParse(portPart, out port) || port < 1 || port > 65535)
                    return false;
            }

            string[] octets = ipPart.Split('.');
            if (octets.Length != 4) return false;
            foreach (string octet in octets)
            {
                if (octet.Length == 0 || octet.Length > 3) return false;
                foreach (char c in octet)
                    if (!char.IsDigit(c)) return false;
                if (!int.TryParse(octet, out int v) || v > 255) return false;
            }
            if (!IPAddress.TryParse(ipPart, out IPAddress addr)) return false;
            host = addr.ToString();
            return true;
        }

        // Tes Koneksi dari Pengaturan: ping server di IP yang diketik,
        // tanpa mengubah pengaturan tersimpan.
        public static (bool Ok, string Message) Ping(string text)
        {
            if (!TryParseHost(text, out string host, out int port))
                return (false, "Alamat IP host tidak valid: '" + (text ?? "") + "'.\n" +
                    "Isi IP host saja, contoh 192.168.18.111 (boleh ditambah :port).");
            try
            {
                Send(host, port, new Dictionary<string, object> { { "op", "ping" } });
                return (true, "Koneksi BERHASIL — Mode Server Lokal.\n" +
                    "Server Brainrot di " + host + ":" + port + " menjawab.\n" +
                    "Player tidak membuka file database; soal dan skor diatur PC host.");
            }
            catch (LanException ex)
            {
                return (false, "Koneksi GAGAL — Mode Server Lokal (" + host + ":" + port + ").\n" +
                    ex.Message + "\nPeriksa: aplikasi Brainrot di PC host sudah login sebagai Host, " +
                    "IP benar, satu jaringan/hotspot yang sama, dan firewall host mengizinkan Brainrot (Private). " +
                    "Di PC host, profil jaringan hotspot harus Private (Settings > Network & internet > " +
                    "Wi-Fi > nama jaringan > Network profile type), atau izinkan Brainrot di Public lewat " +
                    "Windows Defender Firewall > Allow an app.");
            }
        }

        // Gabung lobby lewat server. Bila nickname sudah ada dan
        // confirmRejoin false, server melempar LanException
        // "nickname_exists" supaya form bisa bertanya dulu ke player,
        // sama seperti perilaku mode lama. Token lama player itu
        // dicabut server setiap join berhasil.
        public static (Quiz Quiz, Player Player) Join(string code, string nickname, bool confirmRejoin)
        {
            var root = Request(new Dictionary<string, object>
            {
                { "op", "join" },
                { "code", code ?? "" },
                { "nickname", nickname ?? "" },
                { "confirmRejoin", confirmRejoin }
            }, false);
            _token = GetString(root, "token");
            return (ParseQuiz(root.GetProperty("quiz")), ParsePlayer(root.GetProperty("player")));
        }

        // Pengganti dua query polling lama (GetQuizById + GetPlayerById).
        // Quiz null = quiz dihapus host; Player null (quiz ada) = kick.
        // Token tidak dikenal (server restart / join dari PC lain)
        // melempar LanException "token_invalid".
        public static (Quiz Quiz, Player Player, int QuestionCount) GetState()
        {
            var root = Request(new Dictionary<string, object> { { "op", "state" } }, true);
            Quiz quiz = ParseQuiz(root.GetProperty("quiz"));
            Player player = ParsePlayer(root.GetProperty("player"));
            int count = GetInt(root, "questionCount");
            return (quiz, player, count);
        }

        // Soal berikutnya yang belum dijawab, TANPA kunci dan penjelasan.
        // Server mencatat cap waktu saat soal ini pertama kali dikirim;
        // cap itulah yang dipakai menghitung responseMs saat submit,
        // bukan angka dari PC player. Question null = semua soal selesai.
        public static (Question Question, int Index, int Total, int AnsweredCount) GetNextQuestion()
        {
            var root = Request(new Dictionary<string, object> { { "op", "next" } }, true);
            Question q = ParseQuestion(root.GetProperty("question"));
            return (q, GetInt(root, "index"), GetInt(root, "total"), GetInt(root, "answeredCount"));
        }

        // Kirim jawaban. Skor/streak dihitung server; kunci dan
        // penjelasan baru dikembalikan di respons ini, sesudah menjawab.
        public static (AnswerResult Result, string Explanation, int ResponseMs) SubmitAnswer(
            int questionId, string selectedOption)
        {
            var root = Request(new Dictionary<string, object>
            {
                { "op", "submit" },
                { "questionId", questionId },
                { "selected", selectedOption ?? "" }
            }, true);
            var result = new AnswerResult
            {
                IsCorrect = GetBool(root, "isCorrect"),
                PointsEarned = GetInt(root, "pointsEarned"),
                CurrentStreak = GetInt(root, "currentStreak"),
                CorrectOption = GetString(root, "correctOption")
            };
            return (result, GetString(root, "explanation"), GetInt(root, "responseMs"));
        }

        public static List<LeaderboardRow> GetLeaderboard()
        {
            var root = Request(new Dictionary<string, object> { { "op", "leaderboard" } }, true);
            var rows = new List<LeaderboardRow>();
            if (root.TryGetProperty("rows", out JsonElement arr) && arr.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement el in arr.EnumerateArray())
                {
                    rows.Add(new LeaderboardRow
                    {
                        Nickname = GetString(el, "nickname"),
                        TotalScore = GetInt(el, "totalScore"),
                        BestStreak = GetInt(el, "bestStreak"),
                        AnsweredCount = GetInt(el, "answeredCount"),
                        CorrectCount = GetInt(el, "correctCount"),
                        AvgResponseMs = GetDouble(el, "avgResponseMs")
                    });
                }
            }
            return rows;
        }

        private static JsonElement Request(Dictionary<string, object> payload, bool withToken)
        {
            if (!TryParseHost(AppSettings.Current.SqliteDbPath, out string host, out int port))
                throw new LanException("not_server_mode",
                    "Pengaturan database bukan IP host. Isi IP host di Pengaturan terlebih dahulu.");
            if (withToken)
            {
                if (!HasSession)
                    throw new LanException("token_invalid",
                        "Sesi player tidak ada. Gabung ulang memakai kode lobby.");
                payload["token"] = _token;
            }
            return Send(host, port, payload);
        }

        private static JsonElement Send(string host, int port, Dictionary<string, object> payload)
        {
            string line = JsonSerializer.Serialize(payload);
            string responseLine;
            using (var client = new TcpClient())
            {
                try
                {
                    Task connect = client.ConnectAsync(host, port);
                    if (!connect.Wait(ConnectTimeoutMs))
                        throw new LanException("timeout",
                            "Server di " + host + " tidak menjawab dalam " +
                            (ConnectTimeoutMs / 1000) + " detik.");
                }
                catch (AggregateException ex)
                {
                    throw new LanException("connect_failed",
                        "Tidak bisa tersambung ke server Brainrot di " + host + ":" + port +
                        " (" + (ex.InnerException != null ? ex.InnerException.Message : ex.Message) + ").");
                }
                client.ReceiveTimeout = ReadTimeoutMs;
                client.SendTimeout = ReadTimeoutMs;
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(line + "\n");
                    try
                    {
                        stream.Write(bytes, 0, bytes.Length);
                        stream.Flush();
                        responseLine = ReadLineCapped(stream, MaxResponseBytes);
                    }
                    catch (IOException ex)
                    {
                        throw new LanException("io_error",
                            "Koneksi ke server host terputus: " + ex.Message);
                    }
                    catch (SocketException ex)
                    {
                        throw new LanException("io_error",
                            "Koneksi ke server host terputus: " + ex.Message);
                    }
                }
            }
            if (string.IsNullOrWhiteSpace(responseLine))
                throw new LanException("empty_response", "Server host tidak memberi jawaban.");
            JsonDocument doc;
            try
            {
                doc = JsonDocument.Parse(responseLine);
            }
            catch (JsonException)
            {
                throw new LanException("bad_response", "Jawaban server host tidak terbaca.");
            }
            JsonElement root = doc.RootElement.Clone();
            doc.Dispose();
            bool ok = root.ValueKind == JsonValueKind.Object
                      && root.TryGetProperty("ok", out JsonElement okEl)
                      && okEl.ValueKind == JsonValueKind.True;
            if (!ok)
            {
                string code = GetString(root, "code") ?? "error";
                string message = GetString(root, "message") ?? "Server host menolak permintaan.";
                throw new LanException(code, message);
            }
            return root;
        }

        private static string ReadLineCapped(NetworkStream stream, int maxBytes)
        {
            var buffer = new List<byte>();
            var one = new byte[1];
            while (buffer.Count <= maxBytes)
            {
                int n = stream.Read(one, 0, 1);
                if (n == 0) break;
                if (one[0] == (byte)'\n') break;
                buffer.Add(one[0]);
            }
            if (buffer.Count > maxBytes)
                throw new LanException("response_too_big", "Jawaban server host terlalu besar.");
            return Encoding.UTF8.GetString(buffer.ToArray()).TrimEnd('\r');
        }

        private static string GetString(JsonElement el, string name)
        {
            if (el.ValueKind == JsonValueKind.Object
                && el.TryGetProperty(name, out JsonElement v)
                && v.ValueKind == JsonValueKind.String)
                return v.GetString();
            return null;
        }

        private static int GetInt(JsonElement el, string name)
        {
            if (el.ValueKind == JsonValueKind.Object
                && el.TryGetProperty(name, out JsonElement v)
                && v.ValueKind == JsonValueKind.Number
                && v.TryGetInt32(out int n))
                return n;
            return 0;
        }

        private static double GetDouble(JsonElement el, string name)
        {
            if (el.ValueKind == JsonValueKind.Object
                && el.TryGetProperty(name, out JsonElement v)
                && v.ValueKind == JsonValueKind.Number
                && v.TryGetDouble(out double d))
                return d;
            return 0;
        }

        private static bool GetBool(JsonElement el, string name)
        {
            return el.ValueKind == JsonValueKind.Object
                   && el.TryGetProperty(name, out JsonElement v)
                   && v.ValueKind == JsonValueKind.True;
        }

        private static Quiz ParseQuiz(JsonElement el)
        {
            if (el.ValueKind != JsonValueKind.Object) return null;
            return new Quiz
            {
                QuizId = GetInt(el, "quizId"),
                Title = GetString(el, "title"),
                Status = GetString(el, "status"),
                LobbyCode = GetString(el, "lobbyCode"),
                CurrentQuestionOrder = GetInt(el, "currentQuestionOrder"),
                QuestionCount = GetInt(el, "questionCount")
            };
        }

        private static Player ParsePlayer(JsonElement el)
        {
            if (el.ValueKind != JsonValueKind.Object) return null;
            return new Player
            {
                PlayerId = GetInt(el, "playerId"),
                QuizId = GetInt(el, "quizId"),
                Nickname = GetString(el, "nickname"),
                TotalScore = GetInt(el, "totalScore"),
                BestStreak = GetInt(el, "bestStreak")
            };
        }

        private static Question ParseQuestion(JsonElement el)
        {
            if (el.ValueKind != JsonValueKind.Object) return null;
            // CorrectOption dan Explanation sengaja TIDAK dikirim server
            // sebelum menjawab; keduanya tetap null di sini.
            return new Question
            {
                QuestionId = GetInt(el, "questionId"),
                QuizId = GetInt(el, "quizId"),
                OrderNo = GetInt(el, "orderNo"),
                QuestionText = GetString(el, "questionText"),
                QuestionType = GetString(el, "questionType"),
                OptionA = GetString(el, "optionA"),
                OptionB = GetString(el, "optionB"),
                OptionC = GetString(el, "optionC"),
                OptionD = GetString(el, "optionD"),
                Difficulty = GetInt(el, "difficulty"),
                TimeLimitSec = GetInt(el, "timeLimitSec"),
                Points = GetInt(el, "points")
            };
        }
    }
}