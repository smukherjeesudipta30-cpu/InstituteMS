-- Avijan PreSchool: a child can be marked Inactive (and Active again) by the
-- PreSchool admin or receptionist.
--
-- Adds 'Inactive' to the allowed statuses. Existing children keep their status
-- (Active, Completed or Left); no row is changed. Idempotent.

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_PreSchoolStudent_Status'
           AND definition NOT LIKE '%Inactive%')
    ALTER TABLE dbo.PreSchoolStudent DROP CONSTRAINT CK_PreSchoolStudent_Status;

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_PreSchoolStudent_Status')
    ALTER TABLE dbo.PreSchoolStudent ADD CONSTRAINT CK_PreSchoolStudent_Status
        CHECK (Status IN ('Active', 'Completed', 'Left', 'Inactive'));

COMMIT TRANSACTION;
PRINT 'PreSchoolStudent.Status now allows Inactive.';
