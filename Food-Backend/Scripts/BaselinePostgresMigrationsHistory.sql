-- =============================================================================
-- EF Core: baseline an existing PostgreSQL database (tables already exist)
-- =============================================================================
-- Symptom: Update-Database fails with "relation \"Users\" already exists" because
-- __EFMigrationsHistory is empty so EF tries to re-apply the first migration.
--
-- Before running:
--   1. Backup the database.
--   2. Confirm your schema matches the current model (Notifications table, etc.).
--
-- Then run this script in pgAdmin / psql against your app database, and run
-- Update-Database again (it should apply zero or only truly new migrations).
-- =============================================================================

CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId"    character varying(150) NOT NULL,
    "ProductVersion" character varying(32)  NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

-- Stamp migrations in the same order as: dotnet ef migrations list
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES
    ('20260328050224_initial', '8.0.0'),
    ('20260328052400_initial1', '8.0.0'),
    ('20260328052430_AddNotificationsTable', '8.0.0'),
    ('20260328061008_initial11', '8.0.0')
ON CONFLICT ("MigrationId") DO NOTHING;
