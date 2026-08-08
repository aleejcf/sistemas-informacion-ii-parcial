-- ============================================================
--  Base de datos: SistemaAvanzadoBTP
-- ============================================================

-- Crear base de datos
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SistemaAvanzadoBTP')
BEGIN
    CREATE DATABASE SistemaAvanzadoBTP;
END
GO

USE SistemaAvanzadoBTP;
GO

-- ── Tabla Usuarios ──────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Usuarios')
BEGIN
    CREATE TABLE Usuarios (
        UsuarioID                         INT           PRIMARY KEY IDENTITY(1,1),
        NombreCompleto                    NVARCHAR(100) NOT NULL,
        Email                             NVARCHAR(100) UNIQUE NOT NULL,
        Usuario                           NVARCHAR(50)  UNIQUE NOT NULL,
        ContrasenaHash                    NVARCHAR(255) NOT NULL,
        PreguntaSeguridad                 NVARCHAR(200) NULL,
        RespuestaSeguridad                NVARCHAR(200) NULL,
        FechaRegistro                     DATETIME      NOT NULL DEFAULT GETDATE(),
        EstaActivo                        BIT           NOT NULL DEFAULT 1,
        CodigoRecuperacion                NVARCHAR(50)  NULL,
        FechaExpiracionCodigoRecuperacion DATETIME      NULL
    );
    PRINT 'Tabla Usuarios creada.';
END
ELSE
    PRINT 'La tabla Usuarios ya existe.';
GO

-- ── Tabla AuditoriaLogin ────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AuditoriaLogin')
BEGIN
    CREATE TABLE AuditoriaLogin (
        LoginID    INT          PRIMARY KEY IDENTITY(1,1),
        UsuarioID  INT          NOT NULL
                                FOREIGN KEY REFERENCES Usuarios(UsuarioID),
        FechaLogin DATETIME     NOT NULL DEFAULT GETDATE(),
        TipoAccion NVARCHAR(50) NULL   -- 'Login' o 'Logout'
    );
    PRINT 'Tabla AuditoriaLogin creada.';
END
ELSE
    PRINT 'La tabla AuditoriaLogin ya existe.';
GO

-- ── Columnas adicionales en Usuarios ───────────────────────
--    (Rol y bandera de cambio de contraseña obligatorio)
IF NOT EXISTS (
    SELECT * FROM sys.columns
    WHERE object_id = OBJECT_ID('Usuarios') AND name = 'Rol'
)
BEGIN
    ALTER TABLE Usuarios
        ADD Rol NVARCHAR(30) NOT NULL DEFAULT 'Gerente';
    PRINT 'Columna Rol agregada a Usuarios.';
END
GO

IF NOT EXISTS (
    SELECT * FROM sys.columns
    WHERE object_id = OBJECT_ID('Usuarios') AND name = 'DebeCambiarContrasena'
)
BEGIN
    ALTER TABLE Usuarios
        ADD DebeCambiarContrasena BIT NOT NULL DEFAULT 0;
    PRINT 'Columna DebeCambiarContrasena agregada a Usuarios.';
END
GO

-- ── Insert usuario administrador ────────────────────────────
--    La contraseña se hashea con SHA2_256 directamente en SQL.
--    En producción se recomienda hashear desde la capa de aplicación
--    con un algoritmo que soporte salt (bcrypt, Argon2, etc.).
IF NOT EXISTS (SELECT * FROM Usuarios WHERE Usuario = 'admin')
BEGIN
    INSERT INTO Usuarios
        (NombreCompleto, Email, Usuario, ContrasenaHash, EstaActivo, Rol)
    VALUES
        (
            'Usuario Admin',
            'josealejandrocalderonfuentes@gmail.com',
            'admin',
            CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', 'admin123'), 2),
            1,
            'Gerente'
        );
    PRINT 'Usuario admin insertado.';
END
ELSE
    PRINT 'El usuario admin ya existe.';
GO

-- ── Tabla Clientes ──────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Clientes')
BEGIN
    CREATE TABLE Clientes (
        ClienteID      INT          IDENTITY(1,1) PRIMARY KEY,
        NombreCompleto VARCHAR(150) NOT NULL,
        Telefono       VARCHAR(20)  NULL,
        Email          VARCHAR(150) NULL,
        Direccion      VARCHAR(250) NULL,
        FechaRegistro  DATETIME     NOT NULL DEFAULT GETDATE(),
        EstaActivo     BIT          NOT NULL DEFAULT 1
    );
    PRINT 'Tabla Clientes creada.';
END
ELSE
    PRINT 'La tabla Clientes ya existe.';
GO

-- ── Tabla Empleados ─────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Empleados')
BEGIN
    CREATE TABLE Empleados (
        EmpleadoID        INT            IDENTITY(1,1) PRIMARY KEY,
        NombreCompleto    VARCHAR(150)   NOT NULL,
        Cargo             VARCHAR(80)    NOT NULL,
        Telefono          VARCHAR(20)    NULL,
        Email             VARCHAR(150)   NULL,
        SueldoMensual     DECIMAL(10,2)  NULL,
        FechaContratacion DATETIME       NOT NULL DEFAULT GETDATE(),
        EstaActivo        BIT            NOT NULL DEFAULT 1
    );
    PRINT 'Tabla Empleados creada.';
END
ELSE
    PRINT 'La tabla Empleados ya existe.';
GO

-- ── Datos de prueba: Clientes ───────────────────────────────
IF NOT EXISTS (SELECT * FROM Clientes WHERE NombreCompleto = 'Carlos Mejía')
BEGIN
    INSERT INTO Clientes (NombreCompleto, Telefono, Email, Direccion)
    VALUES
        ('Carlos Mejía',    '9988-1122', 'carlos.mejia@gmail.com',      'Barrio San Francisco, San Pedro Sula'),
        ('María Fernández', '3344-5566', 'maria.fernandez@hotmail.com', 'Colonia Trejo, San Pedro Sula'),
        ('Luis Pineda',     '9911-2233', 'luis.pineda@gmail.com',       'Residencial Las Hadas');
    PRINT 'Clientes de prueba insertados.';
END
GO

-- ── Datos de prueba: Empleados ──────────────────────────────
IF NOT EXISTS (SELECT * FROM Empleados WHERE NombreCompleto = 'Karla Ramírez')
BEGIN
    INSERT INTO Empleados (NombreCompleto, Cargo, Telefono, Email, SueldoMensual)
    VALUES
        ('Karla Ramírez', 'Gerente de Sucursal',         '9900-1234', 'karla.ramirez@lacolonia.com', 18000.00),
        ('Andrés Cruz',   'Jefe Administrativo Contable','9911-4321', 'andres.cruz@lacolonia.com',   15000.00),
        ('Diana Gómez',   'Recursos Humanos',            '9922-5678', 'diana.gomez@lacolonia.com',   12000.00),
        ('Pedro Suazo',   'Cajero',                      '9933-8765', 'pedro.suazo@lacolonia.com',    8500.00);
    PRINT 'Empleados de prueba insertados.';
END
GO

-- ── Verificación final ──────────────────────────────────────
SELECT * FROM Usuarios;
SELECT * FROM Empleados;
SELECT * FROM Clientes;
