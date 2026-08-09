Imports System.Collections.Generic
Imports System.Data
Imports Microsoft.Data.SqlClient

''' <summary>
''' Capa de servicio para la tabla Empleados. Encapsula todas las consultas SQL
''' relacionadas con empleados — la pantalla nunca habla con SQL directamente,
''' siempre pasa por aquí.
''' </summary>
Public Class EmpleadoService

    ''' <summary>Obtiene todos los empleados activos, ordenados por nombre.</summary>
    Public Shared Function ObtenerTodos() As List(Of Empleado)
        Dim lista As New List(Of Empleado)
        Try
            Dim query As String =
                "SELECT EmpleadoID, NombreCompleto, Cargo, Telefono, Email, SueldoMensual, FechaContratacion, EstaActivo
                 FROM Empleados
                 WHERE EstaActivo = 1
                 ORDER BY NombreCompleto"

            Dim dt As DataTable = DatabaseConnection.ExecuteQuery(query)

            For Each fila As DataRow In dt.Rows
                lista.Add(New Empleado With {
                    .EmpleadoID        = CInt(fila("EmpleadoID")),
                    .NombreCompleto    = fila("NombreCompleto").ToString(),
                    .Cargo             = If(IsDBNull(fila("Cargo")), "", fila("Cargo").ToString()),
                    .Telefono          = If(IsDBNull(fila("Telefono")), "", fila("Telefono").ToString()),
                    .Email             = If(IsDBNull(fila("Email")), "", fila("Email").ToString()),
                    .SueldoMensual     = If(IsDBNull(fila("SueldoMensual")), 0D, CDec(fila("SueldoMensual"))),
                    .FechaContratacion = CDate(fila("FechaContratacion")),
                    .EstaActivo        = CBool(fila("EstaActivo"))
                })
            Next

            Logger.Info($"EmpleadoService.ObtenerTodos: {lista.Count} empleados cargados")
        Catch ex As Exception
            Logger.Error("EmpleadoService.ObtenerTodos falló", ex)
        End Try
        Return lista
    End Function

    ''' <summary>Busca empleados cuyo nombre, cargo, teléfono o email coincida con el texto (para el buscador en vivo).</summary>
    Public Shared Function Buscar(textoBusqueda As String) As List(Of Empleado)
        If String.IsNullOrWhiteSpace(textoBusqueda) Then Return ObtenerTodos()

        Dim lista As New List(Of Empleado)
        Try
            Dim query As String =
                "SELECT EmpleadoID, NombreCompleto, Cargo, Telefono, Email, SueldoMensual, FechaContratacion, EstaActivo
                 FROM Empleados
                 WHERE EstaActivo = 1
                   AND (NombreCompleto LIKE @texto OR Cargo LIKE @texto OR Telefono LIKE @texto OR Email LIKE @texto)
                 ORDER BY NombreCompleto"

            Dim dt As DataTable = DatabaseConnection.ExecuteQuery(query,
                New SqlParameter("@texto", $"%{textoBusqueda}%"))

            For Each fila As DataRow In dt.Rows
                lista.Add(New Empleado With {
                    .EmpleadoID        = CInt(fila("EmpleadoID")),
                    .NombreCompleto    = fila("NombreCompleto").ToString(),
                    .Cargo             = If(IsDBNull(fila("Cargo")), "", fila("Cargo").ToString()),
                    .Telefono          = If(IsDBNull(fila("Telefono")), "", fila("Telefono").ToString()),
                    .Email             = If(IsDBNull(fila("Email")), "", fila("Email").ToString()),
                    .SueldoMensual     = If(IsDBNull(fila("SueldoMensual")), 0D, CDec(fila("SueldoMensual"))),
                    .FechaContratacion = CDate(fila("FechaContratacion")),
                    .EstaActivo        = CBool(fila("EstaActivo"))
                })
            Next
        Catch ex As Exception
            Logger.Error("EmpleadoService.Buscar falló", ex)
        End Try
        Return lista
    End Function

    ''' <summary>Inserta un nuevo empleado. Devuelve True si se guardó correctamente.</summary>
    Public Shared Function Insertar(empleado As Empleado) As Boolean
        Try
            Dim query As String =
                "INSERT INTO Empleados (NombreCompleto, Cargo, Telefono, Email, SueldoMensual, FechaContratacion)
                 VALUES (@nombre, @cargo, @telefono, @email, @sueldo, @fechaContratacion)"

            DatabaseConnection.ExecuteNonQuery(query,
                New SqlParameter("@nombre", empleado.NombreCompleto),
                New SqlParameter("@cargo", If(empleado.Cargo, "")),
                New SqlParameter("@telefono", If(empleado.Telefono, "")),
                New SqlParameter("@email", If(empleado.Email, "")),
                New SqlParameter("@sueldo", empleado.SueldoMensual),
                New SqlParameter("@fechaContratacion", empleado.FechaContratacion))

            Logger.Info($"Empleado insertado: {empleado.NombreCompleto}")
            Return True
        Catch ex As Exception
            Logger.Error($"EmpleadoService.Insertar falló para '{empleado.NombreCompleto}'", ex)
            Return False
        End Try
    End Function

    ''' <summary>Actualiza los datos de un empleado existente.</summary>
    Public Shared Function Actualizar(empleado As Empleado) As Boolean
        Try
            Dim query As String =
                "UPDATE Empleados
                 SET NombreCompleto = @nombre,
                     Cargo = @cargo,
                     Telefono = @telefono,
                     Email = @email,
                     SueldoMensual = @sueldo,
                     FechaContratacion = @fechaContratacion
                 WHERE EmpleadoID = @id"

            DatabaseConnection.ExecuteNonQuery(query,
                New SqlParameter("@nombre", empleado.NombreCompleto),
                New SqlParameter("@cargo", If(empleado.Cargo, "")),
                New SqlParameter("@telefono", If(empleado.Telefono, "")),
                New SqlParameter("@email", If(empleado.Email, "")),
                New SqlParameter("@sueldo", empleado.SueldoMensual),
                New SqlParameter("@fechaContratacion", empleado.FechaContratacion),
                New SqlParameter("@id", empleado.EmpleadoID))

            Logger.Info($"Empleado actualizado: ID {empleado.EmpleadoID}")
            Return True
        Catch ex As Exception
            Logger.Error($"EmpleadoService.Actualizar falló para ID {empleado.EmpleadoID}", ex)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Elimina un empleado — en realidad hace un borrado LÓGICO (EstaActivo = 0),
    ''' nunca un DELETE real, para no perder el historial asociado.
    ''' </summary>
    Public Shared Function Eliminar(empleadoID As Integer) As Boolean
        Try
            Dim query As String = "UPDATE Empleados SET EstaActivo = 0 WHERE EmpleadoID = @id"
            DatabaseConnection.ExecuteNonQuery(query, New SqlParameter("@id", empleadoID))
            Logger.Info($"Empleado desactivado (borrado lógico): ID {empleadoID}")
            Return True
        Catch ex As Exception
            Logger.Error($"EmpleadoService.Eliminar falló para ID {empleadoID}", ex)
            Return False
        End Try
    End Function

End Class
