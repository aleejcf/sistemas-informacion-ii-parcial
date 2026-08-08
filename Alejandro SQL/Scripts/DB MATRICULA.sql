-- Base de Datos: dbmicheletti
-- Autor: Alejandro Calderon
-- Fecha: 26/03/2026


-- Crear base de datos si no existe
IF DB_ID('dbmicheletti') IS NULL
    CREATE DATABASE dbmicheletti;
GO
USE dbmicheletti;
GO


-- Crear tablas

-- Tabla: Estudiantes
DROP TABLE IF EXISTS estudiantes;
CREATE TABLE estudiantes (

    id_estudiante INT IDENTITY(1,1) PRIMARY KEY,
    nombre NVARCHAR(50) NOT NULL,
    edad INT NOT NULL,
    telefono VARCHAR(20),
    domicilio NVARCHAR(100),
    correo NVARCHAR(30) UNIQUE
);


-- Tabla: Docentes
DROP TABLE IF EXISTS docentes;
CREATE TABLE docentes (

    id_docente INT IDENTITY(1,1) PRIMARY KEY,
    nombre_docente NVARCHAR(50) NOT NULL,
    edad INT NOT NULL,
    telefono VARCHAR(20),
    especialidad NVARCHAR(100)
);


-- Tabla: Cursos
DROP TABLE IF EXISTS cursos;
CREATE TABLE cursos (

    id_curso INT IDENTITY(1,1) PRIMARY KEY,
    nombre_asignatura NVARCHAR(50) NOT NULL,
    id_docente INT,

    FOREIGN KEY (id_docente)
    REFERENCES docentes(id_docente)
);


-- Tabla: Matriculas
DROP TABLE IF EXISTS matriculas;
CREATE TABLE matriculas (

    id_matricula INT IDENTITY(1,1) PRIMARY KEY,
    id_estudiante INT,
    id_curso INT,

    fecha DATE DEFAULT GETDATE(),

    FOREIGN KEY (id_estudiante)
    REFERENCES estudiantes(id_estudiante),

    FOREIGN KEY (id_curso)
    REFERENCES cursos(id_curso)
);


-- Insertar datos en Docentes
INSERT INTO docentes (nombre_docente, edad, telefono, especialidad) VALUES
('Carlos Mendoza', 45, '9876-1234', 'Matematicas'),
('Laura Martinez', 38, '9123-4567', 'Español'),
('Ricardo Flores', 50, '9987-6543', 'Fisica'),
('Ana Lopez', 41, '9345-6789', 'Informatica'),
('Miguel Rivera', 47, '9654-3210', 'Quimica'),
('Sofia Torres', 36, '9789-4321', 'Biologia'),
('Daniel Vargas', 52, '9234-5678', 'Historia'),
('Patricia Cruz', 44, '9567-8901', 'Ingles'),
('Luis Herrera', 39, '9871-2345', 'Educacion Fisica'),
('Mariana Castillo', 42, '9765-4321', 'Arte');


-- Insertar datos en Cursos
INSERT INTO cursos (nombre_asignatura, id_docente) VALUES
('Algebra', 1),
('Lengua y Literatura', 2),
('Fisica General', 3),
('Programacion', 4),
('Quimica General', 5),
('Biologia General', 6),
('Historia Universal', 7),
('Ingles Basico', 8),
('Educacion Fisica', 9),
('Artes Plasticas', 10);


-- Insertar datos en Estudiantes
INSERT INTO estudiantes (nombre, edad, telefono, domicilio, correo) VALUES
('Jose Ramirez', 17, '8899-1111', 'Tegucigalpa', 'jose.ramirez@gmail.com'),
('Maria Gomez', 16, '8899-2222', 'Comayaguela', 'maria.gomez@gmail.com'),
('Pedro Sanchez', 18, '8899-3333', 'Danli', 'pedro.sanchez@gmail.com'),
('Lucia Torres', 17, '8899-4444', 'Choluteca', 'lucia.torres@gmail.com'),
('Kevin Morales', 16, '8899-5555', 'La Ceiba', 'kevin.morales@gmail.com'),
('Andrea Flores', 17, '8899-6666', 'El Progreso', 'andrea.flores@gmail.com'),
('Luis Hernandez', 18, '8899-7777', 'Santa Rosa', 'luis.hernandez@gmail.com'),
('Karla Mejia', 16, '8899-8888', 'Juticalpa', 'karla.mejia@gmail.com'),
('Daniel Castro', 17, '8899-9999', 'Siguatepeque', 'daniel.castro@gmail.com'),
('Sofia Pineda', 18, '8899-0000', 'Tela', 'sofia.pineda@gmail.com');


-- Insertar datos en Matriculas
INSERT INTO matriculas (id_estudiante, id_curso) VALUES
(1, 4),
(2, 1),
(3, 3),
(4, 2),
(5, 5),
(6, 6),
(7, 7),
(8, 8),
(9, 9),
(10, 10);


-- Consultas de verificación
SELECT * FROM estudiantes;
SELECT * FROM docentes;
SELECT * FROM cursos;
SELECT * FROM matriculas;