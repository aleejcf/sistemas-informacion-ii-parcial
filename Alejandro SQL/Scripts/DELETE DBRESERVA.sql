/*Eliminar todos los registros de la tabla 'aerolinea'*/
DELETE FROM aerolinea;
GO

/*Eliminar el registro de la tabla 'pasajero' cuyo idpasajero sea x*/
SELECT * FROM pasajero
DELETE FROM pasajero
WHERE idpasajero = 'P00000008';
GO

/*Eliminar los registros de la tabla pasajero cuyo pais sea Estados Unidos y utilizar subconsulta*/
SELECT * FROM pais
SELECT * FROM pasajero
DELETE FROM pasajero
WHERE idpais = (SELECT idpais FROM pais WHERE nombre_pais = 'Honduras');
GO

/*Eliminar los registros de la tabla reserva que sean del año 'x' y que no superen los 70 lempiras*/
SELECT * FROM reserva
DELETE FROM vuelo
DELETE FROM reserva
WHERE YEAR (fecha) = 2026 AND costo <= 110;
GO

/*Eliminar los registros de la tabla pago que se efectuaron en el año 2025  y 2026*/
DELETE FROM pago
WHERE YEAR (fecha)= 2025 OR YEAR (fecha) = 2026;
GO
