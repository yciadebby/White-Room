using System.Net.Http.Json;
using WhiteRoom.Client.Models;

namespace WhiteRoom.Client.Services;

public sealed class PracticeApiService(HttpClient http)
{
    public async Task<List<PracticeSession>> GetSessionsAsync(CancellationToken cancellationToken = default)
    {
        var sessions = await http.GetFromJsonAsync<List<SessionPayload>>("api/data/sessions", cancellationToken);
        return sessions?.Select(ToSession).ToList() ?? [];
    }

    public async Task<List<ConditioningEntry>> GetConditioningAsync(CancellationToken cancellationToken = default)
    {
        var entries = await http.GetFromJsonAsync<List<ConditioningPayload>>("api/data/conditioning", cancellationToken);
        return entries?.Select(ToConditioningEntry).ToList() ?? [];
    }

    public async Task<bool> SaveSessionAsync(PracticeSession session, CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsJsonAsync("api/data/sessions", ToPayload(session), cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> SaveConditioningAsync(ConditioningEntry entry, CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsJsonAsync("api/data/conditioning", ToPayload(entry), cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<SessionEvent>> GetSessionEventsAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var events = await http.GetFromJsonAsync<List<SessionEventPayload>>($"api/data/sessions/{sessionId}/events", cancellationToken);
        return events?.Select(ToSessionEvent).ToList() ?? [];
    }

    public async Task<bool> ClearPracticeDataAsync(CancellationToken cancellationToken = default)
    {
        using var response = await http.DeleteAsync("api/data", cancellationToken);
        return response.IsSuccessStatusCode;
    }

    private static PracticeSession ToSession(SessionPayload payload) => new()
    {
        Id = payload.Id,
        Date = payload.Date,
        Category = payload.Category,
        Mode = payload.Mode,
        Accuracy = payload.Accuracy,
        Score = payload.Score,
        Composure = payload.Composure,
        Answered = payload.Answered,
        Correct = payload.Correct,
        DurationSeconds = payload.DurationSeconds,
        CameraPreviewEnabled = payload.CameraPreviewEnabled,
        Events = payload.Events.Select(ToSessionEvent).ToList()
    };

    private static SessionEvent ToSessionEvent(SessionEventPayload payload) => new()
    {
        QuestionIndex = payload.QuestionIndex,
        IsCorrect = payload.IsCorrect,
        SelectedAnswer = payload.SelectedAnswer,
        CorrectAnswer = payload.CorrectAnswer,
        ElapsedSeconds = payload.ElapsedSeconds,
        QuestionPrompt = payload.QuestionPrompt,
        Options = payload.Options,
        Explanation = payload.Explanation,
        TimeTakenSeconds = payload.TimeTakenSeconds,
        SelfReportedState = payload.SelfReportedState
    };

    private static ConditioningEntry ToConditioningEntry(ConditioningPayload payload) => new()
    {
        Date = payload.Date,
        SleepHours = payload.SleepHours,
        ActivityMinutes = payload.ActivityMinutes,
        MindfulnessMinutes = payload.MindfulnessMinutes,
        Readiness = payload.Readiness
    };

    private static SessionPayload ToPayload(PracticeSession session) => new(
        session.Id, session.Date, session.Category, session.Mode, session.Accuracy, session.Score,
        session.Composure, session.Answered, session.Correct, session.DurationSeconds,
        session.CameraPreviewEnabled, session.Events.Select(ToPayload).ToList());

    private static SessionEventPayload ToPayload(SessionEvent entry) => new(
        entry.QuestionIndex, entry.IsCorrect, entry.SelectedAnswer, entry.CorrectAnswer,
        entry.ElapsedSeconds, entry.QuestionPrompt, entry.Options, entry.Explanation,
        entry.TimeTakenSeconds, entry.SelfReportedState);

    private static ConditioningPayload ToPayload(ConditioningEntry entry) => new(
        entry.Date, entry.SleepHours, entry.ActivityMinutes, entry.MindfulnessMinutes, entry.Readiness);
}
