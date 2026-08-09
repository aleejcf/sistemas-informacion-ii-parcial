Imports System.Collections.Generic
Imports System.Data
Imports Microsoft.Data.SqlClient

''' <summary>
''' Capa de servicio para la tabla Clientes. Encapsula todas las consultas SQL
''' relacionadas con clientes — la pantalla nunca habla con SQL directamente,
''' siempre pasa por aquí.
''' </summary>
Public Class ClienteService

    ''' <summary>Obtiene todos los clientes activos, ordenados por nombre.</summary>
    Public Shared Function ObtenerTodos() As List(Of Cliente)
        Dim lista As New List(Of Cliente)
        Try
            Dim query As String =
                "SELECT ClienteID, NombreCompleto, Telefono, Email, Direccion, FechaRegistro, EstaActivo
                 FROM Clientes
                 WHERE EstaActivo = 1
                 ORDER BY ClienteID"

            Dim dt As DataTable = DatabaseConnection.ExecuteQuery(query)

            For Each fila As DataRow In dt.Rows
                lista.Add(New Cliente With {
                    .ClienteID      = CInt(fila("ClienteID")),
                    .NombreCompleto = fila("NombreCompleto").ToString(),
                    .Telefono       = If(IsDBNull(fila("Telefono")), "", fila("Telefono").ToString()),
                    .Email          = If(IsDBNull(fila("Email")), "", fila("Email").ToString()),
                    .Direccion      = If(IsDBNull(fila("Direccion")), "", fila("Direccion").ToString()),
                    .FechaRegistro  = CDate(fila("FechaRegistro")),
                    .EstaActivo     = CBool(fila("EstaActivo"))
                })
            Next

            Logger.Info($"ClienteService.ObtenerTodos: {lista.Count} clientes cargados")
        Catch ex As Exception
            Logger.Error("ClienteService.ObtenerTodos falló", ex)
        End Try
        Return lista
    End Function

    ''' <summary>Busca clientes cuyo nombre, teléfono o email coincida con el texto (para el buscador en vivo).</summary>
    Public Shared Function Buscar(textoBusqueda As String) As List(Of Cliente)
        If String.IsNullOrWhiteSpace(textoBusqueda) Then Return ObtenerTodos()

        Dim lista As New List(Of Cliente)
        Try
            Dim query As String =
                "SELECT ClienteID, NombreCompleto, Telefono, Email, Direccion, FechaRegistro, EstaActivo
                 FROM Clientes
                 WHERE EstaActivo = 1
                   AND (NombreCompleto LIKE @texto OR Telefono LIKE @texto OR Email LIKE @texto)
                 ORDER BY ClienteID"

            Dim dt As DataTable = DatabaseConnection.ExecuteQuery(query,
                New SqlParameter("@texto", $"%{textoBusqueda}%"))

            For Each fila As DataRow In dt.Rows
                lista.Add(New Cliente With {
                    .ClienteID      = CInt(fila("ClienteID")),
                    .NombreCompleto = fila("NombreCompleto").ToString(),
                    .Telefono       = If(IsDBNull(fila("Telefono")), "", fila("Telefono").ToString()),
                    .Email          = If(IsDBNull(fila("Email")), "", fila("Email").ToString()),
                    .Direccion      = If(IsDBNull(fila("Direccion")), "", fila("Direccion").ToString()),
                    .FechaRegistro  = CDate(fila("FechaRegistro")),
                    .EstaActivo     = CBool(fila("EstaActivo"))
                })
            Next
        Catch ex As Exception
            Logger.Error("ClienteService.Buscar falló", ex)
        End Try
        Return lista
    End Function

    ''' <summary>Inserta un nuevo cliente. Devuelve True si se guardó correctamente.</summary>
    Public Shared Function Insertar(cliente As Cliente) As Boolean
        Try
            Dim query As String =
                "INSERT INTO Clientes (NombreCompleto, Telefono, Email, Direccion)
                 VALUES (@nombre, @telefono, @email, @direccion)"

            DatabaseConnection.ExecuteNonQuery(query,
                New SqlParameter("@nombre", cliente.NombreCompleto),
                New SqlParameter("@telefono", If(cliente.Telefono, "")),
                New SqlParameter("@email", If(cliente.Email, "")),
                New SqlParameter("@direccion", If(cliente.Direccion, "")))

            Logger.Info($"Cliente insertado: {cliente.NombreCompleto}")
            Return True
        Catch ex As Exception
            Logger.Error($"ClienteService.Insertar falló para '{cliente.NombreCompleto}'", ex)
            Return False
        End Try
    End Function

    ''' <summary>Actualiza los datos de un cliente existente.</summary>
    Public Shared Function Actualizar(cliente As Cliente) As Boolean
        Try
            Dim query As String =
                "UPDATE Clientes
                 SET NombreCompleto = @nombre,
                     Telefono = @telefono,
                     Email = @email,
                     Direccion = @direccion
                 WHERE ClienteID = @id"

            DatabaseConnection.ExecuteNonQuery(query,
                New SqlParameter("@nombre", cliente.NombreCompleto),
                New SqlParameter("@telefono", If(cliente.Telefono, "")),
                New SqlParameter("@email", If(cliente.Email, "")),
                New SqlParameter("@direccion", If(cliente.Direccion, "")),
                New SqlParameter("@id", cliente.ClienteID))

            Logger.Info($"Cliente actualizado: ID {cliente.ClienteID}")
            Return True
        Catch ex As Exception
            Logger.Error($"ClienteService.Actualizar falló para ID {cliente.ClienteID}", ex)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Elimina un cliente — en realidad hace un borrado LÓGICO (EstaActivo = 0),
    ''' nunca un DELETE real, para no perder el historial asociado.
    ''' </summary>
    Public Shared Function Eliminar(clienteID As Integer) As Boolean
        Try
            Dim query As String = "UPDATE Clientes SET EstaActivo = 0 WHERE ClienteID = @id"
            DatabaseConnection.ExecuteNonQuery(query, New SqlParameter("@id", clienteID))
            Logger.Info($"Cliente desactivado (borrado lógico): ID {clienteID}")
            Return True
        Catch ex As Exception
            Logger.Error($"ClienteService.Eliminar falló para ID {clienteID}", ex)
            Return False
        End Try
    End Function

End Class
