namespace WhiteRoom.Contracts;

public sealed record RegisterRequest(string UserName, string Email, string Password);
public sealed record LoginRequest(string Email, string Password, bool RememberMe);
public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
public sealed record UpdateProfileRequest(string DisplayName);
public sealed record ForgotPasswordRequest(string Email);
public sealed record ResetPasswordRequest(string Email, string Token, string NewPassword);
public sealed record SessionEventContract(int QuestionIndex, bool IsCorrect, int SelectedAnswer, int CorrectAnswer, int ElapsedSeconds, string QuestionPrompt, string[] Options, string Explanation, int TimeTakenSeconds, string SelfReportedState);
public sealed record SessionContract(string Id, DateOnly Date, string Category, string Mode, int Accuracy, int Score, string Composure, int Answered, int Correct, int DurationSeconds, bool CameraPreviewEnabled, List<SessionEventContract> Events);
public sealed record ConditioningContract(DateOnly Date, decimal? SleepHours, int? ActivityMinutes, int? MindfulnessMinutes, string Readiness);
