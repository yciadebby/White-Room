-- PostgreSQL schema for White Room. Apply this file before starting the host.
CREATE EXTENSION IF NOT EXISTS pgcrypto;

CREATE TABLE IF NOT EXISTS users (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  username text NOT NULL CHECK (length(username) BETWEEN 2 AND 32),
  email text NOT NULL,
  password_hash text NOT NULL,
  display_name text NOT NULL DEFAULT '',
  current_tier smallint NOT NULL DEFAULT 1 CHECK (current_tier BETWEEN 1 AND 10),
  created_at timestamptz NOT NULL DEFAULT now(),
  updated_at timestamptz NOT NULL DEFAULT now()
);
CREATE UNIQUE INDEX IF NOT EXISTS users_username_lower_uq ON users (lower(username));
CREATE UNIQUE INDEX IF NOT EXISTS users_email_lower_uq ON users (lower(email));

CREATE TABLE IF NOT EXISTS password_reset_tokens (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id uuid NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  token_hash text NOT NULL UNIQUE,
  expires_at timestamptz NOT NULL,
  created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS puzzles (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  content_key text NOT NULL UNIQUE,
  category text NOT NULL CHECK (category IN ('Abstract','Logic','Psychology','Spatial')),
  difficulty_level smallint NOT NULL CHECK (difficulty_level BETWEEN 1 AND 10),
  content_payload jsonb NOT NULL,
  correct_answer jsonb NOT NULL,
  expected_time_seconds integer CHECK (expected_time_seconds > 0),
  source_kind text NOT NULL DEFAULT 'curated' CHECK (source_kind IN ('curated','procedural')),
  created_at timestamptz NOT NULL DEFAULT now()
);

INSERT INTO puzzles(content_key,category,difficulty_level,content_payload,correct_answer,expected_time_seconds,source_kind) VALUES
  ('starter-abstract-01','Abstract',1,'{"prompt":"What number comes next? 2, 6, 12, 20, 30, ?","options":["36","40","42","44"]}'::jsonb,'{"index":2}'::jsonb,45,'curated'),
  ('starter-logic-01','Logic',1,'{"prompt":"All norps are blue. Which statement must be true?","options":["All norps are round.","Some norps are round.","All norps are blue.","No blue things are norps."]}'::jsonb,'{"index":2}'::jsonb,45,'curated'),
  ('starter-psychology-01','Psychology',1,'{"prompt":"A teammate disagrees with your plan. What is a useful first response?","options":["Repeat your case more forcefully.","Ask what concern matters most to them.","End the discussion.","Assume they did not understand."]}'::jsonb,'{"index":1}'::jsonb,60,'curated'),
  ('starter-spatial-01','Spatial',1,'{"prompt":"A 3-unit by 5-unit rectangle has what perimeter?","options":["8","15","16","30"]}'::jsonb,'{"index":2}'::jsonb,45,'curated')
ON CONFLICT(content_key) DO NOTHING;

CREATE TABLE IF NOT EXISTS sessions (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id uuid NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  category text NOT NULL CHECK (category IN ('Abstract','Logic','Psychology','Spatial')),
  mode text NOT NULL CHECK (mode IN ('Practice','Timed','Simulation')),
  cv_enabled boolean NOT NULL DEFAULT false,
  total_score smallint NOT NULL DEFAULT 0 CHECK (total_score BETWEEN 0 AND 100),
  accuracy smallint NOT NULL DEFAULT 0 CHECK (accuracy BETWEEN 0 AND 100),
  composure_score smallint CHECK (composure_score BETWEEN 1 AND 5),
  question_count smallint NOT NULL DEFAULT 0 CHECK (question_count >= 0),
  correct_count smallint NOT NULL DEFAULT 0 CHECK (correct_count >= 0),
  duration_seconds integer NOT NULL DEFAULT 0 CHECK (duration_seconds >= 0),
  started_at timestamptz NOT NULL DEFAULT now(),
  completed_at timestamptz
);
CREATE INDEX IF NOT EXISTS sessions_user_recent_idx ON sessions (user_id, started_at DESC);

CREATE TABLE IF NOT EXISTS session_logs (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  session_id uuid NOT NULL REFERENCES sessions(id) ON DELETE CASCADE,
  puzzle_id uuid REFERENCES puzzles(id) ON DELETE SET NULL,
  question_index smallint NOT NULL CHECK (question_index > 0),
  elapsed_seconds integer NOT NULL DEFAULT 0 CHECK (elapsed_seconds >= 0),
  question_prompt text NOT NULL DEFAULT '',
  options jsonb NOT NULL DEFAULT '[]'::jsonb,
  selected_answer smallint NOT NULL DEFAULT 0,
  correct_answer smallint NOT NULL DEFAULT 0,
  explanation text NOT NULL DEFAULT '',
  is_correct boolean NOT NULL,
  time_taken_seconds integer CHECK (time_taken_seconds >= 0),
  self_reported_state text CHECK (self_reported_state IN ('Neutral','Focused','Stressed','Confused') OR self_reported_state IS NULL),
  state_reported_at timestamptz,
  created_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE (session_id, question_index)
);
CREATE INDEX IF NOT EXISTS session_logs_session_idx ON session_logs (session_id, created_at);

CREATE TABLE IF NOT EXISTS holistic_logs (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id uuid NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  logged_on date NOT NULL,
  sleep_hours numeric(4,1) CHECK (sleep_hours BETWEEN 0 AND 24),
  physical_activity_mins integer CHECK (physical_activity_mins BETWEEN 0 AND 1440),
  mindfulness_mins integer CHECK (mindfulness_mins BETWEEN 0 AND 1440),
  readiness_score smallint CHECK (readiness_score BETWEEN 1 AND 5),
  created_at timestamptz NOT NULL DEFAULT now(),
  UNIQUE (user_id, logged_on)
);

-- Browser-facing Supabase Data API roles receive no table access by default.
-- The application uses its authenticated ASP.NET API and a server-only
-- PostgreSQL connection; no anon/authenticated policies are needed for it.
ALTER TABLE users ENABLE ROW LEVEL SECURITY;
ALTER TABLE password_reset_tokens ENABLE ROW LEVEL SECURITY;
ALTER TABLE puzzles ENABLE ROW LEVEL SECURITY;
ALTER TABLE sessions ENABLE ROW LEVEL SECURITY;
ALTER TABLE session_logs ENABLE ROW LEVEL SECURITY;
ALTER TABLE holistic_logs ENABLE ROW LEVEL SECURITY;
