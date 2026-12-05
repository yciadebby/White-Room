namespace WhiteRoom.Client.Models;

public sealed class PracticeState
{
    public string Profile { get; set; } = "";
    public List<PracticeSession> Sessions { get; set; } = [];
    public List<ConditioningEntry> Habits { get; set; } = [];
}

public sealed class PracticeSession
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string Category { get; set; } = "Abstract";
    public string Mode { get; set; } = "Practice";
    public int Accuracy { get; set; }
    public int Score { get; set; }
    public string Composure { get; set; } = "";
    public int Answered { get; set; }
    public int Correct { get; set; }
    public int DurationSeconds { get; set; }
    public bool CameraPreviewEnabled { get; set; }
    public List<SessionEvent> Events { get; set; } = [];
}

public sealed class SessionEvent
{
    public int QuestionIndex { get; set; }
    public bool IsCorrect { get; set; }
    public int SelectedAnswer { get; set; }
    public int CorrectAnswer { get; set; }
    public int ElapsedSeconds { get; set; }
    public string QuestionPrompt { get; set; } = "";
    public string[] Options { get; set; } = [];
    public string Explanation { get; set; } = "";
    public int TimeTakenSeconds { get; set; }
    public string SelfReportedState { get; set; } = "";
}

public sealed class ConditioningEntry
{
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public decimal? SleepHours { get; set; }
    public int? ActivityMinutes { get; set; }
    public int? MindfulnessMinutes { get; set; }
    public string Readiness { get; set; } = "";
}

public sealed record PracticeQuestion(string Prompt, string[] Options, int Answer, string Explanation, int Difficulty = 1);
