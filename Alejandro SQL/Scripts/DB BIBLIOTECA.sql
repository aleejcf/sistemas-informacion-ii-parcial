-- Base de Datos: db_biblioteca
-- Autor: Alejandro Calderon
-- Fecha: 06/04/2026


--Crear base de datos
CREATE DATABASE db_biblioteca;
GO

USE db_biblioteca;
GO

-- Crear tablas

-- TABLA: Usuarios

CREATE TABLE Usuarios(
idUsuario CHAR(6) PRIMARY KEY,
nombre VARCHAR(40) NOT NULL,
apellido VARCHAR(40) NOT NULL,
telefono VARCHAR(15),
email VARCHAR(60) UNIQUE NOT NULL,
direccion VARCHAR(100),
fecha_registro DATE DEFAULT GETDATE()
);


-- TABLA: Libros

CREATE TABLE Libros(
idLibro CHAR(6) PRIMARY KEY,
titulo VARCHAR(80) NOT NULL,
autor VARCHAR(60) NOT NULL,
editorial VARCHAR(60),
anio_publicacion INT,
categoria VARCHAR(40),
stock INT NOT NULL
);


-- TABLA: Prestamos

CREATE TABLE Prestamos(
idPrestamo INT PRIMARY KEY,
idUsuario CHAR(6) NOT NULL,
fecha_prestamo DATE NOT NULL,
fecha_devolucion DATE,
estado VARCHAR(20) NOT NULL,

FOREIGN KEY (idUsuario)
REFERENCES Usuarios(idUsuario)
);


-- TABLA: Detalle_Prestamos
CREATE TABLE Detalle_Prestamos(
idDetalle INT PRIMARY KEY,
idPrestamo INT NOT NULL,
idLibro CHAR(6) NOT NULL,
cantidad INT NOT NULL,


FOREIGN KEY (idPrestamo)
REFERENCES Prestamos(idPrestamo),

FOREIGN KEY (idLibro)
REFERENCES Libros(idLibro)
);

-- Insertar datos en tablas

-- Insertar datos en Usuarios
INSERT INTO Usuarios VALUES
('U00001','Juan','Lopez','98765432','juan@gmail.com','San Pedro Sula','2026-03-01'),
('U00002','Maria','Hernandez','99887766','maria@gmail.com','El Progreso','2026-03-02'),
('U00003','Carlos','Mejia','91234567','carlos@gmail.com','La Ceiba','2026-03-03'),
('U00004','Ana','Castro','92345678','ana@gmail.com','Choloma','2026-03-04'),
('U00005','Luis','Pineda','93456789','luis@gmail.com','Villanueva','2026-03-05'),
('U00006','Jose','Ramirez','94567890','jose@gmail.com','Tela','2026-03-06'),
('U00007','Karla','Gomez','95678901','karla@gmail.com','Puerto Cortes','2026-03-07'),
('U00008','Miguel','Alvarado','96789012','miguel@gmail.com','Danli','2026-03-08'),
('U00009','Sofia','Torres','97890123','sofia@gmail.com','Tegucigalpa','2026-03-09'),
('U00010','Daniel','Flores','98901234','daniel@gmail.com','Comayagua','2026-03-10'),
('U00011','Andrea','Murillo','90123456','andrea@gmail.com','Santa Rosa','2026-03-11'),
('U00012','Pedro','Diaz','90234567','pedro@gmail.com','Juticalpa','2026-03-12'),
('U00013','Laura','Perez','90345678','laura@gmail.com','Siguatepeque','2026-03-13'),
('U00014','Fernando','Rojas','90456789','fernando@gmail.com','Yoro','2026-03-14'),
('U00015','Valeria','Morales','90567890','valeria@gmail.com','La Lima','2026-03-15'),
('U00016','Kevin','Castillo','90678901','kevin@gmail.com','Trujillo','2026-03-16'),
('U00017','Diana','Mendoza','90789012','diana@gmail.com','Olanchito','2026-03-17'),
('U00018','Jorge','Navarro','90890123','jorge@gmail.com','Copan','2026-03-18'),
('U00019','Paola','Reyes','90901234','paola@gmail.com','Gracias','2026-03-19'),
('U00020','Ricardo','Suazo','91012345','ricardo@gmail.com','Intibuca','2026-03-20');


-- Insertar datos en Libros
INSERT INTO Libros VALUES
('L00001','Programacion en Pascal','Luis Joyanes','McGraw Hill',2018,'Programacion',10),
('L00002','Base de Datos SQL','Elmasri','Pearson',2019,'Base de datos',8),
('L00003','Algoritmos','Cormen','MIT Press',2015,'Programacion',5),
('L00004','Redes Cisco','Cisco Academy','Cisco',2020,'Redes',7),
('L00005','Ingenieria Software','Pressman','McGraw Hill',2016,'Software',6),
('L00006','HTML y CSS','Jon Duckett','Wiley',2021,'Web',9),
('L00007','Java Basico','Deitel','Pearson',2017,'Programacion',10),
('L00008','Python Practico','Zed Shaw','Addison',2022,'Programacion',11),
('L00009','Excel Profesional','Microsoft','Microsoft',2020,'Ofimatica',12),
('L00010','Word Avanzado','Microsoft','Microsoft',2020,'Ofimatica',9),
('L00011','Matematica Basica','Baldor','Publicaciones',2010,'Matematica',6),
('L00012','Fisica General','Serway','Cengage',2014,'Fisica',5),
('L00013','Quimica Basica','Chang','McGraw Hill',2013,'Quimica',4),
('L00014','Historia Honduras','Longino Becerra','Editorial',2012,'Historia',8),
('L00015','Geografia Mundial','Santillana','Santillana',2011,'Geografia',7),
('L00016','Ingles Basico','Cambridge','Cambridge',2018,'Idiomas',6),
('L00017','Marketing Digital','Kotler','Pearson',2021,'Marketing',5),
('L00018','Contabilidad General','Meigs','McGraw Hill',2016,'Contabilidad',6),
('L00019','Logica Matematica','Copi','Pearson',2015,'Matematica',4),
('L00020','Inteligencia Artificial','Russell','Pearson',2022,'IA',3);


-- Insertar datos en Prestamos
INSERT INTO Prestamos VALUES
(1,'U00001','2026-03-01','2026-03-05','Activo'),
(2,'U00002','2026-03-02','2026-03-06','Activo'),
(3,'U00003','2026-03-03','2026-03-07','Devuelto'),
(4,'U00004','2026-03-04','2026-03-08','Activo'),
(5,'U00005','2026-03-05','2026-03-09','Activo'),
(6,'U00006','2026-03-06','2026-03-10','Devuelto'),
(7,'U00007','2026-03-07','2026-03-11','Activo'),
(8,'U00008','2026-03-08','2026-03-12','Activo'),
(9,'U00009','2026-03-09','2026-03-13','Devuelto'),
(10,'U00010','2026-03-10','2026-03-14','Activo'),
(11,'U00011','2026-03-11','2026-03-15','Activo'),
(12,'U00012','2026-03-12','2026-03-16','Devuelto'),
(13,'U00013','2026-03-13','2026-03-17','Activo'),
(14,'U00014','2026-03-14','2026-03-18','Activo'),
(15,'U00015','2026-03-15','2026-03-19','Devuelto'),
(16,'U00016','2026-03-16','2026-03-20','Activo'),
(17,'U00017','2026-03-17','2026-03-21','Activo'),
(18,'U00018','2026-03-18','2026-03-22','Devuelto'),
(19,'U00019','2026-03-19','2026-03-23','Activo'),
(20,'U00020','2026-03-20','2026-03-24','Activo');


-- Insertar datos en Detalle_Prestamos
INSERT INTO Detalle_Prestamos VALUES
(1,1,'L00001',1),
(2,2,'L00002',1),
(3,3,'L00003',1),
(4,4,'L00004',1),
(5,5,'L00005',1),
(6,6,'L00006',1),
(7,7,'L00007',1),
(8,8,'L00008',1),
(9,9,'L00009',1),
(10,10,'L00010',1),
(11,11,'L00011',1),
(12,12,'L00012',1),
(13,13,'L00013',1),
(14,14,'L00014',1),
(15,15,'L00015',1),
(16,16,'L00016',1),
(17,17,'L00017',1),
(18,18,'L00018',1),
(19,19,'L00019',1),
(20,20,'L00020',1);

-- Consultas de verificación
SELECT * FROM Usuarios;
SELECT * FROM Libros;
SELECT * FROM Prestamos;
SELECT * FROM Detalle_Prestamos;