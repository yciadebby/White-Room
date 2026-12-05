using Npgsql;
using NpgsqlTypes;
using System.Text.Json;
using WhiteRoom.Contracts;

namespace WhiteRoom.Services;

public sealed record UserRecord(Guid Id, string Username, string Email, string PasswordHash, string DisplayName, int CurrentTier);

public sealed class DatabaseService(NpgsqlDataSource source)
{
    public async Task PingAsync(CancellationToken ct = default)
    {
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var command = new NpgsqlCommand("SELECT 1", connection);
        await command.ExecuteScalarAsync(ct);
    }

    public async Task<UserRecord?> FindUserByEmailAsync(string email, CancellationToken ct = default)
    {
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var command = new NpgsqlCommand("SELECT id, username, email, password_hash, display_name, current_tier FROM users WHERE lower(email)=lower(@email)", connection);
        command.Parameters.AddWithValue("email", email);
        await using var reader = await command.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? ReadUser(reader) : null;
    }

    public async Task<UserRecord?> FindUserByIdAsync(Guid id, CancellationToken ct = default)
    {
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var command = new NpgsqlCommand("SELECT id, username, email, password_hash, display_name, current_tier FROM users WHERE id=@id", connection);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? ReadUser(reader) : null;
    }

    public async Task<UserRecord> CreateUserAsync(string username, string email, string passwordHash, CancellationToken ct = default)
    {
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var command = new NpgsqlCommand("INSERT INTO users(username,email,password_hash,display_name) VALUES(@username,@email,@hash,@display) RETURNING id,username,email,password_hash,display_name,current_tier", connection);
        command.Parameters.AddWithValue("username", username.Trim());
        command.Parameters.AddWithValue("email", email.Trim());
        command.Parameters.AddWithValue("hash", passwordHash);
        command.Parameters.AddWithValue("display", username.Trim());
        await using var reader = await command.ExecuteReaderAsync(ct);
        await reader.ReadAsync(ct);
        return ReadUser(reader);
    }

    public async Task UpdatePasswordAsync(Guid userId, string hash, CancellationToken ct = default)
    {
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var command = new NpgsqlCommand("UPDATE users SET password_hash=@hash, updated_at=now() WHERE id=@id", connection);
        command.Parameters.AddWithValue("hash", hash);
        command.Parameters.AddWithValue("id", userId);
        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task UpdateDisplayNameAsync(Guid userId, string displayName, CancellationToken ct = default)
    {
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var command = new NpgsqlCommand("UPDATE users SET display_name=@name,updated_at=now() WHERE id=@id", connection);
        command.Parameters.AddWithValue("name", displayName.Trim());
        command.Parameters.AddWithValue("id", userId);
        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task SaveResetTokenAsync(Guid userId, string tokenHash, DateTime expiresAt, CancellationToken ct = default)
    {
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);
        await using (var delete = new NpgsqlCommand("DELETE FROM password_reset_tokens WHERE user_id=@id", connection, transaction))
        {
            delete.Parameters.AddWithValue("id", userId);
            await delete.ExecuteNonQueryAsync(ct);
        }
        await using (var insert = new NpgsqlCommand("INSERT INTO password_reset_tokens(user_id,token_hash,expires_at) VALUES(@id,@hash,@expires)", connection, transaction))
        {
            insert.Parameters.AddWithValue("id", userId);
            insert.Parameters.AddWithValue("hash", tokenHash);
            insert.Parameters.AddWithValue("expires", expiresAt);
            await insert.ExecuteNonQueryAsync(ct);
        }
        await transaction.CommitAsync(ct);
    }

    public async Task<bool> ResetPasswordAsync(string email, string tokenHash, string newHash, CancellationToken ct = default)
    {
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);
        Guid userId;
        await using (var select = new NpgsqlCommand("SELECT t.user_id FROM password_reset_tokens t JOIN users u ON u.id=t.user_id WHERE lower(u.email)=lower(@email) AND t.token_hash=@hash AND t.expires_at>now() FOR UPDATE OF t", connection, transaction))
        {
            select.Parameters.AddWithValue("email", email);
            select.Parameters.AddWithValue("hash", tokenHash);
            var value = await select.ExecuteScalarAsync(ct);
            if (value is not Guid id) return false;
            userId = id;
        }
        await using (var update = new NpgsqlCommand("UPDATE users SET password_hash=@hash, updated_at=now() WHERE id=@id", connection, transaction))
        {
            update.Parameters.AddWithValue("hash", newHash);
            update.Parameters.AddWithValue("id", userId);
            await update.ExecuteNonQueryAsync(ct);
        }
        await using (var delete = new NpgsqlCommand("DELETE FROM password_reset_tokens WHERE user_id=@id", connection, transaction))
        {
            delete.Parameters.AddWithValue("id", userId);
            await delete.ExecuteNonQueryAsync(ct);
        }
        await transaction.CommitAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<SessionContract>> GetSessionsAsync(Guid userId, CancellationToken ct = default)
    {
        var sessions = new List<SessionContract>();
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var command = new NpgsqlCommand("SELECT id,started_at,category,mode,accuracy,total_score,composure_score,question_count,correct_count,duration_seconds,cv_enabled FROM sessions WHERE user_id=@user ORDER BY started_at DESC LIMIT 500", connection);
        command.Parameters.AddWithValue("user", userId);
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var composure = reader.IsDBNull(6) ? "" : $"{reader.GetInt16(6)}/5";
            sessions.Add(new SessionContract(reader.GetGuid(0).ToString("N"), DateOnly.FromDateTime(reader.GetDateTime(1)), reader.GetString(2), reader.GetString(3), reader.GetInt16(4), reader.GetInt16(5), composure, reader.GetInt16(7), reader.GetInt16(8), reader.GetInt32(9), reader.GetBoolean(10), []));
        }
        return sessions;
    }

    public async Task SaveSessionAsync(Guid userId, SessionContract session, CancellationToken ct = default)
    {
        var id = Guid.TryParse(session.Id, out var parsed) ? parsed : Guid.NewGuid();
        var started = session.Date.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc);
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);
        await using (var command = new NpgsqlCommand("INSERT INTO sessions(id,user_id,category,mode,cv_enabled,total_score,accuracy,composure_score,question_count,correct_count,duration_seconds,started_at,completed_at) VALUES(@id,@user,@category,@mode,@cv,@score,@accuracy,@composure,@count,@correct,@duration,@started,@completed) ON CONFLICT(id) DO UPDATE SET composure_score=EXCLUDED.composure_score WHERE sessions.user_id=EXCLUDED.user_id", connection, transaction))
        {
            command.Parameters.AddWithValue("id", id);
            command.Parameters.AddWithValue("user", userId);
            command.Parameters.AddWithValue("category", session.Category);
            command.Parameters.AddWithValue("mode", session.Mode);
            command.Parameters.AddWithValue("cv", session.CameraPreviewEnabled);
            command.Parameters.AddWithValue("score", (short)Math.Clamp(session.Score, 0, 100));
            command.Parameters.AddWithValue("accuracy", (short)Math.Clamp(session.Accuracy, 0, 100));
            command.Parameters.AddWithValue("composure", string.IsNullOrWhiteSpace(session.Composure) ? DBNull.Value : short.Parse(session.Composure.Split('/')[0]));
            command.Parameters.AddWithValue("count", (short)Math.Clamp(session.Answered, 0, short.MaxValue));
            command.Parameters.AddWithValue("correct", (short)Math.Clamp(session.Correct, 0, short.MaxValue));
            command.Parameters.AddWithValue("duration", Math.Max(0, session.DurationSeconds));
            command.Parameters.AddWithValue("started", started);
            command.Parameters.AddWithValue("completed", started.AddSeconds(Math.Max(0, session.DurationSeconds)));
            await command.ExecuteNonQueryAsync(ct);
        }
        await using (var tier = new NpgsqlCommand("UPDATE users SET current_tier=GREATEST(current_tier,LEAST(10,1+(@score/10))),updated_at=now() WHERE id=@user", connection, transaction))
        {
            tier.Parameters.AddWithValue("score", session.Score);
            tier.Parameters.AddWithValue("user", userId);
            await tier.ExecuteNonQueryAsync(ct);
        }
        if (session.Events is { Count: > 0 })
        {
            foreach (var item in session.Events)
            {
                await using var log = new NpgsqlCommand("INSERT INTO session_logs(session_id,question_index,elapsed_seconds,question_prompt,options,selected_answer,correct_answer,explanation,is_correct,time_taken_seconds,self_reported_state,state_reported_at) VALUES(@session,@index,@elapsed,@prompt,@options,@selected,@answer,@explanation,@correct,@seconds,@state,@reported) ON CONFLICT DO NOTHING", connection, transaction);
                log.Parameters.AddWithValue("session", id);
                log.Parameters.AddWithValue("index", (short)Math.Clamp(item.QuestionIndex, 1, short.MaxValue));
                log.Parameters.AddWithValue("elapsed", Math.Max(0, item.ElapsedSeconds));
                log.Parameters.AddWithValue("prompt", item.QuestionPrompt);
                log.Parameters.Add(new NpgsqlParameter("options", NpgsqlDbType.Jsonb) { Value = JsonSerializer.Serialize(item.Options) });
                log.Parameters.AddWithValue("selected", (short)Math.Clamp(item.SelectedAnswer, 0, short.MaxValue));
                log.Parameters.AddWithValue("answer", (short)Math.Clamp(item.CorrectAnswer, 0, short.MaxValue));
                log.Parameters.AddWithValue("explanation", item.Explanation);
                log.Parameters.AddWithValue("correct", item.IsCorrect);
                log.Parameters.AddWithValue("seconds", Math.Max(0, item.TimeTakenSeconds));
                log.Parameters.AddWithValue("state", string.IsNullOrWhiteSpace(item.SelfReportedState) ? DBNull.Value : item.SelfReportedState);
                log.Parameters.AddWithValue("reported", string.IsNullOrWhiteSpace(item.SelfReportedState) ? DBNull.Value : started.AddSeconds(item.ElapsedSeconds));
                await log.ExecuteNonQueryAsync(ct);
            }
        }
        await transaction.CommitAsync(ct);
    }

    public async Task<IReadOnlyList<SessionEventContract>?> GetSessionEventsAsync(Guid userId, Guid sessionId, CancellationToken ct = default)
    {
        var events = new List<SessionEventContract>();
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var command = new NpgsqlCommand("SELECT l.question_index,l.is_correct,l.selected_answer,l.correct_answer,l.elapsed_seconds,l.question_prompt,l.options::text,l.explanation,l.time_taken_seconds,l.self_reported_state FROM session_logs l JOIN sessions s ON s.id=l.session_id WHERE s.id=@session AND s.user_id=@user ORDER BY l.question_index", connection);
        command.Parameters.AddWithValue("session", sessionId);
        command.Parameters.AddWithValue("user", userId);
        await using var reader = await command.ExecuteReaderAsync(ct);
        var found = false;
        while (await reader.ReadAsync(ct))
        {
            found = true;
            var options = reader.IsDBNull(6) ? [] : JsonSerializer.Deserialize<string[]>(reader.GetString(6)) ?? [];
            events.Add(new SessionEventContract(reader.GetInt16(0), reader.GetBoolean(1), reader.GetInt16(2), reader.GetInt16(3), reader.GetInt32(4), reader.IsDBNull(5) ? "" : reader.GetString(5), options, reader.IsDBNull(7) ? "" : reader.GetString(7), reader.IsDBNull(8) ? 0 : reader.GetInt32(8), reader.IsDBNull(9) ? "" : reader.GetString(9)));
        }
        if (found) return events;
        await reader.DisposeAsync();
        await using var check = new NpgsqlCommand("SELECT 1 FROM sessions WHERE id=@session AND user_id=@user", connection);
        check.Parameters.AddWithValue("session", sessionId);
        check.Parameters.AddWithValue("user", userId);
        return await check.ExecuteScalarAsync(ct) is null ? null : events;
    }

    public async Task<IReadOnlyList<ConditioningContract>> GetConditioningAsync(Guid userId, CancellationToken ct = default)
    {
        var entries = new List<ConditioningContract>();
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var command = new NpgsqlCommand("SELECT logged_on,sleep_hours,physical_activity_mins,mindfulness_mins,readiness_score FROM holistic_logs WHERE user_id=@user ORDER BY logged_on DESC LIMIT 365", connection);
        command.Parameters.AddWithValue("user", userId);
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct)) entries.Add(new ConditioningContract(reader.GetFieldValue<DateOnly>(0), reader.IsDBNull(1) ? null : reader.GetDecimal(1), reader.IsDBNull(2) ? null : reader.GetInt32(2), reader.IsDBNull(3) ? null : reader.GetInt32(3), ReadinessName(reader.IsDBNull(4) ? null : reader.GetInt16(4))));
        return entries;
    }

    public async Task SaveConditioningAsync(Guid userId, ConditioningContract entry, CancellationToken ct = default)
    {
        short? readiness = entry.Readiness switch { "Low" => 1, "Steady" => 3, "Ready" => 5, _ => null };
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var command = new NpgsqlCommand("INSERT INTO holistic_logs(user_id,logged_on,sleep_hours,physical_activity_mins,mindfulness_mins,readiness_score) VALUES(@user,@date,@sleep,@activity,@mindful,@readiness) ON CONFLICT(user_id,logged_on) DO UPDATE SET sleep_hours=EXCLUDED.sleep_hours,physical_activity_mins=EXCLUDED.physical_activity_mins,mindfulness_mins=EXCLUDED.mindfulness_mins,readiness_score=EXCLUDED.readiness_score", connection);
        command.Parameters.AddWithValue("user", userId);
        command.Parameters.AddWithValue("date", entry.Date);
        command.Parameters.AddWithValue("sleep", entry.SleepHours is null ? DBNull.Value : entry.SleepHours.Value);
        command.Parameters.AddWithValue("activity", entry.ActivityMinutes is null ? DBNull.Value : entry.ActivityMinutes.Value);
        command.Parameters.AddWithValue("mindful", entry.MindfulnessMinutes is null ? DBNull.Value : entry.MindfulnessMinutes.Value);
        command.Parameters.AddWithValue("readiness", readiness is null ? DBNull.Value : readiness.Value);
        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task DeletePracticeDataAsync(Guid userId, CancellationToken ct = default)
    {
        await using var connection = await source.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);
        await using (var sessions = new NpgsqlCommand("DELETE FROM sessions WHERE user_id=@id", connection, transaction))
        {
            sessions.Parameters.AddWithValue("id", userId);
            await sessions.ExecuteNonQueryAsync(ct);
        }
        await using (var habits = new NpgsqlCommand("DELETE FROM holistic_logs WHERE user_id=@id", connection, transaction))
        {
            habits.Parameters.AddWithValue("id", userId);
            await habits.ExecuteNonQueryAsync(ct);
        }
        await transaction.CommitAsync(ct);
    }

    private static UserRecord ReadUser(NpgsqlDataReader reader) => new(reader.GetGuid(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetInt16(5));
    private static string ReadinessName(short? score) => score switch { <= 2 => "Low", 3 or 4 => "Steady", >= 5 => "Ready", _ => "" };
}
