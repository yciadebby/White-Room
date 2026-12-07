# White Room

White Room is a C# Blazor WebAssembly training app on .NET 10. It pairs a browser client with an ASP.NET Core host and PostgreSQL account storage.

## Run locally

Requires the .NET 10 SDK and Docker Compose.

```powershell
Copy-Item .env.example .env
# Edit .env and set a local-only password before starting PostgreSQL.
docker compose up -d
$env:ConnectionStrings__WhiteRoom = "Host=localhost;Port=5432;Database=white_room;Username=white_room;Password=$((Get-Content .env | Select-String '^WHITE_ROOM_DB_PASSWORD=').Line.Split('=', 2)[1])"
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

The database password is not committed. Local Docker Compose reads `WHITE_ROOM_DB_PASSWORD` from `.env`; the host reads `ConnectionStrings__WhiteRoom` from its environment. Production should set `ConnectionStrings__WhiteRoom` and mail settings through a secret store. To enable reset emails, configure `Mail__Host`, `Mail__Port`, `Mail__UserName`, `Mail__Password`, and `Mail__From` through environment secrets. Do not reuse local credentials in production.

## Supabase and deployment status

The app is an ASP.NET Core hosted Blazor WebAssembly application. Deploy the `WhiteRoom` server to a .NET 10 host that supports HTTPS, and set `ConnectionStrings__WhiteRoom` there to the Supabase PostgreSQL connection string (use Supabase's server-side connection details). Apply `schema.sql` to that Supabase project before the first launch. The host serves the WASM assets and routes through the ASP.NET endpoint, so publish and deploy the host project rather than deploying `WhiteRoom.Client` as an independent static site.

This repository does not contain a Supabase project URL, database credential, or live deployment URL, and no live Supabase project or deployment has been configured. Do not put a Supabase database password or `service_role` key in the browser bundle. This application uses its own ASP.NET cookie authentication and server-side SQL API; it does not use the Supabase `anon` key or Supabase Auth. The schema enables RLS with no public policies, denying table access through the browser-facing Data API. The server-side database role bypasses RLS, so user ownership is enforced by the ASP.NET API and its user-scoped queries; per-user Supabase JWT policies are not wired into this custom-cookie auth model.

The account API uses same-origin secure cookies and rate limits account operations. Serve it over HTTPS. Do not expose the development PostgreSQL port or reset links publicly.

## Privacy and limits

Guest profiles and records stay in this browser's local storage. Signed-in sessions and wellness check-ins are stored in PostgreSQL for that account. Camera preview is off by default and the optional state timeline is self-reported; there is no facial, gaze, or emotion inference in this version. Scores and category trends describe this practice set and are not validated cognitive, psychological, or clinical measurements.

The supplied outline calls for facial/gaze tracking and emotion classification. Those inferences are intentionally excluded because this repository has no validated model or evidence that the output is reliable for individual users. The camera integration is a local preview only. The app does not provide clinical advice.
