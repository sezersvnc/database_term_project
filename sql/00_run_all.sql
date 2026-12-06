-- =============================================
-- Runs all scripts in order (SQLCMD mode).
-- SSMS: Query menu > SQLCMD Mode, then run.
-- Command line: sqlcmd -S localhost -E -i 00_run_all.sql
-- (run from this folder)
-- =============================================
:r 01_create_database.sql
:r 02_tables.sql
:r 03_indexes.sql
:r 04_triggers.sql
:r 05_views.sql
:r 06_stored_procedures.sql
:r 07_seed_data.sql
