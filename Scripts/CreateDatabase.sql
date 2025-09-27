-- Script idempotente para crear la estructura de la base de datos
-- Desarrollo y Arquitectura de Software - TP3 Ejercicio 6

USE master;
GO

-- Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'UaiDasTpn3Ej6')
BEGIN
    CREATE DATABASE UaiDasTpn3Ej6;
END
GO

USE UaiDasTpn3Ej6;
GO

-- Eliminar constraints existentes si existen para recrearlas con CASCADE
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Jugador_Bando')
BEGIN
    ALTER TABLE [dbo].[Jugador] DROP CONSTRAINT FK_Jugador_Bando;
END
GO

IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Juego_Jugador')
BEGIN
    ALTER TABLE [dbo].[Juego] DROP CONSTRAINT FK_Juego_Jugador;
END
GO

IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_JuegoJugadores_Juego')
BEGIN
    ALTER TABLE [dbo].[Juego_Jugadores] DROP CONSTRAINT FK_JuegoJugadores_Juego;
END
GO

IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_JuegoJugadores_Jugador')
BEGIN
    ALTER TABLE [dbo].[Juego_Jugadores] DROP CONSTRAINT FK_JuegoJugadores_Jugador;
END
GO

-- Crear tabla Bando
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Bando]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Bando] (
        [Cod_Bando] INT IDENTITY(1,1) PRIMARY KEY,
        [Nombre] NVARCHAR(100) NOT NULL UNIQUE,
        [FechaCreacion] DATETIME2 DEFAULT GETDATE(),
        [Activo] BIT DEFAULT 1
    );
END
GO

-- Crear tabla Jugador
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Jugador]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Jugador] (
        [Cod_Jugador] INT IDENTITY(1,1) PRIMARY KEY,
        [Nombre] NVARCHAR(50) NOT NULL,
        [Apellido] NVARCHAR(50) NOT NULL,
        [Cod_Bando] INT NOT NULL,
        [FechaRegistro] DATETIME2 DEFAULT GETDATE(),
        [Activo] BIT DEFAULT 1
    );
END
GO

-- Crear tabla Juego
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Juego]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Juego] (
        [Cod_Juego] INT IDENTITY(1,1) PRIMARY KEY,
        [Nombre] NVARCHAR(100) NOT NULL,
        [Descripcion] NVARCHAR(500),
        [Cod_Jugador] INT, -- Jugador creador/administrador del juego
        [FechaCreacion] DATETIME2 DEFAULT GETDATE(),
        [Activo] BIT DEFAULT 1
    );
END
GO

-- Crear tabla intermedia Juego_Jugadores
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Juego_Jugadores]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Juego_Jugadores] (
        [Cod_Juego] INT NOT NULL,
        [Cod_Jugador] INT NOT NULL,
        [FechaIngreso] DATETIME2 DEFAULT GETDATE(),
        [Activo] BIT DEFAULT 1,
        PRIMARY KEY ([Cod_Juego], [Cod_Jugador])
    );
END
GO

-- Crear las claves foráneas con CASCADE DELETE
-- FK para Jugador -> Bando (NO CASCADE para no eliminar jugadores al eliminar bando)
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Jugador_Bando')
BEGIN
    ALTER TABLE [dbo].[Jugador]
    ADD CONSTRAINT FK_Jugador_Bando
    FOREIGN KEY ([Cod_Bando]) REFERENCES [dbo].[Bando]([Cod_Bando])
    ON DELETE RESTRICT;
END
GO

-- FK para Juego -> Jugador (NO CASCADE para no eliminar juegos al eliminar jugador creador)
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Juego_Jugador')
BEGIN
    ALTER TABLE [dbo].[Juego]
    ADD CONSTRAINT FK_Juego_Jugador
    FOREIGN KEY ([Cod_Jugador]) REFERENCES [dbo].[Jugador]([Cod_Jugador])
    ON DELETE SET NULL;
END
GO

-- FK para Juego_Jugadores -> Juego (CASCADE para eliminar participaciones al eliminar juego)
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_JuegoJugadores_Juego')
BEGIN
    ALTER TABLE [dbo].[Juego_Jugadores]
    ADD CONSTRAINT FK_JuegoJugadores_Juego
    FOREIGN KEY ([Cod_Juego]) REFERENCES [dbo].[Juego]([Cod_Juego])
    ON DELETE CASCADE;
END
GO

-- FK para Juego_Jugadores -> Jugador (CASCADE para eliminar participaciones al eliminar jugador)
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_JuegoJugadores_Jugador')
BEGIN
    ALTER TABLE [dbo].[Juego_Jugadores]
    ADD CONSTRAINT FK_JuegoJugadores_Jugador
    FOREIGN KEY ([Cod_Jugador]) REFERENCES [dbo].[Jugador]([Cod_Jugador])
    ON DELETE CASCADE;
END
GO

-- Crear índices para mejorar el rendimiento
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Jugador_Bando')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Jugador_Bando ON [dbo].[Jugador]([Cod_Bando]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Juego_Jugador')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Juego_Jugador ON [dbo].[Juego]([Cod_Jugador]);
END
GO

-- Datos iniciales para pruebas
-- Bandos
IF NOT EXISTS (SELECT * FROM [dbo].[Bando])
BEGIN
    INSERT INTO [dbo].[Bando] ([Nombre]) VALUES
        ('Aliados'),
        ('Axis'),
        ('Neutrales'),
        ('Rebeldes');
END
GO

-- Jugadores (solo si no existen datos)
IF NOT EXISTS (SELECT * FROM [dbo].[Jugador])
BEGIN
    INSERT INTO [dbo].[Jugador] ([Nombre], [Apellido], [Cod_Bando]) VALUES
        ('Juan', 'Pérez', 1),
        ('María', 'González', 1),
        ('Carlos', 'López', 2),
        ('Ana', 'Martínez', 2),
        ('Luis', 'Rodríguez', 3),
        ('Carmen', 'Fernández', 4);
END
GO

-- Juegos (solo si no existen datos)
IF NOT EXISTS (SELECT * FROM [dbo].[Juego])
BEGIN
    INSERT INTO [dbo].[Juego] ([Nombre], [Descripcion], [Cod_Jugador]) VALUES
        ('Guerra Mundial II', 'Simulación estratégica de la Segunda Guerra Mundial', 1),
        ('Batalla Espacial', 'Combate intergaláctico entre flotas enemigas', 3),
        ('Reino Fantasy', 'Aventura medieval con dragones y magos', 5);
END
GO

-- Relaciones Juego_Jugadores (solo si no existen datos)
IF NOT EXISTS (SELECT * FROM [dbo].[Juego_Jugadores])
BEGIN
    INSERT INTO [dbo].[Juego_Jugadores] ([Cod_Juego], [Cod_Jugador]) VALUES
        (1, 1), (1, 2), (1, 3), (1, 4), -- Guerra Mundial II
        (2, 3), (2, 5), (2, 6),         -- Batalla Espacial
        (3, 1), (3, 5), (3, 6);         -- Reino Fantasy
END
GO

PRINT 'Base de datos configurada correctamente';
