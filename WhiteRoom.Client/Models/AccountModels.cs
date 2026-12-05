namespace WhiteRoom.Client.Models;

public sealed record AccountResponse(string Username, string Email, string DisplayName, int CurrentTier);
public sealed record RegisterPayload(string UserName, string Email, string Password);
public sealed record LoginPayload(string Email, string Password, bool RememberMe);
public sealed record PasswordChangePayload(string CurrentPassword, string NewPassword);
public sealed record PasswordResetRequestPayload(string Email);
public sealed record PasswordResetPayload(string Email, string Token, string NewPassword);
public sealed record ProfilePayload(string DisplayName);
public sealed record SessionEventPayload(int QuestionIndex, bool IsCorrect, int SelectedAnswer, int CorrectAnswer, int ElapsedSeconds, string QuestionPrompt, string[] Options, string Explanation, int TimeTakenSeconds, string SelfReportedState);
public sealed record SessionPayload(string Id, DateOnly Date, string Category, string Mode, int Accuracy, int Score, string Composure, int Answered, int Correct, int DurationSeconds, bool CameraPreviewEnabled, List<SessionEventPayload> Events);
public sealed record ConditioningPayload(DateOnly Date, decimal? SleepHours, int? ActivityMinutes, int? MindfulnessMinutes, string Readiness);
