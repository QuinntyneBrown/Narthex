-- Provisioned once, at first container init, as the postgres superuser (the schema owner).
--
-- The role split is what makes PostgreSQL row-level security real: a table OWNER bypasses RLS even when
-- FORCE ROW LEVEL SECURITY and policies are present. So the application must connect as a non-owner,
-- non-BYPASSRLS role.
--
--   narthex_app    - runtime login role for ordinary request handling. NOSUPERUSER, NOBYPASSRLS, owns nothing.
--                    Row-level security genuinely confines it to its workspace (L2-024).
--   narthex_system - login role for background jobs (materialization, reminders) and the anonymous
--                    invite-preview read: the two paths that legitimately run across workspaces. BYPASSRLS,
--                    used ONLY via the dedicated NarthexSystem connection string, never for request handling.
--
-- Passwords here are dev-only; production resolves them from Key Vault (L2-031).

CREATE ROLE narthex_app    WITH LOGIN PASSWORD 'narthex_app'    NOSUPERUSER NOBYPASSRLS NOCREATEDB NOCREATEROLE;
CREATE ROLE narthex_system WITH LOGIN PASSWORD 'narthex_system' NOSUPERUSER BYPASSRLS   NOCREATEDB NOCREATEROLE;

GRANT CONNECT ON DATABASE narthex TO narthex_app, narthex_system;
GRANT USAGE ON SCHEMA public TO narthex_app, narthex_system;

-- Tables/sequences are created later by EF migrations, run as postgres. Default privileges ensure the app
-- roles automatically receive DML rights on those future objects.
ALTER DEFAULT PRIVILEGES FOR ROLE postgres IN SCHEMA public
  GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO narthex_app, narthex_system;
ALTER DEFAULT PRIVILEGES FOR ROLE postgres IN SCHEMA public
  GRANT USAGE, SELECT ON SEQUENCES TO narthex_app, narthex_system;
