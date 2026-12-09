-- BDD_PoliMusic - Lab01 WebService SOAP + XML (PoliMusic V4)
-- Ejecutar con: sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i BDD_PoliMusic.sql
SET NOCOUNT ON;
GO
IF DB_ID(N'BDD_PoliMusic') IS NULL
    CREATE DATABASE BDD_PoliMusic;
GO
USE BDD_PoliMusic;
GO
IF OBJECT_ID(N'dbo.TBL_SONG', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TBL_SONG (
        ID_SONG    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TBL_SONG PRIMARY KEY,
        SONG_NAME  NVARCHAR(200) NOT NULL,
        SONG_PATH  NVARCHAR(400) NOT NULL,
        SONG_PLAYS INT NULL
    );
END;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.TBL_SONG)
BEGIN
    -- Solo existe un mp3 real en SongFiles; las filas de ejemplo apuntan a ese archivo.
    INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH, SONG_PLAYS) VALUES
        (N'Adventure',          N'~/SongFiles/bensound-adventure.mp3', 15),
        (N'Adventure (Remix)',  N'~/SongFiles/bensound-adventure.mp3', 7),
        (N'Adventure (Live)',   N'~/SongFiles/bensound-adventure.mp3', NULL);
END;
GO
-- Login SQL de la guía (usr_polimusic / Politecnica1) con permisos db_owner
USE master;
GO
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'usr_polimusic')
    CREATE LOGIN usr_polimusic WITH PASSWORD = N'Politecnica1', CHECK_POLICY = OFF, DEFAULT_DATABASE = BDD_PoliMusic;
GO
USE BDD_PoliMusic;
GO
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'usr_polimusic')
    CREATE USER usr_polimusic FOR LOGIN usr_polimusic;
ALTER ROLE db_owner ADD MEMBER usr_polimusic;
GO
-- Verificación
SELECT ID_SONG, SONG_NAME, SONG_PATH, SONG_PLAYS FROM dbo.TBL_SONG;
GO
