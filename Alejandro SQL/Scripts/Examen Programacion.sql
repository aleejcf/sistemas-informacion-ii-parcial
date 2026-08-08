-- Base de datos: VentasDB
-- Autor: Alejandro Calderon
-- Fecha: 09/04/26

--Crear Base de datos
CREATE DATABASE VentasDB
	GO
	USE VentasDB;
	GO

--Crear Tabla Clientes
CREATE TABLE Clientes (
	ID_Cliente INT IDENTITY(1,1) PRIMARY KEY,
	Nombre NVARCHAR(50),
	Apellido NVARCHAR(50),
	Correo VARCHAR(50) UNIQUE,
	Telefono VARCHAR(20)
	);

--Crear Tabla Productos
CREATE TABLE Productos (
	ID_Producto INT IDENTITY(1,1) PRIMARY KEY,
	Nombre_Producto NVARCHAR(50),
	Precio INT,
	Stock INT
	);
	
--Crear Tabla Ventas
CREATE TABLE Ventas (
	ID_Venta INT IDENTITY(1,1) PRIMARY KEY,
	Fecha DATE DEFAULT GETDATE(),
	ID_Cliente INT NOT NULL,
	ID_Producto INT NOT NULL,
	Cantidad INT,

	FOREIGN KEY(ID_Cliente) REFERENCES Clientes(ID_Cliente),

	FOREIGN KEY(ID_Producto) REFERENCES Productos(ID_Producto)
	);

--Insertar Registros Clientes
	INSERT INTO Clientes(Nombre, Apellido, Correo, Telefono) VALUES
	('Norma', 'Calderon', 'calderonnorma25@gmail.com', '3153-9077'),
	('Alejandro', 'Calderon', 'calderonalejandro0607@gmail.com', '3352-9077'),
	('Denis', 'Calderon', 'deniscalderon@gmail.com', '3453-8977'),
	('David', 'Calderon', 'davidcalderon@gmail.com', '8853-9099'),
	('Osmin', 'Robinson', 'osminrobinson@gmail.com', '8753-9877'),
	('Victoria', 'Fuentes', 'victoriafuentes@gmail.com', '5753-9097'),
	('Merlin', 'Sanchez', 'merlinsanchez@gmail.com', '2255-9077'),
	('Joselin', 'Fuentes', 'joselinsanchez@gmail.com', '8943-9077'),
	('Vivian', 'Sanchez', 'viviansanchez@gmail.com', '9883-9090'),
	('Erlin', 'Lopez', 'erlinlopez@gmail.com', '3653-9077');

--Insertar Registros Productos
	INSERT INTO Productos(Nombre_Producto, Precio, Stock) VALUES
	('Computadora DELL', 13800, 2),
	('Impresora Epson', 3500, 3),
	('Monitor Dell', 5000, 5),
	('Mouse Nanotech', 350, 6),
	('Teclado HP', 200, 1),
	('Telefono Samsumg S10', 11000, 3),
	('iPhone 13 Pro Max', 18000, 2),
	('Caja de Lapices Maped', 120, 7),
	('Cargado Original Lenovo', 3500, 4),
	('Mochila Jansport Negra', 2500, 8);
	
	--Insertar Registros Ventas
	INSERT INTO Ventas(ID_Cliente, ID_Producto, Cantidad) VALUES
	(10, 1, 2),
	(9, 2, 1),
	(8, 3, 2 ),
	(7, 4, 3),
	(6, 5, 1),
	(5, 6, 2),
	(4, 7, 1),
	(3, 8, 5),
	(2, 9, 3),
	(1, 10, 8);

	--Consultas de Verificacion
	SELECT * FROM Clientes;
	SELECT * FROM Productos;
	SELECT * FROM Ventas;