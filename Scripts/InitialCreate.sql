IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Clientes] (
    [cliente_id] int NOT NULL IDENTITY,
    [nombre] nvarchar(80) NOT NULL,
    [apellido] nvarchar(80) NOT NULL,
    [licencia] nvarchar(30) NOT NULL,
    [telefono] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_Clientes] PRIMARY KEY ([cliente_id])
);

CREATE TABLE [Vehiculos] (
    [vehiculo_id] int NOT NULL IDENTITY,
    [marca] nvarchar(60) NOT NULL,
    [modelo] nvarchar(60) NOT NULL,
    [anio] int NOT NULL,
    [disponible] bit NOT NULL,
    CONSTRAINT [PK_Vehiculos] PRIMARY KEY ([vehiculo_id])
);

CREATE TABLE [Alquileres] (
    [alquiler_id] int NOT NULL IDENTITY,
    [vehiculo_id] int NOT NULL,
    [cliente_id] int NOT NULL,
    [fecha_inicio] date NOT NULL,
    [fecha_fin] date NOT NULL,
    [estado] nvarchar(20) NOT NULL,
    [total] decimal(10,2) NOT NULL,
    CONSTRAINT [PK_Alquileres] PRIMARY KEY ([alquiler_id]),
    CONSTRAINT [FK_Alquileres_Clientes_cliente_id] FOREIGN KEY ([cliente_id]) REFERENCES [Clientes] ([cliente_id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Alquileres_Vehiculos_vehiculo_id] FOREIGN KEY ([vehiculo_id]) REFERENCES [Vehiculos] ([vehiculo_id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Alquileres_cliente_id] ON [Alquileres] ([cliente_id]);

CREATE INDEX [IX_Alquileres_vehiculo_id] ON [Alquileres] ([vehiculo_id]);

CREATE UNIQUE INDEX [IX_Clientes_licencia] ON [Clientes] ([licencia]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260605044105_InitialCreate', N'10.0.8');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Vehiculos] ADD [caracteristicas_principales] nvarchar(220) NOT NULL DEFAULT N'';

ALTER TABLE [Vehiculos] ADD [categoria] nvarchar(80) NOT NULL DEFAULT N'';

ALTER TABLE [Vehiculos] ADD [imagen_url] nvarchar(180) NOT NULL DEFAULT N'';

ALTER TABLE [Vehiculos] ADD [tipo_vehiculo] nvarchar(80) NOT NULL DEFAULT N'';

ALTER TABLE [Vehiculos] ADD [usos_comunes] nvarchar(160) NOT NULL DEFAULT N'';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260605052146_AgregarCatalogoVehiculos', N'10.0.8');

COMMIT;
GO

