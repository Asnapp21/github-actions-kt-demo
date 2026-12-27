-- 001_AddAuditColumns.sql
-- DbUp records executed scripts in the schemaversions table, so this runs once per database.
ALTER TABLE orders ADD COLUMN IF NOT EXISTS created_by  VARCHAR(100) NOT NULL DEFAULT 'system';
ALTER TABLE orders ADD COLUMN IF NOT EXISTS created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW();
ALTER TABLE orders ADD COLUMN IF NOT EXISTS modified_by VARCHAR(100);
ALTER TABLE orders ADD COLUMN IF NOT EXISTS modified_at TIMESTAMPTZ;
