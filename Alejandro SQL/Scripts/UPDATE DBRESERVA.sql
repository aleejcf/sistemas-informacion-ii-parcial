/* Actualizar los valores de la columnna impuesto por el valor 11 a todos los registros de la tabla tarifa */
SELECT*FROM tarifa
UPDATE tarifa
SET impuesto = 11;
GO

/*Actualizar los valores de la columna impuesto aumentando en 2 a todos los registros de la tabla tarifa*/
SELECT*FROM tarifa
UPDATE tarifa
SET impuesto = impuesto + 2;
GO

/*Asignar el impuesto a 0 cuya clase sea Economica de la tabla tarifa*/
SELECT*FROM tarifa
UPDATE tarifa
SET impuesto = 0
WHERE clase = 'Economica';
GO

/*Actualizar los costos de la tabla reserva disminuyendo en 50 los registros cuyo ingreso se realizo en el año x*/
SELECT*FROM reserva 
DECLARE @monto money = 50
UPDATE reserva
SET costo = costo - @monto
WHERE YEAR(fecha) = 2026;
GO

/*Asignar el texto 'Sin Phone' en el campo telefono de los pasajeros que sean de Honduras todo esto en la tabla pasajero*/
SELECT*FROM pasajero
SELECT*FROM pais
UPDATE pasajero
SET telefono = 'Sin Phone'
WHERE idpais =(SELECT idpais FROM pais WHERE nombre_pais = 'Honduras');
GO