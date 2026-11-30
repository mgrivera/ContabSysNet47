/*    
	  Jueves, 29 de Octubre de 2.026  -   v0.00.476.sql 
	  
	  Agregamos la columna UsuarioNombre a la tabla CompaniasYUsuarios 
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
ALTER TABLE dbo.CompaniasYUsuarios
	DROP CONSTRAINT FK_CompaniasYUsuarios_Companias
GO
ALTER TABLE dbo.Companias SET (LOCK_ESCALATION = TABLE)
GO
COMMIT
BEGIN TRANSACTION
GO
ALTER TABLE dbo.CompaniasYUsuarios
	DROP CONSTRAINT FK_CompaniasYUsuarios_aspnet_Users
GO
ALTER TABLE dbo.aspnet_Users SET (LOCK_ESCALATION = TABLE)
GO
COMMIT
BEGIN TRANSACTION
GO
CREATE TABLE dbo.Tmp_CompaniasYUsuarios
	(
	PK int NOT NULL IDENTITY (1, 1),
	Compania int NOT NULL,
	Usuario uniqueidentifier NULL,
	UsuarioNombre nvarchar(256) NULL
	)  ON [PRIMARY]
GO
ALTER TABLE dbo.Tmp_CompaniasYUsuarios SET (LOCK_ESCALATION = TABLE)
GO
SET IDENTITY_INSERT dbo.Tmp_CompaniasYUsuarios ON
GO
IF EXISTS(SELECT * FROM dbo.CompaniasYUsuarios)
	 EXEC('INSERT INTO dbo.Tmp_CompaniasYUsuarios (PK, Compania, Usuario)
		SELECT PK, Compania, Usuario FROM dbo.CompaniasYUsuarios WITH (HOLDLOCK TABLOCKX)')
GO
SET IDENTITY_INSERT dbo.Tmp_CompaniasYUsuarios OFF
GO
DROP TABLE dbo.CompaniasYUsuarios
GO
EXECUTE sp_rename N'dbo.Tmp_CompaniasYUsuarios', N'CompaniasYUsuarios', 'OBJECT' 
GO
ALTER TABLE dbo.CompaniasYUsuarios ADD CONSTRAINT
	PK_CompaniasYUsuarios PRIMARY KEY CLUSTERED 
	(
	PK
	) WITH( STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]

GO
ALTER TABLE dbo.CompaniasYUsuarios ADD CONSTRAINT
	FK_CompaniasYUsuarios_aspnet_Users FOREIGN KEY
	(
	Usuario
	) REFERENCES dbo.aspnet_Users
	(
	UserId
	) ON UPDATE  NO ACTION 
	 ON DELETE  CASCADE 
	
GO
ALTER TABLE dbo.CompaniasYUsuarios ADD CONSTRAINT
	FK_CompaniasYUsuarios_Companias FOREIGN KEY
	(
	Compania
	) REFERENCES dbo.Companias
	(
	Numero
	) ON UPDATE  NO ACTION 
	 ON DELETE  CASCADE 
	
GO
COMMIT

BEGIN TRANSACTION;
    DELETE FROM tVersionWeb;
    INSERT INTO tVersionWeb (VersionActual, Fecha) 
    VALUES ('v0.00.476', GETDATE());

	PRINT ''
	PRINT '------------------------------'
	PRINT 'Update to v0.00.476 successful'
	PRINT '------------------------------'
	PRINT ''

COMMIT;
GO -- Always end with a GO to ensure the batch is sent and finished.