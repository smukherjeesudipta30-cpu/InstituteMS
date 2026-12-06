-- Avijan PreSchool: monthly fees start from the session, not from an early joining date.
--
-- Monthly fees were charged from the month a child joined. Children admitted in
-- November and December 2026 for the session starting January 2027 were shown
-- November and December as overdue. PreSchoolSetting.FeesStartMonth is the first
-- month fees are charged for: a child who joined before it is billed from it; a
-- child who joins later is billed from their joining month, as before.
--
-- The session starts in January 2027, so it is set to 2027-01-01 when not set yet.
-- It can be changed later on the PreSchool Settings screen. Idempotent.

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.PreSchoolSetting', 'FeesStartMonth') IS NULL
    ALTER TABLE dbo.PreSchoolSetting ADD FeesStartMonth DATE NULL;

COMMIT TRANSACTION;
GO

UPDATE dbo.PreSchoolSetting
SET    FeesStartMonth = '2027-01-01'
WHERE  FeesStartMonth IS NULL;

PRINT CONCAT('Fees start month set on ', @@ROWCOUNT, ' settings row(s).');
GO
