/*    
	  Viernes, 13 de Noviembre de 2.026  -   v0.00.477.sql 
	  
	  Agregamos las tablas para el registro de las 'plantillas' de asientos contables 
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
ALTER TABLE dbo.CentrosCosto SET (LOCK_ESCALATION = TABLE)
GO
COMMIT
BEGIN TRANSACTION
GO
ALTER TABLE dbo.TiposDeAsiento SET (LOCK_ESCALATION = TABLE)
GO
COMMIT
BEGIN TRANSACTION
GO
CREATE TABLE dbo.AsientosPlantillas
	(
	Id int NOT NULL IDENTITY (1, 1),
	Nombre nvarchar(50) NOT NULL,
	Descripcion nvarchar(250) NOT NULL,
	MonedaId int NOT NULL,
	TipoId nvarchar(6) NOT NULL
	)  ON [PRIMARY]
GO
ALTER TABLE dbo.AsientosPlantillas ADD CONSTRAINT
	PK_AsientosPlantillas PRIMARY KEY CLUSTERED 
	(
	Id
	) WITH( STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]

GO
ALTER TABLE dbo.AsientosPlantillas ADD CONSTRAINT
	FK_AsientosPlantillas_Monedas FOREIGN KEY
	(
	MonedaId
	) REFERENCES dbo.Monedas
	(
	Moneda
	) ON UPDATE  NO ACTION 
	 ON DELETE  NO ACTION 
	
GO
ALTER TABLE dbo.AsientosPlantillas ADD CONSTRAINT
	FK_AsientosPlantillas_TiposDeAsiento FOREIGN KEY
	(
	TipoId
	) REFERENCES dbo.TiposDeAsiento
	(
	Tipo
	) ON UPDATE  NO ACTION 
	 ON DELETE  NO ACTION 
	
GO
ALTER TABLE dbo.AsientosPlantillas SET (LOCK_ESCALATION = TABLE)
GO
COMMIT
BEGIN TRANSACTION
GO
CREATE TABLE dbo.AsientosPlantillasPartidas
	(
	Id int NOT NULL IDENTITY (1, 1),
	PlantillaId int NOT NULL,
	Numero smallint NOT NULL,
	CuentaContable nchar(25) NOT NULL,
	CuentaContableNombre nvarchar(60) NOT NULL,
	Descripcion nvarchar(300) NOT NULL,
	Referencia nvarchar(20) NULL,
	CentroCostoId int NULL,
	Debe money NULL,
	Haber money NULL
	)  ON [PRIMARY]
GO
ALTER TABLE dbo.AsientosPlantillasPartidas ADD CONSTRAINT
	PK_AsientosPlantillasPartidas PRIMARY KEY CLUSTERED 
	(
	Id
	) WITH( STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]

GO
ALTER TABLE dbo.AsientosPlantillasPartidas ADD CONSTRAINT
	FK_AsientosPlantillasPartidas_AsientosPlantillas FOREIGN KEY
	(
	PlantillaId
	) REFERENCES dbo.AsientosPlantillas
	(
	Id
	) ON UPDATE  NO ACTION 
	 ON DELETE  CASCADE 
	
GO
ALTER TABLE dbo.AsientosPlantillasPartidas ADD CONSTRAINT
	FK_AsientosPlantillasPartidas_CentrosCosto FOREIGN KEY
	(
	CentroCostoId
	) REFERENCES dbo.CentrosCosto
	(
	CentroCosto
	) ON UPDATE  NO ACTION 
	 ON DELETE  NO ACTION 
	
GO
ALTER TABLE dbo.AsientosPlantillasPartidas SET (LOCK_ESCALATION = TABLE)
GO
COMMIT

BEGIN TRANSACTION;
    DELETE FROM tVersionWeb;
    INSERT INTO tVersionWeb (VersionActual, Fecha) 
    VALUES ('v0.00.477', GETDATE());

	PRINT ''
	PRINT '------------------------------'
	PRINT 'Update to v0.00.477 successful'
	PRINT '------------------------------'
	PRINT ''

COMMIT;
GO -- Always end with a GO to ensure the batch is sent and finished.