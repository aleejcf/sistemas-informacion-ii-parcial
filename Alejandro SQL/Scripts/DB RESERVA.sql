-- Base de Datos: dbreserva_vuelos
-- Autor: Alejandro Calderon
-- Fecha: 06/04/2026


--Crear base de datos
CREATE DATABASE dbreserva_vuelos;
GO

USE dbreserva_vuelos;
GO

-- Crear tablas

-- TABLA: pais
CREATE TABLE pais(
    idpais CHAR(4) PRIMARY KEY,
    nombre_pais VARCHAR(50) NOT NULL UNIQUE
);


-- TABLA: pasajero
CREATE TABLE pasajero(
    idpasajero CHAR(8) PRIMARY KEY,
    nombre_p VARCHAR(30) NOT NULL,
    apaterno VARCHAR(30) NOT NULL,
    amaterno VARCHAR(30) NULL,
    tipo_documento VARCHAR(20) NOT NULL,
    num_documento VARCHAR(20) NOT NULL UNIQUE,
    fecha_nacimiento DATE NOT NULL,
    idpais CHAR(4) NOT NULL,
    telefono VARCHAR(15),
    email VARCHAR(50) NOT NULL UNIQUE,
    clave VARCHAR(100) NOT NULL,

    FOREIGN KEY (idpais)
    REFERENCES pais(idpais)
);


-- TABLA: aeropuerto
CREATE TABLE aeropuerto(
    idaeropuerto CHAR(5) PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    idpais CHAR(4) NOT NULL,

    FOREIGN KEY (idpais)
    REFERENCES pais(idpais)
);


-- TABLA: aerolinea
CREATE TABLE aerolinea(
    idaerolinea INT PRIMARY KEY,
    rtn VARCHAR(14) NOT NULL UNIQUE,
    nombre_aero VARCHAR(40) NOT NULL
);


-- TABLA: avion
CREATE TABLE avion(
    idavion CHAR(5) PRIMARY KEY,
    idaerolinea INT NOT NULL,
    fabricante VARCHAR(40),
    tipo VARCHAR(30) NOT NULL,
    capacidad_pasajeros INT NOT NULL,

    FOREIGN KEY (idaerolinea)
    REFERENCES aerolinea(idaerolinea)
);


-- TABLA: asiento
CREATE TABLE asiento(
    idasiento INT PRIMARY KEY,
    letra CHAR(2) NOT NULL,
    fila INT NOT NULL
);


-- TABLA: tarifa
CREATE TABLE tarifa(
    idtarifa INT PRIMARY KEY,
    clase VARCHAR(20) NOT NULL,
    precio DECIMAL(8,2) NOT NULL,
    impuesto DECIMAL(5,2) NOT NULL
);


-- TABLA: reserva
CREATE TABLE reserva(
    idreserva INT PRIMARY KEY,
    costo DECIMAL(8,2) NOT NULL,
    fecha DATE NOT NULL,
    observacion VARCHAR(200)
);


-- TABLA: vuelo
CREATE TABLE vuelo(
    idvuelo INT PRIMARY KEY,
    idasiento INT NOT NULL,
    idaeropuerto CHAR(5) NOT NULL,
    idreserva INT NOT NULL,
    idavion CHAR(5) NOT NULL,
    idtarifa INT NOT NULL,

    FOREIGN KEY (idasiento)
    REFERENCES asiento(idasiento),

    FOREIGN KEY (idaeropuerto)
    REFERENCES aeropuerto(idaeropuerto),

    FOREIGN KEY (idreserva)
    REFERENCES reserva(idreserva),

    FOREIGN KEY (idavion)
    REFERENCES avion(idavion),

    FOREIGN KEY (idtarifa)
    REFERENCES tarifa(idtarifa)
);


-- TABLA: pago
CREATE TABLE pago(
    idpago INT IDENTITY(1,1) PRIMARY KEY,
    idreserva INT NOT NULL,
    idpasajero CHAR(8) NOT NULL,
    fecha DATE DEFAULT GETDATE(),
    monto DECIMAL(8,2) NOT NULL,
    tipo_comprobante VARCHAR(20) NOT NULL,
    num_comprobante VARCHAR(15) NOT NULL,
    impuesto DECIMAL(5,2) NOT NULL,

    FOREIGN KEY (idreserva)
    REFERENCES reserva(idreserva),

    FOREIGN KEY (idpasajero)
    REFERENCES pasajero(idpasajero)
);


-- Insertar datos en tablas

-- TABLA: pais
INSERT INTO pais VALUES
('HN01','Honduras'),
('GT01','Guatemala'),
('SV01','El Salvador'),
('NI01','Nicaragua'),
('CR01','Costa Rica'),
('PA01','Panamá'),
('MX01','México'),
('US01','Estados Unidos'),
('CO01','Colombia'),
('PE01','Perú'),
('AR01','Argentina'),
('CL01','Chile'),
('ES01','España'),
('FR01','Francia'),
('DE01','Alemania'),
('IT01','Italia'),
('BR01','Brasil'),
('EC01','Ecuador'),
('DO01','República Dominicana'),
('CA01','Canadá');


-- TABLA: aerolinea
INSERT INTO aerolinea VALUES
(1,'08011999123456','Avianca Honduras'),
(2,'08011999123457','CM Airlines'),
(3,'08011999123458','American Airlines'),
(4,'08011999123459','Delta Airlines'),
(5,'08011999123460','United Airlines'),
(6,'08011999123461','Copa Airlines'),
(7,'08011999123462','Spirit Airlines'),
(8,'08011999123463','Volaris'),
(9,'08011999123464','Aeromexico'),
(10,'08011999123465','LATAM Airlines'),
(11,'08011999123466','Air Europa'),
(12,'08011999123467','Iberia'),
(13,'08011999123468','Air France'),
(14,'08011999123469','Lufthansa'),
(15,'08011999123470','Alitalia'),
(16,'08011999123471','Air Canada'),
(17,'08011999123472','JetBlue'),
(18,'08011999123473','Frontier Airlines'),
(19,'08011999123474','Sky Airline'),
(20,'08011999123475','Wingo');


-- TABLA: asiento
INSERT INTO asiento VALUES
(1,'A',1),(2,'B',1),(3,'C',1),(4,'D',1),(5,'E',1),
(6,'A',2),(7,'B',2),(8,'C',2),(9,'D',2),(10,'E',2),
(11,'A',3),(12,'B',3),(13,'C',3),(14,'D',3),(15,'E',3),
(16,'A',4),(17,'B',4),(18,'C',4),(19,'D',4),(20,'E',4);


-- TABLA: tarifa
INSERT INTO tarifa VALUES
(1,'Economica',120.50,0.15),
(2,'Economica',150.75,0.15),
(3,'Economica',180.20,0.15),
(4,'Ejecutiva',350.00,0.15),
(5,'Ejecutiva',420.50,0.15),
(6,'Primera Clase',650.00,0.15),
(7,'Economica',95.00,0.15),
(8,'Economica',130.00,0.15),
(9,'Economica',200.00,0.15),
(10,'Ejecutiva',500.00,0.15),
(11,'Ejecutiva',470.00,0.15),
(12,'Primera Clase',800.00,0.15),
(13,'Economica',140.00,0.15),
(14,'Economica',160.00,0.15),
(15,'Economica',175.00,0.15),
(16,'Ejecutiva',390.00,0.15),
(17,'Ejecutiva',410.00,0.15),
(18,'Primera Clase',720.00,0.15),
(19,'Economica',110.00,0.15),
(20,'Economica',145.00,0.15);


-- TABLA: reserva
INSERT INTO reserva VALUES
(1,120.50,'2026-03-01','Pago pendiente'),
(2,150.75,'2026-03-02','Confirmado'),
(3,180.20,'2026-03-03','Confirmado'),
(4,350.00,'2026-03-04','Pago pendiente'),
(5,420.50,'2026-03-05','Confirmado'),
(6,650.00,'2026-03-06','Confirmado'),
(7,95.00,'2026-03-07','Pago pendiente'),
(8,130.00,'2026-03-08','Confirmado'),
(9,200.00,'2026-03-09','Confirmado'),
(10,500.00,'2026-03-10','Confirmado'),
(11,470.00,'2026-03-11','Confirmado'),
(12,800.00,'2026-03-12','Confirmado'),
(13,140.00,'2026-03-13','Confirmado'),
(14,160.00,'2026-03-14','Pago pendiente'),
(15,175.00,'2026-03-15','Confirmado'),
(16,390.00,'2026-03-16','Confirmado'),
(17,410.00,'2026-03-17','Confirmado'),
(18,720.00,'2026-03-18','Confirmado'),
(19,110.00,'2026-03-19','Confirmado'),
(20,145.00,'2026-03-20','Confirmado');


-- TABLA: aeropuerto
INSERT INTO aeropuerto VALUES
('A0001','Toncontin','HN01'),
('A0002','Palmerola','HN01'),
('A0003','Ramon Villeda Morales','HN01'),
('A0004','Goloson La Ceiba','HN01'),
('A0005','Juan Manuel Galvez Roatan','HN01'),
('A0006','La Aurora','GT01'),
('A0007','Monseñor Romero','SV01'),
('A0008','Augusto C Sandino','NI01'),
('A0009','Juan Santamaria','CR01'),
('A0010','Tocumen','PA01'),
('A0011','Benito Juarez','MX01'),
('A0012','Miami International','US01'),
('A0013','Los Angeles International','US01'),
('A0014','El Dorado','CO01'),
('A0015','Jorge Chavez','PE01'),
('A0016','Ezeiza','AR01'),
('A0017','Arturo Merino Benitez','CL01'),
('A0018','Madrid Barajas','ES01'),
('A0019','Charles de Gaulle','FR01'),
('A0020','Frankfurt Airport','DE01');


-- TABLA: pasajero
INSERT INTO pasajero VALUES
('P0000001','Juan','Lopez','Martinez','DNI','0801199912345','1999-05-10','HN01','98765432','juan.lopez@gmail.com','123456'),
('P0000002','Maria','Hernandez','Flores','DNI','0801199812345','1998-07-12','HN01','99887766','maria.h@gmail.com','123456'),
('P0000003','Carlos','Mejia','Ramos','DNI','0801199712345','1997-02-20','HN01','91234567','carlos.m@gmail.com','123456'),
('P0000004','Ana','Castro','Lopez','DNI','0801199612345','1996-09-18','HN01','92345678','ana.c@gmail.com','123456'),
('P0000005','Luis','Pineda','Suazo','DNI','0801199512345','1995-11-25','HN01','93456789','luis.p@gmail.com','123456'),
('P0000006','Jose','Ramirez','Cruz','DNI','0801199412345','1994-01-30','HN01','94567890','jose.r@gmail.com','123456'),
('P0000007','Karla','Gomez','Rivas','DNI','0801199312345','1993-03-14','HN01','95678901','karla.g@gmail.com','123456'),
('P0000008','Miguel','Alvarado','Mora','DNI','0801199212345','1992-06-22','HN01','96789012','miguel.a@gmail.com','123456'),
('P0000009','Sofia','Torres','Vega','DNI','0801199112345','1991-08-19','HN01','97890123','sofia.t@gmail.com','123456'),
('P0000010','Daniel','Flores','Castillo','DNI','0801199012345','1990-12-02','HN01','98901234','daniel.f@gmail.com','123456'),
('P0000011','Andrea','Murillo','Santos','Pasaporte','E1234567','1995-04-05','GT01','90123456','andrea.m@gmail.com','123456'),
('P0000012','Pedro','Diaz','Lopez','Pasaporte','E1234568','1989-07-11','SV01','90234567','pedro.d@gmail.com','123456'),
('P0000013','Laura','Perez','Cruz','Pasaporte','E1234569','1993-10-09','CR01','90345678','laura.p@gmail.com','123456'),
('P0000014','Fernando','Rojas','Diaz','Pasaporte','E1234570','1988-01-21','PA01','90456789','fernando.r@gmail.com','123456'),
('P0000015','Valeria','Morales','Suarez','Pasaporte','E1234571','1996-02-17','MX01','90567890','valeria.m@gmail.com','123456'),
('P0000016','Kevin','Castillo','Ruiz','Pasaporte','E1234572','1997-03-29','US01','90678901','kevin.c@gmail.com','123456'),
('P0000017','Diana','Mendoza','Lopez','Pasaporte','E1234573','1994-06-13','CO01','90789012','diana.m@gmail.com','123456'),
('P0000018','Jorge','Navarro','Perez','Pasaporte','E1234574','1992-09-08','PE01','90890123','jorge.n@gmail.com','123456'),
('P0000019','Paola','Reyes','Flores','Pasaporte','E1234575','1991-11-27','ES01','90901234','paola.r@gmail.com','123456'),
('P0000020','Ricardo','Suazo','Martinez','Pasaporte','E1234576','1987-05-16','CA01','91012345','ricardo.s@gmail.com','123456');


-- TABLA: avion
INSERT INTO avion VALUES
('AV001',1,'Airbus','A320',180),
('AV002',2,'ATR','ATR72',70),
('AV003',3,'Boeing','737',160),
('AV004',4,'Boeing','757',200),
('AV005',5,'Boeing','767',220),
('AV006',6,'Boeing','737',150),
('AV007',7,'Airbus','A321',190),
('AV008',8,'Airbus','A320',180),
('AV009',9,'Boeing','737',165),
('AV010',10,'Airbus','A319',140),
('AV011',11,'Boeing','787',250),
('AV012',12,'Airbus','A330',260),
('AV013',13,'Airbus','A320',170),
('AV014',14,'Airbus','A340',270),
('AV015',15,'Airbus','A321',185),
('AV016',16,'Boeing','777',300),
('AV017',17,'Embraer','E190',100),
('AV018',18,'Airbus','A320',175),
('AV019',19,'Airbus','A320',180),
('AV020',20,'Boeing','737',160);


-- TABLA: vuelo
INSERT INTO vuelo VALUES
(1,1,'A0001',1,'AV001',1),
(2,2,'A0002',2,'AV002',2),
(3,3,'A0003',3,'AV003',3),
(4,4,'A0004',4,'AV004',4),
(5,5,'A0005',5,'AV005',5),
(6,6,'A0006',6,'AV006',6),
(7,7,'A0007',7,'AV007',7),
(8,8,'A0008',8,'AV008',8),
(9,9,'A0009',9,'AV009',9),
(10,10,'A0010',10,'AV010',10),
(11,11,'A0011',11,'AV011',11),
(12,12,'A0012',12,'AV012',12),
(13,13,'A0013',13,'AV013',13),
(14,14,'A0014',14,'AV014',14),
(15,15,'A0015',15,'AV015',15),
(16,16,'A0016',16,'AV016',16),
(17,17,'A0017',17,'AV017',17),
(18,18,'A0018',18,'AV018',18),
(19,19,'A0019',19,'AV019',19),
(20,20,'A0020',20,'AV020',20);


-- TABLA: pago
INSERT INTO pago (idreserva,idpasajero,fecha,monto,tipo_comprobante,num_comprobante,impuesto) VALUES
(1,'P0000001','2026-03-01',120.50,'Factura','F001-0001',0.15),
(2,'P0000002','2026-03-02',150.75,'Factura','F001-0002',0.15),
(3,'P0000003','2026-03-03',180.20,'Factura','F001-0003',0.15),
(4,'P0000004','2026-03-04',350.00,'Recibo','R001-0004',0.15),
(5,'P0000005','2026-03-05',420.50,'Factura','F001-0005',0.15),
(6,'P0000006','2026-03-06',650.00,'Factura','F001-0006',0.15),
(7,'P0000007','2026-03-07',95.00,'Recibo','R001-0007',0.15),
(8,'P0000008','2026-03-08',130.00,'Factura','F001-0008',0.15),
(9,'P0000009','2026-03-09',200.00,'Factura','F001-0009',0.15),
(10,'P0000010','2026-03-10',500.00,'Factura','F001-0010',0.15),
(11,'P0000011','2026-03-11',470.00,'Factura','F001-0011',0.15),
(12,'P0000012','2026-03-12',800.00,'Factura','F001-0012',0.15),
(13,'P0000013','2026-03-13',140.00,'Factura','F001-0013',0.15),
(14,'P0000014','2026-03-14',160.00,'Recibo','R001-0014',0.15),
(15,'P0000015','2026-03-15',175.00,'Factura','F001-0015',0.15),
(16,'P0000016','2026-03-16',390.00,'Factura','F001-0016',0.15),
(17,'P0000017','2026-03-17',410.00,'Factura','F001-0017',0.15),
(18,'P0000018','2026-03-18',720.00,'Factura','F001-0018',0.15),
(19,'P0000019','2026-03-19',110.00,'Factura','F001-0019',0.15),
(20,'P0000020','2026-03-20',145.00,'Factura','F001-0020',0.15);

-- Consultas de verificación
SELECT * FROM pais;
SELECT * FROM pasajero;
SELECT * FROM aeropuerto;
SELECT * FROM aerolinea;
SELECT * FROM avion;
SELECT * FROM asiento;
SELECT * FROM tarifa;
SELECT * FROM reserva;
SELECT * FROM vuelo;
SELECT * FROM pago;