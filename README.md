# White Room

White Room is a C# Blazor WebAssembly training app on .NET 10. It pairs a browser client with an ASP.NET Core host and PostgreSQL account storage.

## Run locally

Requires the .NET 10 SDK and Docker Compose.

```powershell
docker compose up -d
dotnet run --project WhiteRoom
```

Open the HTTPS URL printed by ASP.NET Core. The PostgreSQL container loads `schema.sql` when its volume is first created. In Development, password reset links are printed in the host console when SMTP is not configured.

## Included features

- White Room dashboard with practice score, category radar, score trajectory, tier, streak, and suggested focus.
- Challenge Room with abstract, logic, applied psychology, and spatial question sets; generated abstract sequence questions; adaptive levels; practice, timed, and no-hint simulation modes.
- Answer review, elapsed time, voluntary per-question self-reported state, composure check-in, session timeline, history, and analytics.
- Conditioning log for sleep, movement, mindfulness, and readiness.
- Account registration, secure password hashing, cookie sign-in/sign-out, password change, and one-time password reset links.
- Authenticated session and conditioning sync to PostgreSQL, plus clear-practice-data controls.
- Explicitly enabled local camera preview. Video is not recorded, uploaded, or analyzed.

## Configuration

Development uses the local-only connection string in `WhiteRoom/appsettings.Development.json`. Production should set `ConnectionStrings__WhiteRoom` through a secret store. To enable production reset emails, configure `Mail__Host`, `Mail__Port`, `Mail__UserName`, `Mail__Password`, and `Mail__From` through environment secrets. Do not reuse the local development database password in production.

The account API uses same-origin secure cookies and rate limits account operations. Serve it over HTTPS. Do not expose the development PostgreSQL port or reset links publicly.

## Privacy and limits

Guest profiles and records stay in this browser's local storage. Signed-in sessions and wellness check-ins are stored in PostgreSQL for that account. Camera preview is off by default and the optional state timeline is self-reported; there is no facial, gaze, or emotion inference in this version. Scores and category trends describe this practice set and are not validated cognitive, psychological, or clinical measurements.

The supplied outline calls for facial/gaze tracking and emotion classification. Those inferences are intentionally excluded because this repository has no validated model or evidence that the output is reliable for individual users. The camera integration is a local preview only. The app does not provide clinical advice.
