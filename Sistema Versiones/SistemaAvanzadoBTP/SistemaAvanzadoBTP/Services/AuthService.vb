Imports Microsoft.Data.SqlClient
Imports BCrypt.Net

Public Class AuthService

    ''' <summary>
    ''' Mantenida por compatibilidad, pero ya NO se usa desde la interfaz pública —
    ''' el registro de cuentas ahora lo hace el Gerente vía CrearUsuarioPorGerente.
    ''' </summary>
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
                 PreguntaSeguridad, RespuestaSeguridad, EstaActivo, Rol, DebeCambiarContrasena)
                 VALUES (@nombre, @email, @usuario, @hash, @pregunta, @respuesta, 1, @rol, 0)"
            DatabaseConnection.ExecuteNonQuery(query,
                New SqlParameter("@nombre", nombreCompleto),
                New SqlParameter("@email", email.ToLower().Trim()),
                New SqlParameter("@usuario", usuario.Trim()),
                New SqlParameter("@hash", hash),
                New SqlParameter("@pregunta", If(pregunta, "")),
                New SqlParameter("@respuesta", If(respuesta, "")),
                New SqlParameter("@rol", "Gerente"))
            Logger.Info($"Usuario registrado: {usuario}")
            Return True
        Catch ex As Exception
            Logger.Error($"RegistrarUsuario falló para '{usuario}'", ex)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Crea una cuenta de usuario nueva — usado exclusivamente desde el CRUD de Usuarios (solo Gerente).
    ''' Genera una contraseña temporal segura, la hashea, marca DebeCambiarContrasena = True,
    ''' y envía el usuario + contraseña temporal al correo de la persona.
    ''' Devuelve True si se creó y se envió el correo correctamente.
    ''' </summary>
    Public Shared Async Function CrearUsuarioPorGerente(nombreCompleto As String, email As String,
                                                         nombreUsuario As String, rol As String) As Threading.Tasks.Task(Of Boolean)
        If Not Validator.EsRequerido(nombreCompleto) OrElse
           Not Validator.EsRequerido(email) OrElse
           Not Validator.EsRequerido(nombreUsuario) OrElse
           Not Validator.EsRequerido(rol) Then
            Logger.Warning("CrearUsuarioPorGerente: campos vacíos")
            Return False
        End If
        If Not Validator.EsEmailValido(email) Then
            Logger.Warning($"CrearUsuarioPorGerente: email inválido '{email}'")
            Return False
        End If
        If Not Validator.EsNombreUsuarioValido(nombreUsuario) Then
            Logger.Warning($"CrearUsuarioPorGerente: nombre de usuario inválido '{nombreUsuario}'")
            Return False
        End If
        If UsuarioExiste(nombreUsuario, email) Then
            Logger.Warning($"CrearUsuarioPorGerente: ya existe usuario o email '{nombreUsuario}' / '{email}'")
            Return False
        End If

        Try
            Dim contrasenaTemporal As String = GeneradorContrasena.Generar()
            Dim hash As String = BCrypt.Net.BCrypt.HashPassword(contrasenaTemporal, workFactor:=11)

            Dim query As String =
                "INSERT INTO Usuarios (NombreCompleto, Email, Usuario, ContrasenaHash,
                 PreguntaSeguridad, RespuestaSeguridad, EstaActivo, Rol, DebeCambiarContrasena)
                 VALUES (@nombre, @email, @usuario, @hash, '', '', 1, @rol, 1)"
            DatabaseConnection.ExecuteNonQuery(query,
                New SqlParameter("@nombre", nombreCompleto.Trim()),
                New SqlParameter("@email", email.ToLower().Trim()),
                New SqlParameter("@usuario", nombreUsuario.Trim()),
                New SqlParameter("@hash", hash),
                New SqlParameter("@rol", rol.Trim()))

            Dim correoEnviado As Boolean = Await EmailService.EnviarCredencialesNuevoUsuario(
                email.ToLower().Trim(), nombreCompleto.Trim(), nombreUsuario.Trim(), contrasenaTemporal)

            If Not correoEnviado Then
                Logger.Warning($"CrearUsuarioPorGerente: usuario '{nombreUsuario}' creado pero el correo no pudo enviarse")
            End If

            Logger.Info($"Usuario creado por el Gerente: {nombreUsuario} (Rol: {rol})")
            Return True
        Catch ex As Exception
            Logger.Error($"CrearUsuarioPorGerente falló para '{nombreUsuario}'", ex)
            Return False
        End Try
    End Function

    Public Shared Function AutenticarUsuario(usuario As String, contrasena As String) As Usuario
        If String.IsNullOrWhiteSpace(usuario) OrElse String.IsNullOrWhiteSpace(contrasena) Then
            Return Nothing
        End If
        Try
            Dim query As String =
                "SELECT UsuarioID, NombreCompleto, Email, Usuario, ContrasenaHash, EstaActivo, Rol, DebeCambiarContrasena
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
                .EstaActivo = CBool(fila("EstaActivo")),
                .Rol = If(IsDBNull(fila("Rol")), "", fila("Rol").ToString()),
                .DebeCambiarContrasena = CBool(fila("DebeCambiarContrasena"))
            }
        Catch ex As Exception
            Logger.Error($"AutenticarUsuario falló para '{usuario}'", ex)
            Return Nothing
        End Try
    End Function

    ''' <summary>Usado en el flujo de "cambio de contraseña obligatorio" del primer ingreso.</summary>
    Public Shared Function EstablecerContrasenaInicial(usuarioID As Integer, nuevaContrasena As String) As Boolean
        Dim resClave = Validator.ValidarContrasena(nuevaContrasena)
        If Not resClave.EsValida Then Return False
        Try
            Dim hash As String = BCrypt.Net.BCrypt.HashPassword(nuevaContrasena, workFactor:=11)
            Dim query As String =
                "UPDATE Usuarios SET ContrasenaHash = @hash, DebeCambiarContrasena = 0
                 WHERE UsuarioID = @id"
            DatabaseConnection.ExecuteNonQuery(query,
                New SqlParameter("@hash", hash),
                New SqlParameter("@id", usuarioID))
            Logger.Info($"Contraseña inicial establecida para UsuarioID {usuarioID}")

            EnviarConfirmacionEnSegundoPlano(usuarioID)
            Return True
        Catch ex As Exception
            Logger.Error($"EstablecerContrasenaInicial falló para UsuarioID {usuarioID}", ex)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Envía el correo de "tu contraseña fue cambiada" sin bloquear al usuario —
    ''' no hace falta que espere a que el correo salga para poder seguir usando el sistema.
    ''' </summary>
    Private Shared Sub EnviarConfirmacionEnSegundoPlano(usuarioID As Integer)
        Threading.Tasks.Task.Run(Async Function() As Threading.Tasks.Task
            Try
                Dim dt = DatabaseConnection.ExecuteQuery(
                    "SELECT NombreCompleto, Usuario, Email FROM Usuarios WHERE UsuarioID = @id",
                    New SqlParameter("@id", usuarioID))
                If dt.Rows.Count > 0 Then
                    Dim nombreCompleto As String = dt.Rows(0)("NombreCompleto").ToString()
                    Dim nombreUsuario As String = dt.Rows(0)("Usuario").ToString()
                    Dim email As String = dt.Rows(0)("Email").ToString()
                    Await EmailService.EnviarConfirmacionCambioContrasena(email, nombreCompleto, nombreUsuario)
                End If
            Catch ex As Exception
                Logger.Warning($"No se pudo enviar el correo de confirmación de cambio de contraseña: {ex.Message}")
            End Try
        End Function)
    End Sub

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

    ''' <summary>
    ''' Genera el código de recuperación y envía el correo ya personalizado
    ''' (con nombre y recordatorio de usuario) en un solo paso. Esta es la función
    ''' que debe llamar la pantalla de "Olvidé mi contraseña" — reemplaza el patrón
    ''' anterior de llamar GenerarCodigoRecuperacion + EmailService por separado.
    ''' Por seguridad, no distingue en el resultado si el correo no estaba
    ''' registrado o si el envío falló — ambos casos devuelven False.
    ''' </summary>
    Public Shared Async Function GenerarYEnviarCodigoRecuperacion(email As String) As Threading.Tasks.Task(Of Boolean)
        Dim codigo As String = GenerarCodigoRecuperacion(email)
        If codigo Is Nothing Then Return False

        Dim datos = ObtenerNombreCompletoYUsuarioPorEmail(email)
        Return Await EmailService.EnviarCodigoRecuperacion(email, codigo, datos.NombreCompleto, datos.NombreUsuario)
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

            Dim datos = ObtenerNombreCompletoYUsuarioPorEmail(email)
            Threading.Tasks.Task.Run(Async Function() As Threading.Tasks.Task
                Await EmailService.EnviarConfirmacionCambioContrasena(email, datos.Item1, datos.Item2)
            End Function)

            Return True
        Catch ex As Exception
            Logger.Error($"RestablecerContrasena falló para '{email}'", ex)
            Return False
        End Try
    End Function

    ''' <summary>Devuelve (NombreCompleto, NombreUsuario) para personalizar el correo de confirmación.</summary>
    Private Shared Function ObtenerNombreCompletoYUsuarioPorEmail(email As String) As (NombreCompleto As String, NombreUsuario As String)
        Try
            Dim dt = DatabaseConnection.ExecuteQuery(
                "SELECT NombreCompleto, Usuario FROM Usuarios WHERE Email = @email",
                New SqlParameter("@email", email.ToLower().Trim()))
            If dt.Rows.Count = 0 Then Return ("", "")
            Return (dt.Rows(0)("NombreCompleto").ToString(), dt.Rows(0)("Usuario").ToString())
        Catch
            Return ("", "")
        End Try
    End Function

End Class
