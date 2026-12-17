using System.Text.Json;
using System.Text.Json.Serialization;

namespace Brainrot
{
    public class FlexibleDifficultyConverter : JsonConverter<int>
    {
        public override bool HandleNull => true;
        public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Number:
                    if (reader.TryGetInt32(out int n)) return n;
                    if (reader.TryGetDouble(out double d)) return (int)Math.Round(d);
                    return 0;
                case JsonTokenType.String:
                    string s = (reader.GetString() ?? "").Trim();
                    if (int.TryParse(s, out int parsed)) return parsed;
                    switch (s.ToLowerInvariant())
                    {
                        case "mudah":
                        case "easy":
                        case "rendah":
                            return 1;
                        case "sedang":
                        case "medium":
                        case "menengah":
                            return 2;
                        case "sulit":
                        case "hard":
                        case "tinggi":
                            return 3;
                        default:
                            return 0;
                    }
                case JsonTokenType.Null:
                    return 0;
                default:
                    reader.Skip();
                    return 0;
            }
        }

        public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(value);
        }
    }
    public class Quiz
    {
        public int QuizId { get; set; }
        public string HostName { get; set; }
        public string Title { get; set; }
        public string Subject { get; set; }
        public string MaterialTitle { get; set; }
        public string MaterialText { get; set; }
        public string LobbyCode { get; set; }
        public string Status { get; set; }
        public int CurrentQuestionOrder { get; set; }
        public int TimeLimitMinutes { get; set; }
        public DateTime? SessionStartedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public int QuestionCount { get; set; }
        public int PlayerCount { get; set; }
    }

    public class Question
    {
        public int QuestionId { get; set; }
        public int QuizId { get; set; }
        public int OrderNo { get; set; }
        public string QuestionText { get; set; }
        public string QuestionType { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectOption { get; set; }
        public string Explanation { get; set; }
        public string Source { get; set; }
        public int Difficulty { get; set; }
        public const int DefaultTimeLimitSec = 20;
        public const int DefaultPoints = 1000;
        public const int StreakBonusPoints = 100;

        public int TimeLimitSec { get; set; } = DefaultTimeLimitSec;
        public int Points { get; set; } = DefaultPoints;
    }

    public class Player
    {
        public int PlayerId { get; set; }
        public int QuizId { get; set; }
        public string Nickname { get; set; }
        public int TotalScore { get; set; }
        public int BestStreak { get; set; }
        public DateTime JoinedAt { get; set; }
    }

    public class LeaderboardRow
    {
        public string Nickname { get; set; }
        public int TotalScore { get; set; }
        public int BestStreak { get; set; }
        public int AnsweredCount { get; set; }
        public int CorrectCount { get; set; }
        public double AvgResponseMs { get; set; }
    }

    public class PlayerProgressRow
    {
        public int PlayerId { get; set; }
        public string Nickname { get; set; }
        public int AnsweredCount { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalScore { get; set; }
        public bool IsFinished { get; set; }
    }

    public class AnswerDistributionRow
    {
        public string Option { get; set; }
        public int Count { get; set; }
        public double Percent { get; set; }
    }

    public class HardestQuestionRow
    {
        public int OrderNo { get; set; }
        public string QuestionText { get; set; }
        public int TotalAnswers { get; set; }
        public int WrongCount { get; set; }
        public double WrongPercent { get; set; }
    }

    public class QuizStats
    {
        public int PlayerCount { get; set; }
        public double AverageScore { get; set; }
        public double AccuracyPercent { get; set; }
        public int TotalAnswers { get; set; }
        public int CorrectAnswers { get; set; }
    }

    public class AnswerResult
    {
        public bool IsCorrect { get; set; }
        public int PointsEarned { get; set; }
        public int CurrentStreak { get; set; }
        public string CorrectOption { get; set; }
    }

    public class GeneratedQuestion
    {
        public string QuestionText { get; set; }
        public string QuestionType { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectOption { get; set; }
        public string Explanation { get; set; }

        [JsonConverter(typeof(FlexibleDifficultyConverter))]
        public int Difficulty { get; set; }
    }

    public class AiGenerateResult
    {
        public List<GeneratedQuestion> Questions { get; set; } = new List<GeneratedQuestion>();
        public bool UsedOnline { get; set; }
        public string Message { get; set; }
    }
}