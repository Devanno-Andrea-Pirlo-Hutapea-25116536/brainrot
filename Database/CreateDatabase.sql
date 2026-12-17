-- brainrot - Skema Database SQLite
-- Satu file lokal: brainrot.db (default C:\ProgramData\Brainrot\brainrot.db)
-- 4 tabel: quizzes, questions, player, answers

PRAGMA foreign_keys = ON;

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
);