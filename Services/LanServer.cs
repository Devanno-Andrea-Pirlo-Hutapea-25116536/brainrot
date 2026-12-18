using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Brainrot.Services
{
    // Server lokal Brainrot, tertanam di aplikasi Host.
    //
    // Kenapa ada: mode lama membagikan file SQLite lewat folder share,
    // jadi player yang bisa membuka folder itu bisa membaca kunci
    // jawaban (CorrectOption), mengubah skor, atau menghapus data
    // langsung dari file database. Dengan server ini folder share
    // dimatikan, database hanya dibuka PC host (path lokal, jurnal
    // WAL), dan player hanya bicara JSON satu baris per request lewat
    // TCP port 5055:
    //   ping        -> cek server hidup (Tes Koneksi player)
    //   join        -> kode lobby + nickname, dibalas token acak
    //   state       -> status quiz + data player sendiri (polling)
    //   next        -> soal berikutnya TANPA kunci/penjelasan;
    //                  server mencatat cap waktu soal disajikan
    //   submit      -> jawaban; skor/streak dihitung server dari cap
    //                  waktu sajian, kunci+penjelasan baru dibalas
    //   leaderboard -> papan skor quiz player itu
    //
    // Keamanan:
    //   - Token 32 byte acak kriptografis per join, hanya di memori
    //     server. playerId/quizId selalu diturunkan dari token;
    //     id kiriman client diabaikan.
    //   - Join ulang nickname yang sama mencabut token lama.
    //   - Submit hanya diterima untuk soal berjalan player itu
    //     (belum dijawab, urutan acak sama seperti aplikasi player),
    //     sesi harus Live, responseMs dari cap waktu server.
    //   - Baris request dibatasi 64 KB, ada timeout baca/tulis, dan
    //     tebakan kode lobby dibatasi per alamat IP. Request rusak
    //     tidak menjatuhkan server.
    public static class LanServer
    {
        private const int MaxRequestBytes = 64 * 1024;
        private const int IoTimeoutMs = 5000;
        private const int JoinFailLimitPerMinute = 10;

        private class Session
        {
            public int PlayerId;
            public int QuizId;
        }

        private static readonly object _lock = new object();
        private static readonly object _gameLock = new object();
        private static readonly Dictionary<string, Session> _sessions =
            new Dictionary<string, Session>();
        // Cap waktu soal pertama disajikan, kunci "playerId:questionId".
        // Sengaja tidak dibersihkan saat Stop/Start dalam satu jalan
        // aplikasi, supaya join ulang tidak mereset timer soal.
        private static readonly Dictionary<string, DateTime> _servedAt =
            new Dictionary<string, DateTime>();
        private static readonly Dictionary<string, List<DateTime>> _joinFails =
            new Dictionary<string, List<DateTime>>();

        private static TcpListener _listener;
        private static Thread _acceptThread;
        private static volatile bool _running;

        public static bool IsRunning
        {
            get { return _running; }
        }

        public static int Port
        {
            get { return LanClient.DefaultPort; }
        }

        // Menyalakan server. Mengembalikan null bila berhasil, atau
        // pesan error untuk ditampilkan ke host.
        public static string Start()
        {
            lock (_lock)
            {
                if (_running) return null;
                if (LanClient.IsServerMode)
                    return "Field database berisi IP host (mode player), jadi server lokal " +
                           "tidak dinyalakan. Di PC host isi path file database lokal, " +
                           "contoh C:\\ProgramData\\Brainrot\\Brainrot.db.";
                try
                {
                    DatabaseService.Initialize();
                }
                catch (Exception ex)
                {
                    ErrorLog.Write("LanServer.Start.Initialize", ex);
                    if (DatabaseService.IsNetworkMode)
                        return "Path database host masih UNC (mode folder share lama) dan " +
                               "folder share itu tidak bisa dibuka. Untuk server lokal isi " +
                               "path lokal C:\\ProgramData\\Brainrot\\Brainrot.db di Pengaturan " +
                               "PC host, lalu logout dan login lagi. Jangan menghidupkan lagi " +
                               "folder share. Server lokal tidak dinyalakan.";
                    return "Database host belum bisa dibuka (" + ex.Message + "), " +
                           "server lokal tidak dinyalakan.";
                }
                try
                {
                    _listener = new TcpListener(IPAddress.Any, Port);
                    _listener.Start();
                }
                catch (Exception ex)
                {
                    ErrorLog.Write("LanServer.Start.Listen", ex);
                    _listener = null;
                    return "Server lokal gagal membuka port " + Port + " (" + ex.Message + "). " +
                           "Player belum bisa gabung memakai IP host; periksa firewall Windows " +
                           "dan pastikan tidak ada aplikasi Brainrot lain yang jalan.";
                }
                _running = true;
                _acceptThread = new Thread(AcceptLoop)
                {
                    IsBackground = true,
                    Name = "BrainrotLanServer"
                };
                _acceptThread.Start();
                if (DatabaseService.IsNetworkMode)
                    return "Peringatan: path database host masih UNC (mode folder share lama). " +
                           "Server lokal tetap dinyalakan, tetapi data player masih diproses " +
                           "lewat folder share. Untuk server lokal yang benar, isi path lokal " +
                           "C:\\ProgramData\\Brainrot\\Brainrot.db di Pengaturan PC host, " +
                           "lalu logout dan login lagi.";
                return null;
            }
        }

        public static void Stop()
        {
            lock (_lock)
            {
                _running = false;
                try { _listener?.Stop(); } catch { }
                _listener = null;
                _sessions.Clear();
            }
        }

        // Alamat IPv4 PC ini yang masuk akal dibagikan ke player,
        // alamat privat (hotspot/LAN rumah) di depan.
        public static List<string> LocalIpAddresses()
        {
            var result = new List<string>();
            try
            {
                foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (nic.OperationalStatus != OperationalStatus.Up) continue;
                    if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    foreach (UnicastIPAddressInformation addr in nic.GetIPProperties().UnicastAddresses)
                    {
                        if (addr.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                        string ip = addr.Address.ToString();
                        if (ip.StartsWith("169.254.")) continue;
                        if (!result.Contains(ip)) result.Add(ip);
                    }
                }
            }
            catch (Exception ex) { ErrorLog.Write("LanServer.LocalIpAddresses", ex); }
            result.Sort((a, b) => PrivateRank(a).CompareTo(PrivateRank(b)));
            return result;
        }

        private static int PrivateRank(string ip)
        {
            if (ip.StartsWith("192.168.")) return 0;
            if (ip.StartsWith("10.")) return 1;
            string[] parts = ip.Split('.');
            if (parts.Length == 4 && parts[0] == "172"
                && int.TryParse(parts[1], out int second) && second >= 16 && second <= 31)
                return 2;
            return 3;
        }

        private static void AcceptLoop()
        {
            while (_running)
            {
                TcpClient client;
                try
                {
                    client = _listener.AcceptTcpClient();
                }
                catch
                {
                    // Listener ditutup Stop() atau error sesaat;
                    // keluar hanya bila memang diminta berhenti.
                    if (!_running) return;
                    Thread.Sleep(100);
                    continue;
                }
                ThreadPool.QueueUserWorkItem(_ => HandleClient(client));
            }
        }

        private static void HandleClient(TcpClient client)
        {
            string remoteIp = "";
            try
            {
                if (client.Client.RemoteEndPoint is IPEndPoint ep)
                    remoteIp = ep.Address.ToString();
                client.ReceiveTimeout = IoTimeoutMs;
                client.SendTimeout = IoTimeoutMs;
                using (client)
                using (NetworkStream stream = client.GetStream())
                {
                    string line = ReadLineCapped(stream, MaxRequestBytes, out bool tooBig);
                    Dictionary<string, object> response;
                    if (tooBig)
                    {
                        response = Error("request_too_big", "Permintaan terlalu besar.");
                    }
                    else if (string.IsNullOrWhiteSpace(line))
                    {
                        return;
                    }
                    else
                    {
                        response = Dispatch(line, remoteIp);
                    }
                    byte[] bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(response) + "\n");
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush();
                }
            }
            catch
            {
                // Koneksi putus/timeout dari sisi player bukan error
                // server; abaikan supaya server tetap jalan.
            }
        }

        private static string ReadLineCapped(NetworkStream stream, int maxBytes, out bool tooBig)
        {
            tooBig = false;
            var buffer = new List<byte>();
            var chunk = new byte[4096];
            while (true)
            {
                int n = stream.Read(chunk, 0, chunk.Length);
                if (n == 0) break;
                for (int i = 0; i < n; i++)
                {
                    if (chunk[i] == (byte)'\n')
                        return Encoding.UTF8.GetString(buffer.ToArray()).TrimEnd('\r');
                    buffer.Add(chunk[i]);
                    if (buffer.Count > maxBytes)
                    {
                        tooBig = true;
                        return null;
                    }
                }
            }
            return Encoding.UTF8.GetString(buffer.ToArray()).TrimEnd('\r');
        }

        private static Dictionary<string, object> Dispatch(string line, string remoteIp)
        {
            JsonDocument doc;
            try
            {
                doc = JsonDocument.Parse(line);
            }
            catch (JsonException)
            {
                return Error("bad_json", "Permintaan tidak terbaca.");
            }
            using (doc)
            {
                JsonElement root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object)
                    return Error("bad_json", "Permintaan tidak terbaca.");
                string op = GetString(root, "op") ?? "";
                try
                {
                    switch (op)
                    {
                        case "ping":
                            return Ok(new Dictionary<string, object>
                            {
                                { "app", "Brainrot" },
                                { "version", 1 }
                            });
                        case "join":
                            return HandleJoin(root, remoteIp);
                        case "state":
                            return HandleState(root);
                        case "next":
                            return HandleNext(root);
                        case "submit":
                            return HandleSubmit(root);
                        case "leaderboard":
                            return HandleLeaderboard(root);
                        default:
                            return Error("unknown_op", "Permintaan tidak dikenal.");
                    }
                }
                catch (Exception ex)
                {
                    ErrorLog.Write("LanServer." + op, ex);
                    return Error("server_error", "Server host mengalami kesalahan: " + ex.Message);
                }
            }
        }

        private static Dictionary<string, object> HandleJoin(JsonElement root, string remoteIp)
        {
            if (JoinRateLimited(remoteIp))
                return Error("too_many_attempts",
                    "Terlalu banyak percobaan gabung dari alamat ini. Tunggu sebentar lalu coba lagi.");

            string code = (GetString(root, "code") ?? "").Trim().ToUpperInvariant();
            string nickname = (GetString(root, "nickname") ?? "").Trim();
            bool confirmRejoin = GetBool(root, "confirmRejoin");
            if (code.Length == 0 || code.Length > 16)
                return Error("invalid", "Kode lobby tidak valid.");
            if (nickname.Length == 0 || nickname.Length > 30)
                return Error("invalid", "Nickname wajib diisi, maksimal 30 karakter.");

            Quiz quiz = DatabaseService.GetQuizByLobbyCode(code);
            if (quiz == null)
            {
                RecordJoinFail(remoteIp);
                return Error("code_not_found",
                    "Kode lobby tidak ditemukan. Periksa lagi kode dari host.");
            }
            if (quiz.Status == "Draft")
                return Error("lobby_not_open", "Quiz ditemukan, tapi lobby-nya belum dibuka host.");
            if (quiz.Status == "Finished")
                return Error("finished", "Quiz ini sudah selesai.");

            Player player = DatabaseService.GetPlayerByNickname(quiz.QuizId, nickname);
            if (player != null && !confirmRejoin)
                return Error("nickname_exists",
                    "Nickname '" + player.Nickname + "' sudah ada di quiz ini.");
            if (player == null)
            {
                try
                {
                    player = DatabaseService.JoinPlayer(quiz.QuizId, nickname);
                }
                catch (InvalidOperationException ex)
                {
                    return Error("nickname_exists", ex.Message);
                }
            }

            string token = NewToken();
            lock (_lock)
            {
                // Token lama player ini dicabut: satu player, satu sesi.
                var stale = _sessions
                    .Where(kv => kv.Value.PlayerId == player.PlayerId)
                    .Select(kv => kv.Key).ToList();
                foreach (string key in stale) _sessions.Remove(key);
                _sessions[token] = new Session { PlayerId = player.PlayerId, QuizId = quiz.QuizId };
            }
            return Ok(new Dictionary<string, object>
            {
                { "token", token },
                { "quiz", QuizDto(quiz) },
                { "player", PlayerDto(player) }
            });
        }

        private static Dictionary<string, object> HandleState(JsonElement root)
        {
            Session session = Authenticate(root);
            if (session == null)
                return Error("token_invalid",
                    "Sesi player tidak dikenal server. Gabung ulang memakai kode lobby.");
            Quiz quiz = DatabaseService.GetQuizById(session.QuizId);
            if (quiz == null)
            {
                return Ok(new Dictionary<string, object>
                {
                    { "quiz", null }, { "player", null }, { "questionCount", 0 }
                });
            }
            Player player = DatabaseService.GetPlayerById(session.PlayerId);
            if (player == null || player.QuizId != session.QuizId)
            {
                return Ok(new Dictionary<string, object>
                {
                    { "quiz", QuizDto(quiz) }, { "player", null },
                    { "questionCount", quiz.QuestionCount }
                });
            }
            return Ok(new Dictionary<string, object>
            {
                { "quiz", QuizDto(quiz) },
                { "player", PlayerDto(player) },
                { "questionCount", quiz.QuestionCount }
            });
        }

        private static Dictionary<string, object> HandleNext(JsonElement root)
        {
            Session session = Authenticate(root);
            if (session == null)
                return Error("token_invalid",
                    "Sesi player tidak dikenal server. Gabung ulang memakai kode lobby.");
            lock (_gameLock)
            {
                Quiz quiz = DatabaseService.GetQuizById(session.QuizId);
                if (quiz == null)
                    return Error("quiz_gone", "Quiz ini sudah dihapus oleh host.");
                Player player = DatabaseService.GetPlayerById(session.PlayerId);
                if (player == null || player.QuizId != session.QuizId)
                    return Error("kicked", "Host mengeluarkanmu dari quiz ini.");
                if (quiz.Status != "Live")
                    return Error("session_not_live", "Sesi quiz belum berjalan atau sudah berakhir.");

                List<Question> sequence = QuestionShuffler.Shuffle(
                    DatabaseService.GetQuestions(session.QuizId), session.QuizId, session.PlayerId);
                var answered = new HashSet<int>(
                    DatabaseService.GetAnsweredQuestionIds(session.PlayerId));
                int idx = -1;
                for (int i = 0; i < sequence.Count; i++)
                {
                    if (!answered.Contains(sequence[i].QuestionId)) { idx = i; break; }
                }
                if (idx < 0)
                {
                    return Ok(new Dictionary<string, object>
                    {
                        { "question", null }, { "index", -1 },
                        { "total", sequence.Count }, { "answeredCount", answered.Count }
                    });
                }
                Question q = sequence[idx];
                string key = session.PlayerId + ":" + q.QuestionId;
                lock (_lock)
                {
                    if (!_servedAt.ContainsKey(key))
                        _servedAt[key] = DateTime.UtcNow;
                }
                return Ok(new Dictionary<string, object>
                {
                    { "question", QuestionDto(q) },
                    { "index", idx },
                    { "total", sequence.Count },
                    { "answeredCount", answered.Count }
                });
            }
        }

        private static Dictionary<string, object> HandleSubmit(JsonElement root)
        {
            Session session = Authenticate(root);
            if (session == null)
                return Error("token_invalid",
                    "Sesi player tidak dikenal server. Gabung ulang memakai kode lobby.");
            int questionId = GetInt(root, "questionId");
            string selected = (GetString(root, "selected") ?? "").Trim().ToUpperInvariant();
            if (selected.Length != 1 || "ABCD".IndexOf(selected[0]) < 0)
                return Error("invalid", "Pilihan jawaban tidak valid.");

            lock (_gameLock)
            {
                Quiz quiz = DatabaseService.GetQuizById(session.QuizId);
                if (quiz == null)
                    return Error("quiz_gone", "Quiz ini sudah dihapus oleh host.");
                Player player = DatabaseService.GetPlayerById(session.PlayerId);
                if (player == null || player.QuizId != session.QuizId)
                    return Error("kicked", "Host mengeluarkanmu dari quiz ini.");
                if (quiz.Status != "Live")
                    return Error("session_not_live",
                        "Sesi quiz sudah berakhir, jawaban tidak diterima.");

                List<Question> questions = DatabaseService.GetQuestions(session.QuizId);
                Question question = questions.FirstOrDefault(q => q.QuestionId == questionId);
                if (question == null)
                    return Error("invalid_question", "Soal tidak ditemukan di quiz ini.");

                var answered = new HashSet<int>(
                    DatabaseService.GetAnsweredQuestionIds(session.PlayerId));
                if (answered.Contains(questionId))
                    return Error("already_answered", "Soal ini sudah kamu jawab.");

                // Hanya soal berjalan (berikutnya yang belum dijawab
                // menurut urutan acak player ini) yang boleh dijawab,
                // jadi client tidak bisa melompat atau mengulang soal.
                List<Question> sequence = QuestionShuffler.Shuffle(
                    questions, session.QuizId, session.PlayerId);
                Question current = sequence.FirstOrDefault(q => !answered.Contains(q.QuestionId));
                if (current == null || current.QuestionId != questionId)
                    return Error("not_current", "Soal ini bukan soal yang sedang berjalan.");

                string key = session.PlayerId + ":" + questionId;
                DateTime servedAt;
                lock (_lock)
                {
                    if (!_servedAt.TryGetValue(key, out servedAt))
                        return Error("not_served",
                            "Soal belum disajikan server. Muat ulang soal berikutnya.");
                }
                long elapsedMs = (long)(DateTime.UtcNow - servedAt).TotalMilliseconds;
                int responseMs = (int)Math.Max(0, Math.Min(elapsedMs, int.MaxValue));

                AnswerResult result;
                try
                {
                    // Rumus poin AUD-025 tetap di DatabaseService/Scoring,
                    // tidak diubah; yang berubah hanya siapa yang
                    // mengukur waktu dan memegang kunci jawaban.
                    result = DatabaseService.SubmitAnswer(player, question, selected, responseMs);
                }
                catch (InvalidOperationException ex)
                {
                    return Error("session_not_live", ex.Message);
                }
                catch (Microsoft.Data.Sqlite.SqliteException ex)
                    when (ex.SqliteErrorCode == 19)
                {
                    return Error("already_answered", "Soal ini sudah kamu jawab.");
                }
                Player fresh = DatabaseService.GetPlayerById(session.PlayerId);
                return Ok(new Dictionary<string, object>
                {
                    { "isCorrect", result.IsCorrect },
                    { "pointsEarned", result.PointsEarned },
                    { "currentStreak", result.CurrentStreak },
                    { "correctOption", result.CorrectOption },
                    { "explanation", question.Explanation },
                    { "responseMs", responseMs },
                    { "totalScore", fresh != null ? fresh.TotalScore : player.TotalScore }
                });
            }
        }

        private static Dictionary<string, object> HandleLeaderboard(JsonElement root)
        {
            Session session = Authenticate(root);
            if (session == null)
                return Error("token_invalid",
                    "Sesi player tidak dikenal server. Gabung ulang memakai kode lobby.");
            Quiz quiz = DatabaseService.GetQuizById(session.QuizId);
            if (quiz == null)
                return Error("quiz_gone", "Quiz ini sudah dihapus oleh host.");
            var rows = DatabaseService.GetLeaderboard(session.QuizId)
                .Select(r => (object)new Dictionary<string, object>
                {
                    { "nickname", r.Nickname },
                    { "totalScore", r.TotalScore },
                    { "bestStreak", r.BestStreak },
                    { "answeredCount", r.AnsweredCount },
                    { "correctCount", r.CorrectCount },
                    { "avgResponseMs", r.AvgResponseMs }
                }).ToList();
            return Ok(new Dictionary<string, object> { { "rows", rows } });
        }

        private static Session Authenticate(JsonElement root)
        {
            string token = GetString(root, "token");
            if (string.IsNullOrEmpty(token)) return null;
            lock (_lock)
            {
                return _sessions.TryGetValue(token, out Session session) ? session : null;
            }
        }

        private static string NewToken()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(32);
            return Convert.ToBase64String(bytes)
                .Replace('+', '-').Replace('/', '_').TrimEnd('=');
        }

        private static bool JoinRateLimited(string remoteIp)
        {
            if (string.IsNullOrEmpty(remoteIp)) return false;
            lock (_lock)
            {
                if (!_joinFails.TryGetValue(remoteIp, out List<DateTime> fails)) return false;
                DateTime cutoff = DateTime.UtcNow.AddMinutes(-1);
                fails.RemoveAll(t => t < cutoff);
                return fails.Count >= JoinFailLimitPerMinute;
            }
        }

        private static void RecordJoinFail(string remoteIp)
        {
            if (string.IsNullOrEmpty(remoteIp)) return;
            lock (_lock)
            {
                if (!_joinFails.TryGetValue(remoteIp, out List<DateTime> fails))
                {
                    fails = new List<DateTime>();
                    _joinFails[remoteIp] = fails;
                }
                fails.Add(DateTime.UtcNow);
            }
        }

        private static Dictionary<string, object> Ok(Dictionary<string, object> fields)
        {
            var result = new Dictionary<string, object> { { "ok", true } };
            foreach (var kv in fields) result[kv.Key] = kv.Value;
            return result;
        }

        private static Dictionary<string, object> Error(string code, string message)
        {
            return new Dictionary<string, object>
            {
                { "ok", false },
                { "code", code },
                { "message", message }
            };
        }

        // DTO sengaja sempit: hanya field yang dibutuhkan player.
        // MaterialText, kunci jawaban, dan penjelasan tidak pernah
        // ikut terkirim sebelum player menjawab.
        private static Dictionary<string, object> QuizDto(Quiz quiz)
        {
            return new Dictionary<string, object>
            {
                { "quizId", quiz.QuizId },
                { "title", quiz.Title },
                { "status", quiz.Status },
                { "lobbyCode", quiz.LobbyCode },
                { "currentQuestionOrder", quiz.CurrentQuestionOrder },
                { "questionCount", quiz.QuestionCount }
            };
        }

        private static Dictionary<string, object> PlayerDto(Player player)
        {
            return new Dictionary<string, object>
            {
                { "playerId", player.PlayerId },
                { "quizId", player.QuizId },
                { "nickname", player.Nickname },
                { "totalScore", player.TotalScore },
                { "bestStreak", player.BestStreak }
            };
        }

        private static Dictionary<string, object> QuestionDto(Question q)
        {
            return new Dictionary<string, object>
            {
                { "questionId", q.QuestionId },
                { "quizId", q.QuizId },
                { "orderNo", q.OrderNo },
                { "questionText", q.QuestionText },
                { "questionType", q.QuestionType },
                { "optionA", q.OptionA },
                { "optionB", q.OptionB },
                { "optionC", q.OptionC },
                { "optionD", q.OptionD },
                { "difficulty", q.Difficulty },
                { "timeLimitSec", q.TimeLimitSec },
                { "points", q.Points }
            };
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

        private static bool GetBool(JsonElement el, string name)
        {
            return el.ValueKind == JsonValueKind.Object
                   && el.TryGetProperty(name, out JsonElement v)
                   && v.ValueKind == JsonValueKind.True;
        }
    }
}