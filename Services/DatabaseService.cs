using Microsoft.Data.Sqlite;
using System.Globalization;
using System.Diagnostics;

namespace Brainrot.Services
{
    public static class DatabaseService
    {

        public static string DbFilePath
        {
            get
            {
                string p = AppSettings.Current.SqliteDbPath;
                return string.IsNullOrWhiteSpace(p) ? AppSettings.DefaultDbPath : p;
            }
        }

        public static string ConnectionString
        {
            get
            {
                var b = new SqliteConnectionStringBuilder
                {
                    DataSource = DbFilePath,
                    Mode = SqliteOpenMode.ReadWriteCreate,
                    Cache = SqliteCacheMode.Shared
                };
                return b.ConnectionString;
            }
        }

        public static bool IsNetworkPath(string path)
        {
            return !string.IsNullOrEmpty(path) && path.StartsWith("\\\\", StringComparison.Ordinal);
        }

        public static bool IsNetworkMode
        {
            get { return IsNetworkPath(DbFilePath); }
        }

        public static string JournalModeFor(string path)
        {
            return IsNetworkPath(path) ? "DELETE" : "WAL";
        }

        private static SqliteConnection Open()
        {
            bool network = IsNetworkMode;
            if (!network)
            {
                string dir = Path.GetDirectoryName(DbFilePath);
                if(!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            }
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            string pragmas = network
                ? "PRAGMA journal_mode=DELETE; PRAGMA busy_timeout=30000; PRAGMA synchronous=FULL; PRAGMA foreign_keys=ON;"
                : "PRAGMA journal_mode=WAL; PRAGMA busy_timeout=5000; PRAGMA foreign_keys=ON;";
            using (var cmd = new SqliteCommand(pragmas, conn))
            {
                cmd.ExecuteNonQuery();
            }
            return conn;
        }

        public static void Initialize()
        {
            
            ExecuteWithRetry(() => InitializeCore());
        }

        private static void InitializeCore()
        {
            if (IsNetworkMode)
            {
                string dir = Path.GetDirectoryName(DbFilePath);
                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
                {
                    throw new InvalidOperationException(
                        "Folder share host tidak ditemukan: '" + (dir ?? DbFilePath) + "'." +
                        "Mode LAN membutuhkan folder database yang dibagikan dari komputer host - " +
                        "pastikan host sudah membagikan folder dan menjalankan aplikasi, " +
                        "periksa alamat IP dan firewall.");
                }
            }
            const string dll = @"
            CREATE TABLE IF NOT EXISTS Quizzes(
	            QuizId INTEGER PRIMARY KEY AUTOINCREMENT,
	            HostName TEXT NOT NULL,
	            Title TEXT NOT NULL,
	            Subject TEXT NULL,
	            MaterialTitle TEXT NULL,
	            MaterialText TEXT NULL,
	            LobbyCode TEXT NOT NULL UNIQUE,
	            Status TEXT NOT NULL DEFAULT 'Draft'
		            CHECK (Status IN ('Draft', 'Lobby', 'Live', 'Finished')),
	            CurrentQuestionOrder INTEGER NOT NULL DEFAULT 0,
	            TimeLimitMinutes INTEGER NOT NULL DEFAULT 0,
	            SessionStartedAt TEXT NULL,
	            CreatedAt TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Questions(
	            QuestionId INTEGER PRIMARY KEY AUTOINCREMENT,
	            QuizId INTEGER NOT NULL REFERENCES Quizzes(QuizId) ON DELETE CASCADE,
	            OrderNo INTEGER NOT NULL,
	            QuestionText TEXT NOT NULL,
	            QuestionType TEXT NOT NULL DEFAULT 'MultipleChoice'
		            CHECK (QuestionType IN ('MultipleChoice', 'FillBlank')),
	            OptionA TEXT NOT NULL,
	            OptionB TEXT NOT NULL,
	            OptionC TEXT NOT NULL,
	            OptionD TEXT NOT NULL,
	            CorrectOption TEXT NOT nULL CHECK (CorrectOption IN ('A', 'B', 'C', 'D')),
	            Explanation TEXT NULL,
	            Source TEXT NOT NULL DEFAULT 'Manual'
		            CHECK (Source IN ('Manual', 'AI')),
	            Difficulty INTEGER NOT NULL DEFAULT 1 CHECK (Difficulty BETWEEN 1 AND 3),
	            TimeLimitSec INTEGER NOT NULL DEFAULT 20 CHECK (TimeLimitSec BETWEEN 5 AND 120),
	            Points INTEGER NOT NULL DEFAULT 1000,
	            UNIQUE (QuizId, OrderNo)
            );

            CREATE TABLE IF NOT EXISTS Players(
	            PlayerId INTEGER PRIMARY KEY AUTOINCREMENT,
	            QuizId INTEGER NOT NULL REFERENCES Quizzes(QuizId) ON DELETE CASCADE,
	            Nickname TEXT NOT NULL,
	            TotalScore INTEGER NOT NULL DEFAULT 0,
	            BestStreak INTEGER NOT NULL DEFAULT 0,
	            JoinedAt TEXT NOT NULL,
	            UNIQUE (QuizId, Nickname)
            );

            CREATE TABLE IF NOT EXISTS Answers(
	            AnswerId INTEGER PRIMARY KEY AUTOINCREMENT,
	            PlayerId INTEGER NOT NULL REFERENCES Players(PlayerId) ON DELETE CASCADE,
	            QuestionId INTEGER NOT NULL REFERENCES Questions(QuestionId),
	            SelectedOption TEXT NOT NULL,
	            IsCorrect INTEGER NOT NULL,
	            ResponseTimeMs INTEGER NOT NULL,
	            PointsEarned INTEGER NOT NULL DEFAULT 0,
	            AnsweredAt TEXT NOT NULL,
	            UNIQUE (PlayerId, QuestionId)
            );";
            using (var conn = Open())
            {
                using (var cmd = new SqliteCommand(dll, conn))
                {
                    cmd.ExecuteNonQuery();
                }
                MigrateQuizzesColumns(conn);
            }
        }
        private static void MigrateQuizzesColumns(SqliteConnection conn)
        {
            var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var cmd = new SqliteCommand("PRAGMA table_info(Quizzes);", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) columns.Add(Convert.ToString(r.GetValue(1)));
            }
            if (!columns.Contains("TimeLimitMinutes"))
            {
                using (var cmd = new SqliteCommand(
                    "ALTER TABLE Quizzes ADD COLUMN TimeLimitMinutes INTEGER NOT NULL DEFAULT 0;", conn))
                    cmd.ExecuteNonQuery();
            }
            if (!columns.Contains("SessionStartedAt"))
            {
                using (var cmd = new SqliteCommand(
                    "ALTER TABLE Quizzes ADD COLUMN SessionStartedAt TEXT NULL;", conn))
                    cmd.ExecuteNonQuery();
            }
        }

        private static readonly int[] RetryDelaysMs = { 200, 400, 800, 1200, 1600 };

        private static bool IsBusyOrLocked(SqliteException ex)
        {
            return ex.SqliteErrorCode == 5 || ex.SqliteErrorCode == 6;
        }

        private static void ExecuteWithRetry(Action action)
        {
            ExecuteWithRetry<object>(() => { action(); return null;  });
        }
        private static T ExecuteWithRetry<T>(Func<T> func)
        {
            for (int attempt = 0; ; attempt++)
            {
                try { return func(); }
                catch (SqliteException ex) when (IsBusyOrLocked(ex) && attempt < RetryDelaysMs.Length)
                {
                    Thread.Sleep(RetryDelaysMs[attempt]);
                }
            }
        }

        // Menguji apakah database pada path tertentu bisa dipakai, TANPA
        // mengubah pengaturan tersimpan. Untuk path jaringan pengecekan
        // dilakukan bertahap dan TIDAK membuat file/folder baru (itu tugas
        // komputer host).
        public static (bool Ok, string Message) TestConnection(string path)
        {
            
            if (string.IsNullOrWhiteSpace(path))
                return (false, "Path database kosong. Isi lokasi file database terlebih dahulu.");

            if (!IsNetworkPath(path))
            {
                try
                {
                    var b = new SqliteConnectionStringBuilder
                    {
                        DataSource = path,
                        Mode = SqliteOpenMode.ReadWriteCreate,
                        Cache = SqliteCacheMode.Shared
                    };
                    using (var conn = new SqliteConnection(b.ConnectionString))
                    {
                        conn.Open();
                        using (var cmd = new SqliteCommand("SELECT count(*) FROM sqlite_master", conn))
                            cmd.ExecuteScalar();
                    }
                    return (true, "Koneksi BERHASIL — Mode Lokal (satu komputer).\nFile database: " + path);
                }
                catch (Exception ex)
                {
                    return (false, "Koneksi GAGAL — Mode Lokal.\n" + ex.Message +
                        "\nPeriksa izin tulis pada folder file database tersebut.");
                }
            }

            string dir = Path.GetDirectoryName(path);
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
            {
                return (false, "Folder share tidak terjangkau: '" + (dir ?? path) + "'.\n" +
                    "Periksa: komputer host menyala, alamat IP benar, folder sudah dibagikan (share name Brainrot), " +
                    "dan firewall host mengizinkan File and Printer Sharing.");
            }
            if (!File.Exists(path))
            {
                return (false, "Folder share terjangkau, tetapi file database belum ada: '" + path + "'.\n" +
                    "Host harus menjalankan aplikasinya lebih dulu agar file database tercipta di folder share.");
            }
            try
            {
                var b = new SqliteConnectionStringBuilder
                {
                    DataSource = path,
                    Mode = SqliteOpenMode.ReadOnly
                };
                using (var conn = new SqliteConnection(b.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqliteCommand("SELECT count(*) FROM sqlite_master", conn))
                        cmd.ExecuteScalar();
                }
                return (true, "Koneksi BERHASIL — Mode LAN (folder share).\nFile database: " + path);
            }
            catch (Exception ex)
            {
                return (false, "File database ada tetapi tidak bisa dibaca: '" + path + "'.\n" +
                    "Periksa izin share dan Security folder di host (user jaringan perlu hak Modify/Full Control).\nDetail: " + ex.Message);
            }
        }

        private static string NowText()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }

        private static int RI(SqliteDataReader r, string name)
        {
            int i = r.GetOrdinal(name);
            return r.IsDBNull(i) ? 0 : Convert.ToInt32(r.GetValue(i));
        }

        private static int RI(SqliteDataReader r, int idx)
        {
            return r.IsDBNull(idx) ? 0 : Convert.ToInt32(r.GetValue(idx));
        }

        private static double RD(SqliteDataReader r, int idx)
        {
            return r.IsDBNull(idx) ? 0.0 : Convert.ToDouble(r.GetValue(idx));
        }

        private static string RS(SqliteDataReader r, string name)
        {
            int i = r.GetOrdinal(name);
            return r.IsDBNull(i) ? null : Convert.ToString(r.GetValue(i));
        }

        private static DateTime RDT(SqliteDataReader r, string name)
        {
            string s = RS(r, name);
            if (string.IsNullOrEmpty(s)) return DateTime.MinValue;
            DateTime dt;
            if(DateTime.TryParseExact(s, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return dt;
            return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)
                ? dt : DateTime.MinValue;
        }

        private static void AddParam(SqliteCommand cmd, string name, object value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        private static void ValidateTimeLimit(int minutes)
        {
            if (minutes < 0 || minutes > 180)
                throw new ArgumentOutOfRangeException(nameof(minutes), minutes,
                    "Nilai TimeLimitMinutes (kolom lama) harus antara 0 dan 180.");
        }
        private const string LobbyAlphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
        private static readonly Random _rng = new Random();

        private static string GenerateLobbyCodeCandidate()
        {
            char[] chars = new char[6];
            lock (_rng)
            {
                for (int i = 0; i < 6; i++) chars[i] = LobbyAlphabet[_rng.Next(LobbyAlphabet.Length)];
            }
            return new string (chars);
        }

        private static bool IsConstraintViolation(SqliteException ex)
        {
            return ex.SqliteErrorCode == 19;
        }

        public static int CreateQuiz(Quiz quiz)
        {
            
            return ExecuteWithRetry(() => CreateQuizCore(quiz));
        }

        private static int CreateQuizCore(Quiz quiz)
        {
            ValidateTimeLimit(quiz.TimeLimitMinutes);
            for (int attempt = 0; attempt < 30;  attempt++)
            {
                string code = GenerateLobbyCodeCandidate();
                try
                {
                    using (var conn = Open())
                        using (var cmd = new SqliteCommand(@"
                        INSERT INTO Quizzes (HostName, Title, Subject, MaterialTitle, MaterialText, LobbyCode, Status, CurrentQuestionOrder, TimeLimitMinutes, CreatedAt)
                        Values (@host, @title, @subject, @mtitle, @mtext, @code, 'Draft', 0, @limit, @created);
                        SELECT last_insert_rowid();", conn))
                    {
                        AddParam(cmd, "@host", quiz.HostName ?? "");
                        AddParam(cmd, "@title", quiz.Title ?? "");
                        AddParam(cmd, "@subject", quiz.Subject);
                        AddParam(cmd, "@mtitle", quiz.MaterialTitle);
                        AddParam(cmd, "@mtext", quiz.MaterialText);
                        AddParam(cmd, "@code", code);
                        AddParam(cmd, "@limit", quiz.TimeLimitMinutes);
                        AddParam(cmd, "@created", NowText());
                        int id = Convert.ToInt32(cmd.ExecuteScalar());
                        quiz.QuizId = id;
                        quiz.LobbyCode = code;
                        return id;
                    }
                }
                catch (SqliteException ex) when (IsConstraintViolation(ex))
                {
                    continue;
                }
            }
            throw new Exception("Gagal membuat kode lobby.");
        }

        public static void UpdateQuiz(Quiz quiz)
        {
            
            ExecuteWithRetry(() => UpdateQuizCore(quiz));
        }

        private static void UpdateQuizCore(Quiz quiz)
        {
            ValidateTimeLimit(quiz.TimeLimitMinutes);
            using (var conn = Open())
                using (var cmd = new SqliteCommand(@"
                UPDATE Quizzes SET HostName=@host, Title=@title, Subject=@subject, 
                MaterialTitle=@mtitle, MaterialText=@mtext, TimeLimitMinutes=@limit WHERE QuizId=@id", conn))
            {
                AddParam(cmd, "@host", quiz.HostName ?? "");
                AddParam(cmd, "@title", quiz.Title?? "");
                AddParam(cmd, "@subject", quiz.Subject);
                AddParam(cmd, "@mtitle", quiz.MaterialTitle);
                AddParam(cmd, "@mtext", quiz.MaterialText);
                AddParam(cmd, "@limit", quiz.TimeLimitMinutes);
                AddParam(cmd, "@id", quiz.QuizId);
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteQuiz(int quizId)
        {
            
            ExecuteWithRetry(() => DeleteQuizCore(quizId));
        }

        private static void DeleteQuizCore(int quizId)
        {
            using (var conn = Open())
                using (var tx = conn.BeginTransaction())
            {
                using (var cmd = new SqliteCommand(@"
                DELETE FROM Answers WHERE PlayerId IN (SELECT PlayerId FROM Players WHERE QuizId = @id);
                DELETE FROM Quizzes WHERE QuizId = @id;", conn, tx))
                {
                    AddParam(cmd, "@id", quizId);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
        }

        private static bool HasColumn(SqliteDataReader r, string name)
        {
            for(int i = 0; i < r.FieldCount; i++)
                if (string.Equals(r.GetName(i), name, StringComparison.OrdinalIgnoreCase)) return true;
                return false;
        }

        private static DateTime? RDTNullable(SqliteDataReader r, string name)
        {
            string s = RS(r, name);
            if(string.IsNullOrEmpty(s)) return null;
            DateTime dt;
            if (DateTime.TryParseExact(s, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return dt;
            return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)
                ? (DateTime?)dt : null;
        }

        private static Quiz ReadQuiz(SqliteDataReader r)
        {
            return new Quiz
            {
                QuizId = RI(r, "QuizId"),
                HostName = RS(r, "HostName"),
                Title = RS(r, "Title"),
                Subject = RS(r, "Subject"),
                MaterialTitle = RS(r, "MaterialTitle"),
                MaterialText = RS(r, "MaterialText"),
                LobbyCode = (RS(r, "LobbyCode") ?? "").Trim(),
                Status = RS(r, "Status"),
                CurrentQuestionOrder = RI(r, "CurrentQuestionOrder"),

                TimeLimitMinutes = HasColumn(r, "TimeLimitMinutes") ? RI(r, "TimeLimitMinutes") : 0,
                SessionStartedAt = HasColumn(r, "SessionStartedAt") ? RDTNullable(r, "SessionStartedAt") : null,
                CreatedAt = RDT(r, "CreatedAt")
            };
        }

        public static List<Quiz> GetQuizzes()
        {
           
            return ExecuteWithRetry(() => GetQuizzesCore());
        }

        private static List<Quiz> GetQuizzesCore()
        {
            var list = new List<Quiz>();
            using (var conn = Open())
            using (var cmd = new SqliteCommand(@"
            SELECT q.*, (SELECT COUNT(*) FROM Questions WHERE QuizId = q.QuizId) AS QuestionCount, (SELECT COUNT(*) FROM Players WHERE QuizId = q.QuizId) AS PlayerCount
            FROM Quizzes q ORDER BY q.CreatedAt DESC", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    Quiz q = ReadQuiz(r);
                    q.QuestionCount = RI(r, "Questioncount");
                    q.PlayerCount = RI(r, "PlayerCount");
                    list.Add(q);
                }
            }
            return list;
        }

        public static Quiz GetQuizById(int quizId)
        {
            
            return ExecuteWithRetry(() => GetQuizByIdCore(quizId));
        }

        private static Quiz GetQuizByIdCore(int quizId)
        {
            using (var conn = Open())
            using (var cmd = new SqliteCommand(@"
            SELECT q.*, (SELECT COUNT(*) FROM Questions WHERE QuizId = q.QuizId) AS QuestionCount, 
                (SELECT COUNT(*) FROM Players WHERE QuizId = q.QuizId) AS PlayerCount
            FROM Quizzes q WHERE q.QuizId=@id", conn))
            {
                AddParam(cmd, "@id", quizId);
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    Quiz q = ReadQuiz(r);
                    q.QuestionCount = RI(r, "QuestionCount");
                    q.PlayerCount = RI(r, "PlayerCount");
                    return q;
                }
            }
        }

        public static Quiz GetQuizByLobbyCode(string code)
        {
            
            return ExecuteWithRetry(() => GetQuizByLobbyCodeCore(code));
        }

        private static Quiz GetQuizByLobbyCodeCore(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return null;
            using (var conn = Open())
            using (var cmd = new SqliteCommand(@"
            SELECT q.*, (SELECT COUNT(*) FROM Questions WHERE QuizId = q.QuizId) AS QuestionCount, 
                (SELECT COUNT(*) FROM Players WHERE QuizId = q.QuizId) AS PlayerCount
            FROM Quizzes q WHERE q.LobbyCode=@code", conn))
            {
                AddParam(cmd, "@code", code.Trim().ToUpperInvariant());
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    Quiz q = ReadQuiz(r);
                    q.QuestionCount = RI(r, "QuestionCount");
                    q.PlayerCount = RI(r, "PlayerCount");
                    return q;
                }
            }
        }

        public static void SetQuizState(int quizId, string status, int currentOrder)
        {
            
            ExecuteWithRetry(() => SetQuizStateCore(quizId, status, currentOrder));
        }

        private static void SetQuizStateCore(int quizId, string status, int currentOrder)
        {
            using (var conn = Open())
            using (var cmd = new SqliteCommand("UPDATE Quizzes SET Status=@st, CurrentQuestionOrder=@ord WHERE QuizId=@id", conn))
            {
                AddParam(cmd, "@st", status);
                AddParam(cmd, "@ord", currentOrder);
                AddParam(cmd, "@id", quizId);
                cmd.ExecuteNonQuery();
            }
        }

        private static Question ReadQuestion(SqliteDataReader r)
        {
            return new Question
            {
                QuestionId = RI(r, "QuestionId"),
                QuizId = RI(r, "QuizId"),
                OrderNo = RI(r, "OrderNo"),
                QuestionText = RS(r, "QuestionText"),
                QuestionType = RS(r, "QuestionType"),
                OptionA = RS(r, "OptionA"),
                OptionB = RS(r, "OptionB"),
                OptionC = RS(r, "OptionC"),
                OptionD = RS(r, "OptionD"),
                CorrectOption = (RS(r, "CorrectOption") ?? "").Trim(),
                Explanation = RS(r, "Explanation"),
                Source = RS(r, "Source"),
                Difficulty = RI(r, "Difficulty"),
                TimeLimitSec = RI(r, "TimeLimitSec"),
                Points = RI(r, "Points")
            };
        }

        public static List<Question> GetQuestions(int quizId)
        {
            
            return ExecuteWithRetry(() => GetQuestionsCore(quizId));
        }

        private static List<Question> GetQuestionsCore(int quizId)
        {
            var list = new List<Question>();
            using (var conn = Open())
            using (var cmd = new SqliteCommand(
                "SELECT * FROM Questions WHERE QuizId=@id ORDER BY OrderNo ASC", conn))
            {
                AddParam(cmd, "@id", quizId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(ReadQuestion(r));
            }
            return list;
        }

        public static Question GetQuestionByOrder(int quizId, int orderNo)
        {
            return ExecuteWithRetry(() => GetQuestionByOrderCore(quizId, orderNo));
        }

        private static Question GetQuestionByOrderCore(int quizId, int orderNo)
        {
            
            using (var conn = Open())
                using (var cmd = new SqliteCommand(
                    "SELECT * FROM Questions WHERE QuizId=@id AND OrderNo=@ord", conn))
            {
                AddParam(cmd, "@id", quizId);
                AddParam(cmd, "@ord", orderNo);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? ReadQuestion(r) : null;
            }
        }

        public static int AddQuestion(Question q)
        {
            
            return ExecuteWithRetry(() => AddQuestionCore(q));
        }

        private static int AddQuestionCore(Question q)
        {
            ValidateTimePoints(q.TimeLimitSec, q.Points);
            using (var conn = Open())
            using (var cmd = new SqliteCommand(@"
            INSERT INTO Questions (QuizId, OrderNo, QuestionText, QuestionType, OptionA, OptionB, OptionC, OptionD,
                CorrectOption, Explanation, Source, Difficulty, TimeLimitSec, Points)
            VALUES (@quiz, @ord, @text, @type, @a, @b, @c, @d, @correct, @expl, @src, @diff, @time, @points);
            SELECT last_insert_rowid();", conn))
            {
                AddQuestionParams(cmd, q);
                int id = Convert.ToInt32(cmd.ExecuteScalar());
                q.QuestionId = id;
                return id;
            }
        }


        public static void AddQuestions(List<Question> questions)
        {
            ExecuteWithRetry(() => AddQuestionsCore(questions));
        }

        private static void AddQuestionsCore(List<Question> questions)
        {
            foreach (var q in questions) ValidateTimePoints(q.TimeLimitSec, q.Points);
            using (var conn = Open())
            {
                var tx = conn.BeginTransaction();
                try
                {
                    foreach (var q in questions)
                    {
                        using (var cmd = new SqliteCommand(@"
                INSERT INTO Questions (QuizId, OrderNo, QuestionText, QuestionType, OptionA, OptionB, OptionC, OptionD,
                    CorrectOption, Explanation, Source, Difficulty, TimeLimitSec, Points)
                VALUES (@quiz, @ord, @text, @type, @a, @b, @c, @d, @correct, @expl, @src, @diff, @time, @points);
                SELECT last_insert_rowid();", conn, tx))
                        {
                            AddQuestionParams(cmd, q);
                            q.QuestionId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static void UpdateQuestion(Question q)
        {
           
            ExecuteWithRetry(() => UpdateQuestionCore(q));
        }

        private static void UpdateQuestionCore(Question q)
        {
            ValidateTimePoints(q.TimeLimitSec, q.Points);
            using (var conn = Open())
            using (var cmd = new SqliteCommand(@"
            UPDATE Questions SET OrderNo=@ord, QuestionText=@text, QuestionType=@type,
                OptionA=@a, OptionB=@b, OptionC=@c, OptionD=@d, CorrectOption=@correct,
                Explanation=@expl, Source=@src, Difficulty=@diff, TimeLimitSec=@time, Points=@points
            WHERE QuestionId=@qid", conn))
            {
                AddQuestionParams(cmd, q);
                AddParam(cmd, "@qid", q.QuestionId);
                cmd.ExecuteNonQuery();
            }
        }

        private static void ValidateTimePoints(int timeLimitSec, int points)
        {
            if (timeLimitSec < 5 || timeLimitSec > 120)
                throw new ArgumentOutOfRangeException(nameof(timeLimitSec), timeLimitSec,
                    "Waktu per soal harus antara 5 sampai 120 detik.");
            if (points < 100 || points > 10000)
                throw new ArgumentOutOfRangeException(nameof(points), points,
                    "Poin per soal harus antara 100 sampai 10000."); 
        }

        public static void UpdateQuestionTimePoints(int questionId, int timeLimitSec, int points)
        {
            
            ExecuteWithRetry(() => UpdateQuestionTimePointsCore(questionId, timeLimitSec, points));
        }

        private static void UpdateQuestionTimePointsCore(int questionId, int timeLimitSec, int points)
        {
            ValidateTimePoints(timeLimitSec, points);
            using (var conn = Open())
            using (var cmd = new SqliteCommand(
                "UPDATE Questions SET TimeLimitSec=@time, Points=@points WHERE QuestionId=@qid", conn))
            {
                AddParam(cmd, "@time", timeLimitSec);
                AddParam(cmd, "@points", points);
                AddParam(cmd, "@qid", questionId);
                cmd.ExecuteNonQuery();
            }
        }

        public static int BulkUpdateTimePoints(int quizId, int timeLimitSec, int points)
        {
            
            return ExecuteWithRetry(() => BulkUpdateTimePointsCore(quizId, timeLimitSec, points));
        }

        private static int BulkUpdateTimePointsCore(int quizId, int timeLimitSec, int points)
        {
            ValidateTimePoints(timeLimitSec, points);
            using (var conn = Open())
            {
                var tx = conn.BeginTransaction();
                try
                {
                    int changed;
                    using (var cmd = new SqliteCommand(
                        "UPDATE Questions SET TimeLimitSec=@time, Points=@points WHERE QuizId=@quiz", conn, tx))
                    {
                        AddParam(cmd, "@time", timeLimitSec);
                        AddParam(cmd, "@points", points);
                        AddParam(cmd, "@quiz", quizId);
                        changed = cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                    return changed;
                }
                catch { tx.Rollback(); throw; }
            }
        }

        private static void AddQuestionParams(SqliteCommand cmd, Question q)
        {
            AddParam(cmd, "@quiz", q.QuizId);
            AddParam(cmd, "@ord", q.OrderNo);
            AddParam(cmd, "@text", q.QuestionText ?? "");
            AddParam(cmd, "@type", string.IsNullOrEmpty(q.QuestionType) ? "MultipleChoice" : q.QuestionType);
            AddParam(cmd, "@a", q.OptionA ?? "");
            AddParam(cmd, "@b", q.OptionB ?? "");
            AddParam(cmd, "@c", q.OptionC ?? "");
            AddParam(cmd, "@d", q.OptionD ?? "");
            AddParam(cmd, "@correct", string.IsNullOrEmpty(q.CorrectOption) ? "A" : q.CorrectOption);
            AddParam(cmd, "@expl", q.Explanation);
            AddParam(cmd, "@src", string.IsNullOrEmpty(q.Source) ? "Manual" : q.Source);
            AddParam(cmd, "@diff", Math.Min(3, Math.Max(1, q.Difficulty)));
            AddParam(cmd, "@time", q.TimeLimitSec <= 0 ? Question.DefaultTimeLimitSec : q.TimeLimitSec);
            AddParam(cmd, "@points", q.Points <= 0 ? Question.DefaultPoints : q.Points);
        }

        public static void DeleteQuestion(int questionId)
        {
            
            ExecuteWithRetry(() => DeleteQuestionCore(questionId));
        }

        private static void DeleteQuestionCore(int questionId)
        {
            int? quizId = null;
            using (var conn = Open())
            using (var cmd = new SqliteCommand("SELECT QuizId FROM Questions WHERE QuestionId=@qid", conn))
            {
                AddParam(cmd, "@qid", questionId);
                object v = cmd.ExecuteScalar();
                if (v != null && v != DBNull.Value) quizId = Convert.ToInt32(v);
            }
            if (quizId.HasValue)
            {
                DeleteQuestions(new[] { questionId }, quizId.Value);
            }
            else
            {
                using (var conn = Open())
                using (var cmd = new SqliteCommand(@"
                    DELETE FROM Answers WHERE QuestionId=@qid;
                    DELETE FROM Questions WHERE QuestionId=@qid;", conn))
                {
                    AddParam(cmd, "@qid", questionId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static int DeleteQuestions(IReadOnlyCollection<int> questionIds, int quizId)
        {
            
            if (questionIds == null || questionIds.Count == 0) return 0;
            return ExecuteWithRetry(() => DeleteQuestionsCore(questionIds, quizId));
        }

        private static int DeleteQuestionsCore(IReadOnlyCollection<int> questionIds, int quizId)
        {
            var ids = new List<int>();
            foreach (int id in questionIds) if (!ids.Contains(id)) ids.Add(id);
            if (ids.Count == 0) return 0;
            string inList = string.Join(",", ids);
            using (var conn = Open())
            using (var tx = conn.BeginTransaction())
            {
                using (var cmd = new SqliteCommand(
                    "DELETE FROM Answers WHERE QuestionId IN (" + inList + ")", conn, tx))
                {
                    cmd.ExecuteNonQuery();
                }
                int deleted;
                using (var cmd = new SqliteCommand(
                    "DELETE FROM Questions WHERE QuizId=@quiz AND QuestionId IN (" + inList + ")", conn, tx))
                {
                    AddParam(cmd, "@quiz", quizId);
                    deleted = cmd.ExecuteNonQuery();
                }
                if (deleted > 0) RenumberQuestionsCore(conn, tx, quizId);
                tx.Commit();
                return deleted;
            }
        }

        private static void RenumberQuestionsCore(SqliteConnection conn, SqliteTransaction tx, int quizId)
        {
            var ordered = new List<int>();
            using (var cmd = new SqliteCommand(
                "SELECT QuestionId FROM Questions WHERE QuizId=@quiz ORDER BY OrderNo, QuestionId", conn, tx))
            {
                AddParam(cmd, "@quiz", quizId);
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) ordered.Add(rd.GetInt32(0));
            }
            if (ordered.Count == 0) return;
            foreach (int qid in ordered)
            {
                using (var cmd = new SqliteCommand("UPDATE Questions SET OrderNo=@o WHERE QuestionId=@q", conn, tx))
                {
                    AddParam(cmd, "@o", -100000 - qid);
                    AddParam(cmd, "@q", qid);
                    cmd.ExecuteNonQuery();
                }
            }
            for (int i = 0; i < ordered.Count; i++)
            {
                using (var cmd = new SqliteCommand("UPDATE Questions SET OrderNo=@o WHERE QuestionId=@q", conn, tx))
                {
                    AddParam(cmd, "@o", i + 1);
                    AddParam(cmd, "@q", ordered[i]);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void SwapQuestionOrder(Question a, Question b)
        {
            
            ExecuteWithRetry(() => SwapQuestionOrderCore(a, b));
        }

        private static void SwapQuestionOrderCore(Question a, Question b)
        {
            using (var conn = Open())
            {
                var tx = conn.BeginTransaction();
                try
                {
                    using (var cmd = new SqliteCommand("UPDATE Questions SET OrderNo=@o WHERE QuestionId=@q", conn, tx))
                    {
                        AddParam(cmd, "@o", -100000 - a.QuestionId);
                        AddParam(cmd, "@q", a.QuestionId);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new SqliteCommand("UPDATE Questions SET OrderNo=@o WHERE QuestionId=@q", conn, tx))
                    {
                        AddParam(cmd, "@o", a.OrderNo);
                        AddParam(cmd, "@q", b.QuestionId);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new SqliteCommand("UPDATE Questions SET OrderNo=@o WHERE QuestionId=@q", conn, tx))
                    {
                        AddParam(cmd, "@o", b.OrderNo);
                        AddParam(cmd, "@q", a.QuestionId);
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
        }

        public static void StartSession(int quizId)
        {
            
            ExecuteWithRetry(() => StartSessionCore(quizId));
        }

        private static void StartSessionCore(int quizId)
        {
            using (var conn = Open())
            using (var cmd = new SqliteCommand(
                "UPDATE Quizzes SET Status='Live', SessionStartedAt=@started, CurrentQuestionOrder=0 WHERE QuizId=@id", conn))
            {
                AddParam(cmd, "@started", NowText());
                AddParam(cmd, "@id", quizId);
                cmd.ExecuteNonQuery();
            }
        }

        public static Player JoinPlayer(int quizId, string nickname)
        {
            return ExecuteWithRetry(() => JoinPlayerCore(quizId, nickname));
        }

        private static Player JoinPlayerCore(int quizId, string nickname)
        {
            nickname = (nickname ?? "").Trim();
            if (nickname.Length == 0) throw new InvalidOperationException("Nickname tidak boleh kosong.");
            try
            {
                using (var conn = Open())
                using (var cmd = new SqliteCommand(@"
                    INSERT INTO Players (QuizId, Nickname, JoinedAt)
                    SELECT @quiz, @nick, @joined
                    WHERE NOT EXISTS (
                        SELECT 1 FROM Players
                        WHERE QuizId = @quiz AND Nickname = @nick COLLATE NOCASE);
                    SELECT CASE WHEN changes() = 0 THEN 0 ELSE last_insert_rowid() END;", conn))
                {
                    AddParam(cmd, "@quiz", quizId);
                    AddParam(cmd, "@nick", nickname);
                    AddParam(cmd, "@joined", NowText());
                    int id = Convert.ToInt32(cmd.ExecuteScalar());
                    if (id == 0)
                        throw new InvalidOperationException("Nickname '" + nickname + "' sudah dipakai di quiz ini. Pakai nickname lain.");
                    return GetPlayerById(id);
                }
            }
            catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == 2067)
            {

                throw new InvalidOperationException("Nickname '" + nickname + "' sudah dipakai di quiz ini. Pakai nickname lain.");
            }
        }

        private static Player ReadPlayer(SqliteDataReader r)
        {
            return new Player
            {
                PlayerId = RI(r, "PlayerId"),
                QuizId = RI(r, "QuizId"),
                Nickname = RS(r, "Nickname"),
                TotalScore = RI(r, "TotalScore"),
                BestStreak = RI(r, "BestStreak"),
                JoinedAt = RDT(r, "JoinedAt")
            };
        }

        public static Player GetPlayerById(int playerId)
        {
            return ExecuteWithRetry(() => GetPlayerByIdCore(playerId));
        }

        private static Player GetPlayerByIdCore(int playerId)
        {
            
            using (var conn = Open())
            using (var cmd = new SqliteCommand("SELECT * FROM Players WHERE PlayerId=@id", conn))
            {
                AddParam(cmd, "@id", playerId);
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return ReadPlayer(r);
                }
            }
        }

        public static Player GetPlayerByNickname(int quizId, string nickname)
        {
            return ExecuteWithRetry(() => GetPlayerByNicknameCore(quizId, nickname));
        }

        private static Player GetPlayerByNicknameCore(int quizId, string nickname)
        {
            using (var conn = Open())
            using (var cmd = new SqliteCommand(
                "SELECT * FROM Players WHERE QuizId=@quiz AND Nickname=@nick COLLATE NOCASE", conn))
            {
                AddParam(cmd, "@quiz", quizId);
                AddParam(cmd, "@nick", (nickname ?? "").Trim());
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return ReadPlayer(r);
                }
            }
        }

        public static List<Player> GetPlayers(int quizId)
        {
            
            return ExecuteWithRetry(() => GetPlayersCore(quizId));
        }

        private static List<Player> GetPlayersCore(int quizId)
        {
            var list = new List<Player>();
            using (var conn = Open())
            using (var cmd = new SqliteCommand(
                "SELECT * FROM Players WHERE QuizId=@id ORDER BY JoinedAt ASC", conn))
            {
                AddParam(cmd, "@id", quizId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(ReadPlayer(r));
            }
            return list;
        }

        // Mengeluarkan (kick) seorang player: hapus semua jawabannya lalu
        // baris player-nya, dalam satu transaksi. Dipakai host dari lobby.
        public static void DeletePlayer(int playerId)
        {
            
            ExecuteWithRetry(() => DeletePlayerCore(playerId));
        }

        private static void DeletePlayerCore(int playerId)
        {
            using (var conn = Open())
            using (var tx = conn.BeginTransaction())
            {
                // Answers mereferensikan Players, jadi hapus Answers dulu.
                using (var cmd = new SqliteCommand(@"
                    DELETE FROM Answers WHERE PlayerId=@p;
                    DELETE FROM Players WHERE PlayerId=@p;", conn, tx))
                {
                    AddParam(cmd, "@p", playerId);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
        }

        public static void ResetQuizSession(int quizId)
        {
            ExecuteWithRetry(() => ResetQuizSessionCore(quizId));
        }

        private static void ResetQuizSessionCore(int quizId)
        {
            using (var conn = Open())
            using (var tx = conn.BeginTransaction())
            {
                using (var cmd = new SqliteCommand(@"
                    DELETE FROM Answers
                    WHERE PlayerId IN (SELECT PlayerId FROM Players WHERE QuizId=@id);
                    DELETE FROM Players WHERE QuizId=@id;
                    UPDATE Quizzes
                    SET Status='Lobby', CurrentQuestionOrder=0, SessionStartedAt=NULL
                    WHERE QuizId=@id;", conn, tx))
                {
                        AddParam(cmd, "@id", quizId);
                        cmd.ExecuteNonQuery();
                }
                    tx.Commit();
            }
        }

        // Daftar QuestionId yang sudah dijawab player (untuk melanjutkan sesi
        // yang terputus: soal yang sudah terjawab dilewati).

        public static List<int> GetAnsweredQuestionIds(int playerId)
        {
            return ExecuteWithRetry(() => GetAnsweredQuestionIdsCore(playerId));
        }

        private static List<int> GetAnsweredQuestionIdsCore(int playerId)
        {
           
            var list = new List<int>();
            using (var conn = Open())
            using (var cmd = new SqliteCommand(
                "SELECT QuestionId FROM Answers WHERE PlayerId=@p", conn))
            {
                AddParam(cmd, "@p", playerId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(RI(r, 0));
            }
            return list;
        }

        // Progres pengerjaan semua player dalam satu quiz (untuk monitor host):
        // berapa soal sudah dijawab, skor, dan apakah sudah selesai semua soal.

        public static List<PlayerProgressRow> GetPlayerProgress(int quizId)
        {
            return ExecuteWithRetry(() => GetPlayerProgressCore(quizId));
        }
        private static List<PlayerProgressRow> GetPlayerProgressCore(int quizId)
        {
           
            var list = new List<PlayerProgressRow>();
            using (var conn = Open())
            using (var cmd = new SqliteCommand(@"
                SELECT p.PlayerId, p.Nickname, p.TotalScore,
                       (SELECT COUNT(*) FROM Answers a WHERE a.PlayerId = p.PlayerId) AS AnsweredCount,
                       (SELECT COUNT(*) FROM Questions WHERE QuizId = p.QuizId) AS TotalQuestions
                FROM Players p
                WHERE p.QuizId = @id
                ORDER BY p.TotalScore DESC, p.JoinedAt ASC", conn))
            {
                AddParam(cmd, "@id", quizId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int answered = RI(r, "AnsweredCount");
                        int total = RI(r, "TotalQuestions");
                        list.Add(new PlayerProgressRow
                        {
                            PlayerId = RI(r, "PlayerId"),
                            Nickname = RS(r, "Nickname"),
                            TotalScore = RI(r, "TotalScore"),
                            AnsweredCount = answered,
                            TotalQuestions = total,
                            IsFinished = total > 0 && answered >= total
                        });
                    }
                }
            }
            return list;
        }

        // Gameplay
        public static AnswerResult SubmitAnswer(Player player, Question question, string selectedOption, int responseMs)
        {
            
            return ExecuteWithRetry(() => SubmitAnswerCore(player, question, selectedOption, responseMs));
        }

        private static AnswerResult SubmitAnswerCore(Player player, Question question, string selectedOption, int responseMs)
        {
            bool isCorrect = string.Equals(selectedOption, question.CorrectOption, StringComparison.OrdinalIgnoreCase);

            using (var conn = Open())
            {
                var tx = conn.BeginTransaction();
                try
                {
                    using (var cmd = new SqliteCommand(
                         "SELECT Status FROM Quizzes WHERE QuizId=@id", conn, tx))
                    {
                        AddParam(cmd, "@id", player.QuizId);
                        string status = Convert.ToString(cmd.ExecuteScalar());
                        if (status != "Live")
                            throw new InvalidOperationException("Sesi quiz sudah berakhir, jawaban tidak diterima.");
                    }

                    // Streak berjalan: hitung jawaban benar berurutan terakhir player ini
                    int streak = 0;
                    if (isCorrect)
                    {
                        streak = 1;
                        using (var cmd = new SqliteCommand(
                            "SELECT IsCorrect FROM Answers WHERE PlayerId=@p ORDER BY AnsweredAt DESC, AnswerId DESC", conn, tx))
                        {
                            AddParam(cmd, "@p", player.PlayerId);
                            using (var r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    if (RI(r, 0) == 1) streak++;
                                    else break;
                                }
                            }
                        }
                    }

                    int points = Scoring.Compute(question.Points, responseMs, question.TimeLimitSec, streak, isCorrect);

                    using (var cmd = new SqliteCommand(@"
                        INSERT INTO Answers (PlayerId, QuestionId, SelectedOption, IsCorrect, ResponseTimeMs, PointsEarned, AnsweredAt)
                        VALUES (@p, @q, @sel, @correct, @ms, @pts, @answered);", conn, tx))
                    {
                        AddParam(cmd, "@p", player.PlayerId);
                        AddParam(cmd, "@q", question.QuestionId);
                        AddParam(cmd, "@sel", selectedOption);
                        AddParam(cmd, "@correct", isCorrect ? 1 : 0);
                        AddParam(cmd, "@ms", responseMs);
                        AddParam(cmd, "@pts", points);
                        AddParam(cmd, "@answered", NowText());
                        cmd.ExecuteNonQuery();
                    }

                    using (var cmd = new SqliteCommand(@"
                        UPDATE Players
                        SET TotalScore = (SELECT COALESCE(SUM(PointsEarned),0) FROM Answers WHERE PlayerId=@p),
                            BestStreak = CASE WHEN @streak > BestStreak THEN @streak ELSE BestStreak END
                        WHERE PlayerId=@p;", conn, tx))
                    {
                        AddParam(cmd, "@p", player.PlayerId);
                        AddParam(cmd, "@streak", streak);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return new AnswerResult
                    {
                        IsCorrect = isCorrect,
                        PointsEarned = points,
                        CurrentStreak = streak,
                        CorrectOption = question.CorrectOption
                    };
                }
                catch { tx.Rollback(); throw; }
            }
        }
        public static List<LeaderboardRow> GetLeaderboard(int quizId)
        {
            
            return ExecuteWithRetry(() => GetLeaderboardCore(quizId));
        }

        private static List<LeaderboardRow> GetLeaderboardCore(int quizId)
        {
            var list = new List<LeaderboardRow>();
            using (var conn = Open())
            using (var cmd = new SqliteCommand(@"
                SELECT p.Nickname, p.TotalScore, p.BestStreak,
                       COUNT(a.AnswerId) AS AnsweredCount,
                       COALESCE(SUM(CASE WHEN a.IsCorrect = 1 THEN 1 ELSE 0 END), 0) AS CorrectCount,
                       COALESCE(AVG(a.ResponseTimeMs), 0) AS AvgResponseMs
                FROM Players p
                LEFT JOIN Answers a ON a.PlayerId = p.PlayerId
                WHERE p.QuizId = @id
                GROUP BY p.PlayerId, p.Nickname, p.TotalScore, p.BestStreak
                ORDER BY p.TotalScore DESC,
                CASE WHEN AnsweredCount = 0 THEN 1 ELSE 0 END,
                AvgResponseMs ASC, p.JoinedAt ASC", conn))
            {
                AddParam(cmd, "@id", quizId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new LeaderboardRow
                        {
                            Nickname = RS(r, "Nickname"),
                            TotalScore = RI(r, "TotalScore"),
                            BestStreak = RI(r, "BestStreak"),
                            AnsweredCount = RI(r, "AnsweredCount"),
                            CorrectCount = RI(r, "CorrectCount"),
                            AvgResponseMs = RD(r, r.GetOrdinal("AvgResponseMs"))
                        });
                    }
                }
            }
            return list;
        }

        public static List<AnswerDistributionRow> GetAnswerDistribution(int questionId)
        {
            return ExecuteWithRetry(() => GetAnswerDistributionCore(questionId));
        }

        private static List<AnswerDistributionRow> GetAnswerDistributionCore(int questionId)
        {
            
            var counts = new Dictionary<string, int> { { "A", 0 }, { "B", 0 }, { "C", 0 }, { "D", 0 } };
            int total = 0;
            using (var conn = Open())
            using (var cmd = new SqliteCommand(
                "SELECT SelectedOption, COUNT(*) FROM Answers WHERE QuestionId=@q GROUP BY SelectedOption", conn))
            {
                AddParam(cmd, "@q", questionId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string opt = (Convert.ToString(r.GetValue(0)) ?? "").Trim();
                        int c = RI(r, 1);
                        if (counts.ContainsKey(opt)) counts[opt] = c;
                        total += c;
                    }
                }
            }
            var result = new List<AnswerDistributionRow>();
            foreach (var kv in counts)
            {
                result.Add(new AnswerDistributionRow
                {
                    Option = kv.Key,
                    Count = kv.Value,
                    Percent = total > 0 ? Math.Round(kv.Value * 100.0 / total, 1) : 0
                });
            }
            return result;
        }

        public static List<HardestQuestionRow> GetHardestQuestions(int quizId)
        {
            return ExecuteWithRetry(() => GetHardestQuestionsCore(quizId));
        }

        private static List<HardestQuestionRow> GetHardestQuestionsCore(int quizId)
        {
            
            var list = new List<HardestQuestionRow>();
            using (var conn = Open())
            using (var cmd = new SqliteCommand(@"
                SELECT q.OrderNo, q.QuestionText,
                       COUNT(a.AnswerId) AS TotalAnswers,
                       COALESCE(SUM(CASE WHEN a.IsCorrect = 0 THEN 1 ELSE 0 END), 0) AS WrongCount
                FROM Questions q
                LEFT JOIN Answers a ON a.QuestionId = q.QuestionId
                WHERE q.QuizId = @id
                GROUP BY q.QuestionId, q.OrderNo, q.QuestionText
                ORDER BY CASE WHEN COUNT(a.AnswerId) = 0 THEN 0
                              ELSE CAST(COALESCE(SUM(CASE WHEN a.IsCorrect = 0 THEN 1 ELSE 0 END),0) AS REAL) / COUNT(a.AnswerId)
                         END DESC, WrongCount DESC", conn))
            {
                AddParam(cmd, "@id", quizId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int total = RI(r, "TotalAnswers");
                        int wrong = RI(r, "WrongCount");
                        list.Add(new HardestQuestionRow
                        {
                            OrderNo = RI(r, "OrderNo"),
                            QuestionText = RS(r, "QuestionText"),
                            TotalAnswers = total,
                            WrongCount = wrong,
                            WrongPercent = total > 0 ? Math.Round(wrong * 100.0 / total, 1) : 0
                        });
                    }
                }
            }
            return list;
        }

        public static QuizStats GetQuizStats(int quizId)
        {
            return ExecuteWithRetry(() => GetQuizStatsCore(quizId));
        }

        public static QuizStats GetQuizStatsCore(int quizId)
        {
            
            var stats = new QuizStats();
            using (var conn = Open())
            {
                using (var cmd = new SqliteCommand(@"
                    SELECT COUNT(*) AS PlayerCount, COALESCE(AVG(TotalScore),0) AS AvgScore
                    FROM Players WHERE QuizId=@id", conn))
                {
                    AddParam(cmd, "@id", quizId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            stats.PlayerCount = RI(r, "PlayerCount");
                            stats.AverageScore = Math.Round(RD(r, r.GetOrdinal("AvgScore")), 1);
                        }
                    }
                }
                using (var cmd = new SqliteCommand(@"
                    SELECT COUNT(*) AS TotalAnswers,
                           COALESCE(SUM(CASE WHEN a.IsCorrect = 1 THEN 1 ELSE 0 END), 0) AS CorrectAnswers
                    FROM Answers a
                    INNER JOIN Players p ON p.PlayerId = a.PlayerId
                    WHERE p.QuizId = @id", conn))
                {
                    AddParam(cmd, "@id", quizId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            stats.TotalAnswers = RI(r, "TotalAnswers");
                            stats.CorrectAnswers = RI(r, "CorrectAnswers");
                            stats.AccuracyPercent = stats.TotalAnswers > 0
                                ? Math.Round(stats.CorrectAnswers * 100.0 / stats.TotalAnswers, 1) : 0;
                        }
                    }
                }
            }
            return stats;
        }

    }
}