# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

The target audience remains open. The current product supports people choosing self-directed reasoning practice; no age, occupation, exam, or professional goal has been established.

## Product Purpose

White Room provides practice questions across abstract reasoning, logic, applied psychology, and spatial reasoning. It saves practice sessions and lets people review their own results and routines. The intended success measure beyond completing and reviewing practice is undecided.

## Positioning

Competitive positioning is undecided. The current implementation combines adaptive question difficulty with practice, timed, and simulation modes, optional self-reports, and per-session review. No exclusive or validated advantage over other products has been established.

## Operating Context

White Room is used in a web browser. Guest profiles and records are stored in that browser's local storage. Signed-in sessions and conditioning check-ins sync to the user's account through the ASP.NET host and PostgreSQL. Camera preview is explicitly enabled by the user and stays local to the tab.

## Capabilities and Constraints

- Four practice categories: abstract reasoning, logic, applied psychology, and spatial reasoning.
- Practice, timed, and no-hint simulation modes; adaptive levels; answer review; elapsed time; optional per-question self-reports; composure check-ins; session history and analytics.
- Optional conditioning log for sleep, movement, mindfulness, and readiness.
- Account registration, cookie sign-in/sign-out, password changes, and one-time password reset links; signed-in practice and conditioning data sync to PostgreSQL.
- Users can clear practice data. The camera preview is off unless explicitly enabled; video is not recorded, uploaded, or analyzed.
- Scores and category trends describe this practice set. They are not validated cognitive, psychological, or clinical measures. The app does not provide clinical advice.
- Preserve the existing .NET 10 hosted Blazor WebAssembly and ASP.NET Core architecture, authentication, routes, APIs, database schema, and working interactions during UI work.
- Product audience, success measures, and competitive positioning remain undecided.

## Brand Commitments

The product name is White Room. No confirmed logo, visual identity, or voice guide is documented.

## Evidence on Hand

The repository contains the working application, question bank, account and session flows, and current desktop and mobile UI captures in `.taste-skill/final-desktop.png` and `.taste-skill/final-mobile.png`. No user research, testimonials, or validated measurement evidence is present. Do not invent any.

## Product Principles

- Keep practice voluntary and under the user's control.
- Describe results only as observations from this practice set.
- Make privacy behavior explicit, especially for account sync and camera access.
- Let users review their own practice and optional check-ins without assigning clinical meaning.

## Accessibility & Inclusion

The redesign should target WCAG 2.2 AA, with keyboard access, visible focus, readable responsive layouts, accessible labels and validation, sufficient contrast, and reduced-motion support.
