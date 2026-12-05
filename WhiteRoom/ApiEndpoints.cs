using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Net.Mail;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using Npgsql;
using WhiteRoom.Contracts;
using WhiteRoom.Services;

namespace WhiteRoom;

public static partial class ApiEndpoints
{
    public static void MapWhiteRoomApi(this WebApplication app)
    {
        var accounts = app.MapGroup("/api/account");
        accounts.MapPost("/register", Register).RequireRateLimiting("auth");
        accounts.MapPost("/login", Login).RequireRateLimiting("auth");
        accounts.MapPost("/logout", (Delegate)Logout).RequireAuthorization();
        accounts.MapGet("/me", Me).RequireAuthorization();
        accounts.MapPost("/change-password", ChangePassword).RequireAuthorization().RequireRateLimiting("auth");
        accounts.MapPost("/profile", UpdateProfile).RequireAuthorization();
        accounts.MapPost("/forgot-password", ForgotPassword).RequireRateLimiting("auth");
        accounts.MapPost("/reset-password", ResetPassword).RequireRateLimiting("auth");

        var data = app.MapGroup("/api/data").RequireAuthorization();
        data.MapGet("/sessions", GetSessions);
        data.MapPost("/sessions", SaveSession);
        data.MapGet("/sessions/{sessionId:guid}/events", GetSessionEvents);
        data.MapGet("/conditioning", GetConditioning);
        data.MapPost("/conditioning", SaveConditioning);
        data.MapDelete("", ClearData);
        app.MapGet("/api/health", async (DatabaseService database, CancellationToken ct) =>
        {
            await database.PingAsync(ct);
            return Results.Ok(new { status = "ok" });
        });
    }

    private static async Task<IResult> Register(RegisterRequest request, DatabaseService database, IPasswordHasher<UserRecord> hasher, HttpContext context, CancellationToken ct)
    {
        var username = request.UserName?.Trim() ?? "";
        var email = request.Email?.Trim() ?? "";
        var password = request.Password ?? "";
        if (!UsernamePattern().IsMatch(username)) return Results.BadRequest(new { message = "Use a 3–32 character username with letters, numbers, dots, underscores, or hyphens." });
        if (!ValidEmail(email)) return Results.BadRequest(new { message = "Enter a valid email address." });
        if (!StrongPassword(password)) return Results.BadRequest(new { message = "Use at least 12 characters with a letter and a number." });

        var seed = new UserRecord(Guid.Empty, username, email, "", username, 1);
        var hash = hasher.HashPassword(seed, password);
        try
        {
            var user = await database.CreateUserAsync(username, email, hash, ct);
            await SignIn(context, user, true);
            return Results.Ok(ToAccount(user));
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Results.Conflict(new { message = "That username or email is already registered." });
        }
    }

    private static async Task<IResult> Login(LoginRequest request, DatabaseService database, IPasswordHasher<UserRecord> hasher, HttpContext context, CancellationToken ct)
    {
        var email = request.Email?.Trim() ?? "";
        var password = request.Password ?? "";
        var user = await database.FindUserByEmailAsync(email, ct);
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
            return Results.Unauthorized();
        await SignIn(context, user, request.RememberMe);
        return Results.Ok(ToAccount(user));
    }

    private static async Task<IResult> Logout(HttpContext context)
    {
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Results.Ok(new { message = "Signed out." });
    }

    private static async Task<IResult> Me(ClaimsPrincipal principal, DatabaseService database, CancellationToken ct)
    {
        var user = await database.FindUserByIdAsync(UserId(principal), ct);
        return user is null ? Results.Unauthorized() : Results.Ok(ToAccount(user));
    }

    private static async Task<IResult> ChangePassword(ChangePasswordRequest request, ClaimsPrincipal principal, DatabaseService database, IPasswordHasher<UserRecord> hasher, HttpContext context, CancellationToken ct)
    {
        var user = await database.FindUserByIdAsync(UserId(principal), ct);
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword ?? "") == PasswordVerificationResult.Failed)
            return Results.BadRequest(new { message = "The current password was not accepted." });
        var newPassword = request.NewPassword ?? "";
        if (!StrongPassword(newPassword)) return Results.BadRequest(new { message = "Use at least 12 characters with a letter and a number." });
        await database.UpdatePasswordAsync(user.Id, hasher.HashPassword(user, newPassword), ct);
        await SignIn(context, user with { PasswordHash = "" }, true);
        return Results.Ok(new { message = "Password changed." });
    }

    private static async Task<IResult> UpdateProfile(UpdateProfileRequest request, ClaimsPrincipal principal, DatabaseService database, CancellationToken ct)
    {
        var name = request.DisplayName?.Trim() ?? "";
        if (name.Length is < 1 or > 32) return Results.BadRequest(new { message = "Display name must contain 1–32 characters." });
        await database.UpdateDisplayNameAsync(UserId(principal), name, ct);
        return Results.Ok(new { displayName = name });
    }

    private static async Task<IResult> ForgotPassword(ForgotPasswordRequest request, DatabaseService database, PasswordResetMailer mailer, IConfiguration configuration, ILoggerFactory loggerFactory, HttpContext context, CancellationToken ct)
    {
        const string genericMessage = "If an account matches that email, password reset instructions have been sent.";
        var email = request.Email?.Trim() ?? "";
        if (!ValidEmail(email)) return Results.Ok(new { message = genericMessage });
        var user = await database.FindUserByEmailAsync(email, ct);
        if (user is null) return Results.Ok(new { message = genericMessage });

        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        await database.SaveResetTokenAsync(user.Id, tokenHash, DateTime.UtcNow.AddMinutes(30), ct);
        var resetUrl = $"{context.Request.Scheme}://{context.Request.Host}/?reset={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(user.Email)}";
        try
        {
            var sent = await mailer.SendAsync(user.Email, resetUrl, ct);
            if (!sent && configuration.GetValue<bool>("Development:ShowResetLinks"))
                loggerFactory.CreateLogger("PasswordReset").LogWarning("Development password reset link for {Email}: {ResetUrl}", user.Email, resetUrl);
        }
        catch (Exception ex) when (ex is SmtpException or InvalidOperationException)
        {
            loggerFactory.CreateLogger("PasswordReset").LogError("Could not send password reset email for account {UserId}.", user.Id);
        }
        return Results.Ok(new { message = genericMessage });
    }

    private static async Task<IResult> ResetPassword(ResetPasswordRequest request, DatabaseService database, IPasswordHasher<UserRecord> hasher, CancellationToken ct)
    {
        if (!ValidEmail(request.Email ?? "") || string.IsNullOrWhiteSpace(request.Token) || !StrongPassword(request.NewPassword ?? ""))
            return Results.BadRequest(new { message = "The reset link or new password is invalid." });
        var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.Token)));
        var email = request.Email!;
        var newPassword = request.NewPassword!;
        var user = await database.FindUserByEmailAsync(email, ct);
        if (user is null) return Results.BadRequest(new { message = "The reset link is invalid or has expired." });
        var hash = hasher.HashPassword(user, newPassword);
        var updated = await database.ResetPasswordAsync(email, tokenHash, hash, ct);
        return updated ? Results.Ok(new { message = "Password reset. You can now sign in." }) : Results.BadRequest(new { message = "The reset link is invalid or has expired." });
    }

    private static async Task<IResult> GetSessions(ClaimsPrincipal principal, DatabaseService database, CancellationToken ct) => Results.Ok(await database.GetSessionsAsync(UserId(principal), ct));

    private static async Task<IResult> SaveSession(SessionContract session, ClaimsPrincipal principal, DatabaseService database, CancellationToken ct)
    {
        if (!Guid.TryParse(session.Id, out _) || !QuestionBankCategories.Contains(session.Category) || !new[] { "Practice", "Timed", "Simulation" }.Contains(session.Mode) || session.Score is < 0 or > 100 || session.Accuracy is < 0 or > 100 || session.Events is null || session.Events.Count > 100)
            return Results.BadRequest(new { message = "The session data is invalid." });
        if (session.Events.Any(e => e.QuestionIndex < 1 || e.TimeTakenSeconds < 0 || e.ElapsedSeconds < 0 || e.QuestionPrompt?.Length > 500 || e.Explanation?.Length > 1000 || e.Options is null || e.Options.Length is < 2 or > 8 || e.SelectedAnswer < 0 || e.SelectedAnswer >= e.Options.Length || e.CorrectAnswer < 0 || e.CorrectAnswer >= e.Options.Length || !new[] { "", "Neutral", "Focused", "Stressed", "Confused" }.Contains(e.SelfReportedState)))
            return Results.BadRequest(new { message = "The session timeline contains invalid data." });
        await database.SaveSessionAsync(UserId(principal), session, ct);
        return Results.Ok(session);
    }

    private static async Task<IResult> GetSessionEvents(Guid sessionId, ClaimsPrincipal principal, DatabaseService database, CancellationToken ct)
    {
        var events = await database.GetSessionEventsAsync(UserId(principal), sessionId, ct);
        return events is null ? Results.NotFound() : Results.Ok(events);
    }

    private static async Task<IResult> GetConditioning(ClaimsPrincipal principal, DatabaseService database, CancellationToken ct) => Results.Ok(await database.GetConditioningAsync(UserId(principal), ct));

    private static async Task<IResult> SaveConditioning(ConditioningContract entry, ClaimsPrincipal principal, DatabaseService database, CancellationToken ct)
    {
        if (entry.SleepHours is < 0 or > 24 || entry.ActivityMinutes is < 0 or > 1440 || entry.MindfulnessMinutes is < 0 or > 1440 || !new[] { "", "Low", "Steady", "Ready" }.Contains(entry.Readiness))
            return Results.BadRequest(new { message = "The check-in data is invalid." });
        await database.SaveConditioningAsync(UserId(principal), entry, ct);
        return Results.Ok(new { message = "Check-in saved." });
    }

    private static async Task<IResult> ClearData(ClaimsPrincipal principal, DatabaseService database, CancellationToken ct)
    {
        await database.DeletePracticeDataAsync(UserId(principal), ct);
        return Results.Ok(new { message = "Practice history cleared." });
    }

    private static Guid UserId(ClaimsPrincipal principal) => Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private static object ToAccount(UserRecord user) => new { username = user.Username, email = user.Email, displayName = user.DisplayName, currentTier = user.CurrentTier };
    private static bool ValidEmail(string email) { try { return email.Length <= 254 && new MailAddress(email).Address == email; } catch { return false; } }
    private static bool StrongPassword(string password) => password.Length is >= 12 and <= 256 && password.Any(char.IsLetter) && password.Any(char.IsDigit);
    private static async Task SignIn(HttpContext context, UserRecord user, bool remember)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.Username), new Claim(ClaimTypes.Email, user.Email) };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = remember, AllowRefresh = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(remember ? 14 : 1) });
    }
    private static readonly string[] QuestionBankCategories = ["Abstract", "Logic", "Psychology", "Spatial"];

    [GeneratedRegex("^[\\p{L}\\p{N}_.-]{3,32}$", RegexOptions.CultureInvariant)]
    private static partial Regex UsernamePattern();
}
