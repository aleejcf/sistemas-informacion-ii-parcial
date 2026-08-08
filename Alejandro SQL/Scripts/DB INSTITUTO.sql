--Implementando base de datos sql

/* Esta es una base de datos de prueba de creación de base de datos
Autor: Alejandro Calderon 
Fecha: 11/03/2026*/


--Creando base de datos
CREATE DATABASE dbinstituto;
USE dbinstituto;
--Creando tablas en sql
CREATE TABLE estudiantes (
id_estudiante INT PRIMARY KEY, -- Esta es la llave primaria
nombre VARCHAR(50),
edad INT,
telefono VARCHAR(20),
domicilio VARCHAR(100),
);
ALTER TABLE estudiantes -- Modifica la estructura de la tabla estudiane
ADD correo VARCHAR(50);--Agrega la columna

ALTER TABLE estudiantes
DROP column correo;

INSERT INTO estudiantes (id_estudiante, nombre, edad, telefono, domicilio)
VALUES (1, 'Alejandro Calderon', 17, '3153-9077', 'El Progreso, Yoro');