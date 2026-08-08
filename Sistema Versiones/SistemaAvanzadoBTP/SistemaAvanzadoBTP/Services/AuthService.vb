Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BCrypt.Net
Imports SistemaAvanzadoBTP.Models

Namespace SistemaAvanzadoBTP.Services
    Public Class AuthService
        Public Shared Function RegistrarUsuario(nombreCompleto As String, email As String,
            usuario As String, contrasena As String, pregunta As String, respuesta As String) As Boolean

            ' Validaciones
            If String.IsNullOrWhiteSpace(nombreCompleto) OrElse
               String.IsNullOrWhiteSpace(email) OrElse
               String.IsNullOrWhiteSpace(usuario) OrElse
               String.IsNullOrWhiteSpace(contrasena) Then
                Return False
            End If

            ' Validar email
            If Not ValidarEmail(email) Then
                Return False
            End If

            ' Hash de contraseña
            Dim hash As String = BCrypt.Net.BCrypt.HashPassword(contrasena)

            Try
                Using conn As SqlConnection = DatabaseConnection.GetConnection()
                    conn.Open()
                    Dim query As String = "INSERT INTO Usuarios 
                        (NombreCompleto, Email, Usuario, ContrasenaHash, PreguntaSeguridad, RespuestaSeguridad, EstaActivo)
                        VALUES (@nombre, @email, @usuario, @hash, @pregunta, @respuesta, 1)"

                    Dim cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nombre", nombreCompleto)
                    cmd.Parameters.AddWithValue("@email", email)
                    cmd.Parameters.AddWithValue("@usuario", usuario)
                    cmd.Parameters.AddWithValue("@hash", hash)
                    cmd.Parameters.AddWithValue("@pregunta", If(pregunta, ""))
                    cmd.Parameters.AddWithValue("@respuesta", If(respuesta, ""))

                    cmd.ExecuteNonQuery()
                    Return True
                End Using
            Catch
                Return False
            End Try
        End Function
        Public Shared Function AutenticarUsuario(usuario As String, contrasena As String) As SistemaAvanzadoBTP.Models.Usuario
            Try
                Using conn As SqlConnection = DatabaseConnection.GetConnection()
                    conn.Open()
                    Dim query As String = "SELECT * FROM Usuarios WHERE Usuario = @usuario AND EstaActivo = 1"
                    Dim cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@usuario", usuario)

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim hashGuardado As String = reader("ContrasenaHash").ToString()

                            If BCrypt.Net.BCrypt.Verify(contrasena, hashGuardado) Then
                                Dim nuevoUsuario As New SistemaAvanzadoBTP.Models.Usuario With {
                                    .UsuarioID = CInt(reader("UsuarioID")),
                                    .NombreCompleto = reader("NombreCompleto").ToString(),
                                    .Email = reader("Email").ToString(),
                                    .NombreUsuario = reader("Usuario").ToString(),
                                    .EstaActivo = CBool(reader("EstaActivo"))
                                }
                                Return nuevoUsuario
                            End If
                        End If
                    End Using
                End Using
            Catch
                Return Nothing
            End Try

            Return Nothing
        End Function

        Public Shared Function UsuarioExiste(usuario As String, email As String) As Boolean
            Try
                Using conn As SqlConnection = DatabaseConnection.GetConnection()
                    conn.Open()
                    Dim query As String = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @usuario OR Email = @email"
                    Dim cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@usuario", usuario)
                    cmd.Parameters.AddWithValue("@email", email)

                    Dim count As Integer = CInt(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            Catch
                Return False
            End Try
        End Function

        Public Shared Function ValidarEmail(email As String) As Boolean
            Try
                Dim addr As New System.Net.Mail.MailAddress(email)
                Return addr.Address = email
            Catch
                Return False
            End Try
        End Function

        Public Shared Function GenerarCodigoRecuperacion(email As String) As String
            Dim codigo As String = New Random().Next(100000, 999999).ToString()

            Try
                Using conn As SqlConnection = DatabaseConnection.GetConnection()
                    conn.Open()
                    Dim query As String = "UPDATE Usuarios 
                        SET CodigoRecuperacion = @codigo, 
                            FechaExpiracionCodigoRecuperacion = DATEADD(MINUTE, 30, GETDATE())
                        WHERE Email = @email"

                    Dim cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@codigo", codigo)
                    cmd.Parameters.AddWithValue("@email", email)
                    cmd.ExecuteNonQuery()

                    Return codigo
                End Using
            Catch
                Return Nothing
            End Try
        End Function

        Public Shared Function VerificarCodigoRecuperacion(email As String, codigo As String) As Boolean
            Try
                Using conn As SqlConnection = DatabaseConnection.GetConnection()
                    conn.Open()
                    Dim query As String = "SELECT COUNT(*) FROM Usuarios 
                        WHERE Email = @email 
                        AND CodigoRecuperacion = @codigo 
                        AND FechaExpiracionCodigoRecuperacion > GETDATE()"

                    Dim cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@email", email)
                    cmd.Parameters.AddWithValue("@codigo", codigo)

                    Dim count As Integer = CInt(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            Catch
                Return False
            End Try
        End Function

        Public Shared Function RestablecerContrasena(email As String, nuevaContrasena As String) As Boolean
            Dim hash As String = BCrypt.Net.BCrypt.HashPassword(nuevaContrasena)

            Try
                Using conn As SqlConnection = DatabaseConnection.GetConnection()
                    conn.Open()
                    Dim query As String = "UPDATE Usuarios 
                        SET ContrasenaHash = @hash, CodigoRecuperacion = NULL
                        WHERE Email = @email"

                    Dim cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@hash", hash)
                    cmd.Parameters.AddWithValue("@email", email)
                    cmd.ExecuteNonQuery()

                    Return True
                End Using
            Catch
                Return False
            End Try
        End Function
    End Class
End Namespace
