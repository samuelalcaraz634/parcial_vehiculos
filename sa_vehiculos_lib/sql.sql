CREATE DATABASE db_vehiculos;
GO
USE db_vehiculos;
GO

CREATE TABLE [Ventas] (
    [Id]         INT NOT NULL PRIMARY KEY IDENTITY(1, 1),
    [Codigo]     NVARCHAR(50)  NOT NULL,
    [Cliente]    NVARCHAR(200) NOT NULL,
    [Vehiculo]   NVARCHAR(200) NOT NULL,
    [Cantidad]   DECIMAL(10, 2) NOT NULL,
    [Iva]        DECIMAL(10, 2) NOT NULL DEFAULT 0,
    [Descuento]  DECIMAL(10, 2) NOT NULL DEFAULT 0,
    [FechaVenta] DATETIME NOT NULL DEFAULT GETDATE(),
    [Total]      DECIMAL(10, 2) NOT NULL DEFAULT 0,
);

CREATE TABLE [Detalles] (
    [Id]        INT NOT NULL PRIMARY KEY IDENTITY(1, 1),
    [Venta]     INT NOT NULL REFERENCES [Ventas]([Id]),
    [Producto]  NVARCHAR(200) NOT NULL,
    [Precio]    DECIMAL(10, 2) NOT NULL,
    [Cantidad]  DECIMAL(10, 2) NOT NULL,
    [Iva]       DECIMAL(10, 2) NOT NULL DEFAULT 0,
    [Descuento] DECIMAL(10, 2) NOT NULL DEFAULT 0,
    [SubTotal]  DECIMAL(10, 2) NOT NULL DEFAULT 0,
);


CREATE TABLE [Auditorias] (
    [Id]          INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Venta]       INT NOT NULL REFERENCES [Ventas]([Id]),
    [Descripcion] NVARCHAR(50) NOT NULL,
    [Fecha]       DATETIME NOT NULL DEFAULT GETDATE(),
);
