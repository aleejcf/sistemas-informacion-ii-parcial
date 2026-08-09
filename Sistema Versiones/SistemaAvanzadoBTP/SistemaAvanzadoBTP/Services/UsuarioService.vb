Imports System.Collections.Generic
Imports System.Data
Imports Microsoft.Data.SqlClient

''' <summary>
''' Capa de servicio para la GESTIÓN de la tabla Usuarios (listar, buscar, editar datos
''' básicos, desactivar). La creación de cuentas y todo lo relacionado con contraseñas
''' vive en AuthService — aquí nunca se toca ContrasenaHash.
''' </summary>
Public Class UsuarioService

    ''' <summary>Obtiene todos los usuarios activos, sin exponer campos sensibles.</summary>
    Public Shared Function ObtenerTodos() As List(Of Usuario)
        Dim lista As New List(Of Usuario)
        Try
            Dim query As String =
                "SELECT UsuarioID, NombreCompleto, Email, Usuario, FechaRegistro, EstaActivo, Rol, DebeCambiarContrasena
                 FROM Usuarios
                 WHERE EstaActivo = 1
                 ORDER BY NombreCompleto"

            Dim dt As DataTable = DatabaseConnection.ExecuteQuery(query)

            For Each fila As DataRow In dt.Rows
                lista.Add(MapearFila(fila))
            Next

            Logger.Info($"UsuarioService.ObtenerTodos: {lista.Count} usuarios cargados")
        Catch ex As Exception
            Logger.Error("UsuarioService.ObtenerTodos falló", ex)
        End Try
        Return lista
    End Function

    ''' <summary>Busca usuarios cuyo nombre, usuario o email coincida con el texto.</summary>
    Public Shared Function Buscar(textoBusqueda As String) As List(Of Usuario)
        If String.IsNullOrWhiteSpace(textoBusqueda) Then Return ObtenerTodos()

        Dim lista As New List(Of Usuario)
        Try
            Dim query As String =
                "SELECT UsuarioID, NombreCompleto, Email, Usuario, FechaRegistro, EstaActivo, Rol, DebeCambiarContrasena
                 FROM Usuarios
                 WHERE EstaActivo = 1
                   AND (NombreCompleto LIKE @texto OR Usuario LIKE @texto OR Email LIKE @texto OR Rol LIKE @texto)
                 ORDER BY NombreCompleto"

            Dim dt As DataTable = DatabaseConnection.ExecuteQuery(query,
                New SqlParameter("@texto", $"%{textoBusqueda}%"))

            For Each fila As DataRow In dt.Rows
                lista.Add(MapearFila(fila))
            Next
        Catch ex As Exception
            Logger.Error("UsuarioService.Buscar falló", ex)
        End Try
        Return lista
    End Function

    ''' <summary>Actualiza datos básicos de un usuario existente (nombre, email, rol). No toca la contraseña.</summary>
    Public Shared Function Actualizar(usuario As Usuario) As Boolean
        Try
            Dim query As String =
                "UPDATE Usuarios
                 SET NombreCompleto = @nombre,
                     Email = @email,
                     Rol = @rol
                 WHERE UsuarioID = @id"

            DatabaseConnection.ExecuteNonQuery(query,
                New SqlParameter("@nombre", usuario.NombreCompleto),
                New SqlParameter("@email", usuario.Email),
                New SqlParameter("@rol", usuario.Rol),
                New SqlParameter("@id", usuario.UsuarioID))

            Logger.Info($"Usuario actualizado: ID {usuario.UsuarioID}")
            Return True
        Catch ex As Exception
            Logger.Error($"UsuarioService.Actualizar falló para ID {usuario.UsuarioID}", ex)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Desactiva un usuario — borrado LÓGICO (EstaActivo = 0), nunca DELETE real.
    ''' Un usuario desactivado ya no puede iniciar sesión (AuthService filtra por EstaActivo = 1).
    ''' </summary>
    Public Shared Function Eliminar(usuarioID As Integer) As Boolean
        Try
            Dim query As String = "UPDATE Usuarios SET EstaActivo = 0 WHERE UsuarioID = @id"
            DatabaseConnection.ExecuteNonQuery(query, New SqlParameter("@id", usuarioID))
            Logger.Info($"Usuario desactivado (borrado lógico): ID {usuarioID}")
            Return True
        Catch ex As Exception
            Logger.Error($"UsuarioService.Eliminar falló para ID {usuarioID}", ex)
            Return False
        End Try
    End Function

    Private Shared Function MapearFila(fila As DataRow) As Usuario
        Return New Usuario With {
            .UsuarioID = CInt(fila("UsuarioID")),
            .NombreCompleto = fila("NombreCompleto").ToString(),
            .Email = If(IsDBNull(fila("Email")), "", fila("Email").ToString()),
            .NombreUsuario = fila("Usuario").ToString(),
            .FechaRegistro = CDate(fila("FechaRegistro")),
            .EstaActivo = CBool(fila("EstaActivo")),
            .Rol = If(IsDBNull(fila("Rol")), "", fila("Rol").ToString()),
            .DebeCambiarContrasena = CBool(fila("DebeCambiarContrasena"))
        }
    End Function

End Class
