-- Edunova - Impulsando tu futuro.
-- Instalacion inicial de la base de datos.
-- Ejecutar en una instancia de SQL Server con permisos de creacion.
-- No contiene datos personales ni credenciales.

USE [master];
GO

IF DB_ID(N'RegistroParticipantesDB') IS NULL
BEGIN
    CREATE DATABASE [RegistroParticipantesDB];
END;
GO

USE [RegistroParticipantesDB];
GO

-- Evita modificar una instalacion existente.
IF OBJECT_ID(N'dbo.Cursos', N'U') IS NOT NULL
   OR OBJECT_ID(N'dbo.Participantes', N'U') IS NOT NULL
   OR OBJECT_ID(N'dbo.Inscripciones', N'U') IS NOT NULL
BEGIN
    PRINT N'Ya existen tablas de Edunova. No se realizaron cambios.';
END
ELSE
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        CREATE TABLE dbo.Cursos (
            Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
            Nombre nvarchar(50) NOT NULL,
            CONSTRAINT UQ_Cursos_Nombre UNIQUE (Nombre)
        );

        CREATE TABLE dbo.Participantes (
            Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
            Nombre nvarchar(50) NOT NULL,
            Apellido nvarchar(50) NOT NULL,
            EDAD int NOT NULL
        );

        CREATE TABLE dbo.Inscripciones (
            Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
            ParticipanteId int NOT NULL,
            CursoId int NOT NULL,
            CONSTRAINT FK_Inscripciones_Participantes
                FOREIGN KEY (ParticipanteId) REFERENCES dbo.Participantes(Id),
            CONSTRAINT FK_Inscripciones_Cursos
                FOREIGN KEY (CursoId) REFERENCES dbo.Cursos(Id)
        );

        SET IDENTITY_INSERT dbo.Cursos ON;
        INSERT INTO dbo.Cursos (Id, Nombre)
        VALUES (1, N'Informatica'),
               (2, N'Gastronomia'),
               (3, N'Turismo'),
               (4, N'Refrigeración');
        SET IDENTITY_INSERT dbo.Cursos OFF;

        COMMIT TRANSACTION;
        PRINT N'Base de datos Edunova preparada correctamente.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
