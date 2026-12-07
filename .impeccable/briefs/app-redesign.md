# White Room app redesign

## Surface and mode

Whole app UI, including dashboard, challenge, history, conditioning, and privacy/settings. Operate.

## Users and purpose

Audience remains open. The current app supports people choosing self-directed browser practice across four reasoning categories. The core task is to choose a category and mode, answer questions, and review a session. Secondary tasks are reviewing personal history, keeping optional conditioning notes, and managing account and privacy settings.

## Approved direction

Annotated study workbook. Comp-first; the selected north-star image is `.impeccable/mocks/decision/pick-workbook.png`. A single practice sheet carries the path from choice through answer and review. Keep paper and ruled structure as interface grammar; keep text plain and controls accessible. Avoid exam scoring, rankings, and clinical cues.

## Required behavior and states

Preserve all existing client flows and backend contracts. Cover first use, loaded practice data, challenge setup, practice/timed/simulation modes, active and answered questions, feedback, completion and review, session history/timeline, optional self-reports, composure, conditioning form/table, guest and signed-in account states, password flows, camera off/on, data clearing, loading, validation, and errors.

## Success

People can locate and begin a practice session quickly, understand the selected mode and current status, review their own practice without reading it as a validated measure, and reach the remaining app tasks on desktop and mobile with keyboard and assistive technology.

## Content and constraints

Use only repository-backed feature copy and data. Do not invent audience claims, clinical language, statistics, testimonials, or new question content. Keep guest data local, account sync server-side, and camera preview opt-in and tab-local. Target WCAG 2.2 AA and reduced-motion support.
