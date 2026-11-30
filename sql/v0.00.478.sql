/*    
	  Lunes, 23 de Noviembre de 2.026  -   v0.00.478.sql 
	  
	  Agregamos la columna MonedaId a la tabla TiposDeAsiento 
*/

BEGIN TRANSACTION
SET QUOTED_IDENTIFIER ON
SET ARITHABORT ON
SET NUMERIC_ROUNDABORT OFF
SET CONCAT_NULL_YIELDS_NULL ON
SET ANSI_NULLS ON
SET ANSI_PADDING ON
SET ANSI_WARNINGS ON
COMMIT
BEGIN TRANSACTION
GO
ALTER TABLE dbo.Monedas SET (LOCK_ESCALATION = TABLE)
GO
COMMIT
BEGIN TRANSACTION
GO
ALTER TABLE dbo.TiposDeAsiento ADD
	MonedaId int NULL
GO
ALTER TABLE dbo.TiposDeAsiento ADD CONSTRAINT
	FK_TiposDeAsiento_Monedas FOREIGN KEY
	(
	MonedaId
	) REFERENCES dbo.Monedas
	(
	Moneda
	) ON UPDATE  NO ACTION 
	 ON DELETE  NO ACTION 
	
GO
ALTER TABLE dbo.TiposDeAsiento SET (LOCK_ESCALATION = TABLE)
GO
COMMIT

BEGIN TRANSACTION;
    DELETE FROM tVersionWeb;
    INSERT INTO tVersionWeb (VersionActual, Fecha) 
    VALUES ('v0.00.478', GETDATE());

	PRINT ''
	PRINT '------------------------------'
	PRINT 'Update to v0.00.478 successful'
	PRINT '------------------------------'
	PRINT ''

COMMIT;
GO -- Always end with a GO to ensure the batch is sent and finished.