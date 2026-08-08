Imports System.Data.SqlClient
Imports BCrypt.Net

Public Class AuthService

    Public Shared Function RegistrarUsuario(nombreCompleto As String, email As String,
                                            usuario As String, contrasena As String,
                                            pregunta As String, respuesta As String) As Boolean
        If Not Validator.EsRequerido(nombreCompleto) OrElse
           Not Validator.EsRequerido(email) OrElse
           Not Validator.EsRequerido(usuario) OrElse
           Not Validator.EsRequerido(contrasena) Then
            Logger.Warning("RegistrarUsuario: campos vacíos")
            Return False
        End If
        If Not Validator.EsEmailValido(email) Then
            Logger.Warning($"email inválido '{email}'")
            Return False
        End If
        If Not Validator.EsNombreUsuarioValido(usuario) Then
            Logger.Warning($"usuario inválido '{usuario}'")
            Return False
        End If
        Dim resClave = Validator.ValidarContrasena(contrasena)
        If Not resClave.EsValida Then
            Logger.Warning($"contraseña inválida — {resClave.Mensaje}")
            Return False
        End If
        Try
            Dim hash As String = BCrypt.Net.BCrypt.HashPassword(contrasena, workFactor:=11)
            Dim query As String =
                "INSERT INTO Usuarios (NombreCompleto, Email, Usuario, ContrasenaHash,
                 PreguntaSeguridad, RespuestaSeguridad, EstaActivo)
                 VALUES (@nombre, @email, @usuario, @hash, @pregunta, @respuesta, 1)"
            DatabaseConnection.ExecuteNonQuery(query,
                New SqlParameter("@nombre", nombreCompleto),
                New SqlParameter("@email", email.ToLower().Trim()),
                New SqlParameter("@usuario", usuario.Trim()),
                New SqlParameter("@hash", hash),
                New SqlParameter("@pregunta", If(pregunta, "")),
                New SqlParameter("@respuesta", If(respuesta, "")))
            Logger.Info($"Usuario registrado: {usuario}")
            Return True
        Catch ex As Exception
            Logger.Error($"RegistrarUsuario falló para '{usuario}'", ex)
            Return False
        End Try
    End Function

    Public Shared Function AutenticarUsuario(usuario As String, contrasena As String) As Usuario
        If String.IsNullOrWhiteSpace(usuario) OrElse String.IsNullOrWhiteSpace(contrasena) Then
            Return Nothing
        End If
        Try
            Dim query As String =
                "SELECT UsuarioID, NombreCompleto, Email, Usuario, ContrasenaHash, EstaActivo
                 FROM Usuarios WHERE Usuario = @usuario AND EstaActivo = 1"
            Dim dt = DatabaseConnection.ExecuteQuery(query,
                New SqlParameter("@usuario", usuario.Trim()))
            If dt.Rows.Count = 0 Then
                Logger.Info($"Login fallido — no encontrado: {usuario}")
                Return Nothing
            End If
            Dim fila = dt.Rows(0)
            If Not BCrypt.Net.BCrypt.Verify(contrasena, fila("ContrasenaHash").ToString()) Then
                Logger.Info($"Login fallido — contraseña incorrecta: {usuario}")
                Return Nothing
            End If
            Logger.Info($"Login exitoso: {usuario}")
            Return New Usuario With {
                .UsuarioID = CInt(fila("UsuarioID")),
                .NombreCompleto = fila("NombreCompleto").ToString(),
                .Email = fila("Email").ToString(),
                .NombreUsuario = fila("Usuario").ToString(),
                .EstaActivo = CBool(fila("EstaActivo"))
            }
        Catch ex As Exception
            Logger.Error($"AutenticarUsuario falló para '{usuario}'", ex)
            Return Nothing
        End Try
    End Function

    Public Shared Function UsuarioExiste(usuario As String, email As String) As Boolean
        Try
            Dim query As String =
                "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @usuario OR Email = @email"
            Dim res = DatabaseConnection.ExecuteScalar(query,
                New SqlParameter("@usuario", usuario.Trim()),
                New SqlParameter("@email",   email.ToLower().Trim()))
            Return CInt(res) > 0
        Catch ex As Exception
            Logger.Error("UsuarioExiste falló", ex)
            Return False
        End Try
    End Function

    Public Shared Function GenerarCodigoRecuperacion(email As String) As String
        If Not Validator.EsEmailValido(email) Then Return Nothing
        Dim codigo As String = New Random(Environment.TickCount).Next(100000, 999999).ToString()
        Try
            Dim query As String =
                "UPDATE Usuarios SET CodigoRecuperacion = @codigo,
                 FechaExpiracionCodigoRecuperacion = DATEADD(MINUTE, 30, GETDATE())
                 WHERE Email = @email"
            Dim filas = DatabaseConnection.ExecuteNonQuery(query,
                New SqlParameter("@codigo", codigo),
                New SqlParameter("@email",  email.ToLower().Trim()))
            If filas = 0 Then
                Logger.Warning($"email no registrado '{email}'")
                Return Nothing
            End If
            Logger.Info($"Código generado para: {email}")
            Return codigo
        Catch ex As Exception
            Logger.Error($"GenerarCodigo falló para '{email}'", ex)
            Return Nothing
        End Try
    End Function

    Public Shared Function VerificarCodigoRecuperacion(email As String, codigo As String) As Boolean
        If String.IsNullOrWhiteSpace(email) OrElse String.IsNullOrWhiteSpace(codigo) Then Return False
        Try
            Dim query As String =
                "SELECT COUNT(*) FROM Usuarios WHERE Email = @email
                 AND CodigoRecuperacion = @codigo
                 AND FechaExpiracionCodigoRecuperacion > GETDATE()"
            Dim res = DatabaseConnection.ExecuteScalar(query,
                New SqlParameter("@email",  email.ToLower().Trim()),
                New SqlParameter("@codigo", codigo.Trim()))
            Return CInt(res) > 0
        Catch ex As Exception
            Logger.Error($"VerificarCodigo falló para '{email}'", ex)
            Return False
        End Try
    End Function

    Public Shared Function RestablecerContrasena(email As String, nuevaContrasena As String) As Boolean
        If Not Validator.ValidarContrasena(nuevaContrasena).EsValida Then Return False
        Try
            Dim hash As String = BCrypt.Net.BCrypt.HashPassword(nuevaContrasena, workFactor:=11)
            Dim query As String =
                "UPDATE Usuarios SET ContrasenaHash = @hash,
                 CodigoRecuperacion = NULL, FechaExpiracionCodigoRecuperacion = NULL
                 WHERE Email = @email"
            DatabaseConnection.ExecuteNonQuery(query,
                New SqlParameter("@hash",  hash),
                New SqlParameter("@email", email.ToLower().Trim()))
            Logger.Info($"Contraseña restablecida para: {email}")
            Return True
        Catch ex As Exception
            Logger.Error($"RestablecerContrasena falló para '{email}'", ex)
            Return False
        End Try
    End Function

End Class
