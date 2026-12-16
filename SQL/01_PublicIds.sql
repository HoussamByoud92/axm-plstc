-- SI Plastique - public UUIDs, phase 1 (DeclarantPortal activity detail pages)
-- SQL Server 2012+. Run in the actual application database, first in preproduction.
-- Full backup first; execute during a maintenance window; may lock both tables.
-- No existing integer PK/FK, InstanceId, workflow, or data is replaced.
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF OBJECT_ID(N'dbo.Operators', N'U') IS NULL OR OBJECT_ID(N'dbo.PBagConsumers', N'U') IS NULL
        THROW 50001, 'Wrong database or incompatible schema.', 1;
    IF COL_LENGTH(N'dbo.Operators', N'Id') <> 4 OR COL_LENGTH(N'dbo.PBagConsumers', N'Id') <> 4
       OR COL_LENGTH(N'dbo.Operators', N'CodeDeclarant') <> 4 OR COL_LENGTH(N'dbo.PBagConsumers', N'CodeDeclarant') <> 4
       OR COL_LENGTH(N'dbo.Operators', N'Id') IS NULL OR COL_LENGTH(N'dbo.PBagConsumers', N'Id') IS NULL
       OR COL_LENGTH(N'dbo.Operators', N'CodeDeclarant') IS NULL OR COL_LENGTH(N'dbo.PBagConsumers', N'CodeDeclarant') IS NULL
        THROW 50002, 'Expected integer keys/owner columns are missing or incompatible.', 1;
    IF COL_LENGTH(N'dbo.Operators', N'PublicId') IS NOT NULL OR COL_LENGTH(N'dbo.PBagConsumers', N'PublicId') IS NOT NULL
        THROW 50003, 'PublicId already exists; verify previous migration, do not rerun blindly.', 1;
    ALTER TABLE dbo.Operators ADD PublicId uniqueidentifier NOT NULL
        CONSTRAINT DF_Operators_PublicId DEFAULT (NEWID()) WITH VALUES;
    ALTER TABLE dbo.PBagConsumers ADD PublicId uniqueidentifier NOT NULL
        CONSTRAINT DF_PBagConsumers_PublicId DEFAULT (NEWID()) WITH VALUES;
    EXEC(N'CREATE UNIQUE NONCLUSTERED INDEX UX_Operators_PublicId ON dbo.Operators(PublicId);');
    EXEC(N'CREATE UNIQUE NONCLUSTERED INDEX UX_PBagConsumers_PublicId ON dbo.PBagConsumers(PublicId);');
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
-- Expected: no NULL or duplicate UUID; both counts match existing row counts.
EXEC(N'SELECT COUNT_BIG(*) AS Total, COUNT_BIG(PublicId) AS WithPublicId FROM dbo.Operators;');
EXEC(N'SELECT COUNT_BIG(*) AS Total, COUNT_BIG(PublicId) AS WithPublicId FROM dbo.PBagConsumers;');
-- Rollback of application: restore previous secured source/configuration; leave additive columns intact.
-- Do not drop columns or regenerate public IDs while the new app is deployed.
