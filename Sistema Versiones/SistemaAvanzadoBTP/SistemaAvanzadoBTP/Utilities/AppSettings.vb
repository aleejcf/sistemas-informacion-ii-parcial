Imports System.Configuration
Imports System.IO

Public Module AppSettings

    Public ReadOnly Property DbServer As String
        Get
            Return Leer("DB.Server", ".\SQLEXPRESS")
        End Get
    End Property

    Public ReadOnly Property DbDatabase As String
        Get
            Return Leer("DB.Database", "SistemaAvanzadoBTP")
        End Get
    End Property

    Public ReadOnly Property ConnectionString As String
        Get
            ' TrustServerCertificate=True: Microsoft.Data.SqlClient, a diferencia del
            ' System.Data.SqlClient de antes, exige TLS válido por defecto (Encrypt=True
            ' implícito). Un SQL Server local con certificado autofirmado no lo pasa, y
            ' sin esto la conexión falla con "cadena de certificación no es de confianza"
            ' aunque el servidor esté disponible y las credenciales sean correctas.
            Return $"Server={DbServer};Database={DbDatabase};Integrated Security=True" &
                   $";TrustServerCertificate=True;Pooling=True;Min Pool Size=1;Max Pool Size=10;"
        End Get
    End Property

    Public ReadOnly Property ProgramasRuta As String
        Get
            Dim raw As String = Leer("Programas.Ruta", "Programas Alejandro Calderon")
            If Not Path.IsPathRooted(raw) Then
                Return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, raw)
            End If
            Return raw
        End Get
    End Property

    Public ReadOnly Property ProgramasExcluir As HashSet(Of String)
        Get
            Dim raw As String = Leer("Programas.Excluir", "imagenes,musica")
            Dim items = raw.Split(","c).Select(Function(s) s.Trim().ToLower())
            Return New HashSet(Of String)(items)
        End Get
    End Property

    ' ── Email ────────────────────────────────────────────────────────────────

    ' Estas dos NO salen de App.config, a diferencia del resto de ajustes.
    '
    ' App.config es parte del proyecto: se copia a la salida, se entrega con el
    ' codigo y viaja dentro del .zip. Guardar ahi la contrasena de aplicacion de
    ' Gmail equivale a publicarla, y de hecho ya paso: se fue dentro del paquete
    ' de esta version. Si un archivo se entrega con el proyecto, no puede guardar
    ' secretos, da igual la extension que tenga.
    '
    ' Se leen de %APPDATA%\SistemaAvanzadoBTP\correo.config, que vive fuera de la
    ' carpeta del proyecto y por tanto no se entrega ni se versiona nunca.

    Public ReadOnly Property EmailRemitente As String
        Get
            Return LeerDelCorreo("remitente")
        End Get
    End Property

    Public ReadOnly Property EmailAppPassword As String
        Get
            Return LeerDelCorreo("clave")
        End Get
    End Property

    Public ReadOnly Property RutaCorreoConfig As String
        Get
            Dim carpeta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SistemaAvanzadoBTP")
            Directory.CreateDirectory(carpeta)
            Return Path.Combine(carpeta, "correo.config")
        End Get
    End Property

    ''' <summary>Lee una clave del archivo de correo. Nunca lanza: si no existe o
    ''' esta a medias devuelve vacio, y sin credenciales el envio no se intenta.</summary>
    Private Function LeerDelCorreo(clave As String) As String
        Try
            If Not File.Exists(RutaCorreoConfig) Then Return ""

            For Each linea In File.ReadAllLines(RutaCorreoConfig)
                Dim limpia = linea.Trim()
                If limpia = "" OrElse limpia.StartsWith("#") Then Continue For

                Dim igual = limpia.IndexOf("="c)
                If igual <= 0 Then Continue For
                If limpia.Substring(0, igual).Trim().ToLower() <> clave Then Continue For

                Dim valor = limpia.Substring(igual + 1).Trim()
                ' Google enseña la clave en grupos de cuatro solo para poder leerla;
                ' copiados tal cual, esos espacios hacen fallar la autenticacion
                If clave = "clave" Then valor = valor.Replace(" ", "").Replace(vbTab, "")
                Return valor
            Next

        Catch
            ' Un archivo mal escrito no puede impedir que arranque el sistema
        End Try

        Return ""
    End Function

    ''' <summary>Deja la plantilla lista para rellenar la primera vez.</summary>
    Public Sub CrearPlantillaCorreoSiFalta()
        Try
            If File.Exists(RutaCorreoConfig) Then Return

            File.WriteAllText(RutaCorreoConfig,
"# ============================================================================
#  Sistema Avanzado BTP — configuración del correo saliente
# ============================================================================
#  Contraseña de aplicación de Google (no la del correo):
#  https://myaccount.google.com/apppasswords
#
#  Este archivo NO forma parte del proyecto y no se entrega con él.
# ============================================================================

remitente =
clave     =
", Text.Encoding.UTF8)

        Catch
        End Try
    End Sub

    Public ReadOnly Property EmailSmtpServer As String
        Get
            Return Leer("Email.SmtpServer", "smtp.gmail.com")
        End Get
    End Property

    Public ReadOnly Property EmailSmtpPuerto As Integer
        Get
            Return Integer.Parse(Leer("Email.SmtpPuerto", "587"))
        End Get
    End Property

    ' ── Seguridad ────────────────────────────────────────────────────────────

    Public ReadOnly Property LongitudMinContrasena As Integer
        Get
            Return Integer.Parse(Leer("Seguridad.LongitudMinContrasena", "6"))
        End Get
    End Property

    ' ── Log ──────────────────────────────────────────────────────────────────

    Public ReadOnly Property LogModo As String
        Get
            Return Leer("Log.Modo", "archivo").ToLower()
        End Get
    End Property

    Public ReadOnly Property LogArchivo As String
        Get
            Dim rel As String = Leer("Log.Archivo", "logs\sistema.log")
            If Not Path.IsPathRooted(rel) Then
                Return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rel)
            End If
            Return rel
        End Get
    End Property

    ' ── Interno ──────────────────────────────────────────────────────────────

    Private Function Leer(clave As String, valorPorDefecto As String) As String
        Dim valor As String = ConfigurationManager.AppSettings(clave)
        Return If(String.IsNullOrWhiteSpace(valor), valorPorDefecto, valor)
    End Function

End Module
