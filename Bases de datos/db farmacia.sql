create database FarmaciaSANET
use FarmaciaSANET

CREATE TABLE [dbo].[Cliente](
    [idCliente] INT IDENTITY(1,1) NOT NULL,     -- ID autonumérico
    [dni] NVARCHAR(15) NOT NULL,                -- Documento de identidad
    [nombre] NVARCHAR(100) NOT NULL,            -- Nombre completo
    [direccion] NVARCHAR(150) NULL,             -- Dirección
    [telefono] NVARCHAR(20) NULL,               -- Teléfono
    [fecha] DATETIME NOT NULL DEFAULT GETDATE(),-- Fecha de registro automática
    [estCliente] BIT NOT NULL DEFAULT 1,        -- Estado: 1 = activo, 0 = inactivo
    
    CONSTRAINT [PK_Cliente] PRIMARY KEY CLUSTERED ([idCliente] ASC)
) ON [PRIMARY];

CREATE PROCEDURE [dbo].[spListarCliente]
AS
BEGIN
    SELECT 
        idCliente, 
        dni, 
        nombre, 
        direccion, 
        telefono, 
        fecha, 
        estCliente
    FROM Cliente
    WHERE estCliente = 1
END

INSERT INTO Cliente (dni, nombre, direccion, telefono)
VALUES ('12345678', 'Ricardo De La Cruz', 'Calle Progreso 123', '952374549');

