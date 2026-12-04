-- Avijan PreSchool: school bags are prepared by Avijan itself.
--
-- Until now every store delivery was recorded as bought from My Chhota School,
-- so school bags added to what the PreSchool owed them. Bags are Avijan's own,
-- so their payment does not go to My Chhota School: bag stock already received
-- is re-tagged with Avijan PreSchool as the supplier, which takes it out of the
-- amount owed. New bag stock is tagged this way by the application.
--
-- Idempotent: only bag deliveries still tagged My Chhota School (or untagged) change.

SET XACT_ABORT ON;
BEGIN TRANSACTION;

UPDATE m
SET    m.Supplier = N'Avijan PreSchool'
FROM   dbo.PreSchoolStoreMovement m
JOIN   dbo.PreSchoolStoreItem i ON i.Id = m.ItemId
WHERE  m.Kind = 'In'
  AND  LTRIM(RTRIM(i.Name)) = N'School Bag'
  AND  (m.Supplier IS NULL OR m.Supplier = N'My Chhota School');

PRINT CONCAT('School bag deliveries re-tagged as Avijan PreSchool: ', @@ROWCOUNT);

COMMIT TRANSACTION;
