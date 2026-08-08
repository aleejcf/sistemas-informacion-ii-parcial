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
            Return $"Server={DbServer};Database={DbDatabase};Integrated Security=True;Pooling=True;Min Pool Size=1;Max Pool Size=10;"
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

    Public ReadOnly Property EmailRemitente As String
        Get
            Return Leer("Email.Remitente", "")
        End Get
    End Property

    Public ReadOnly Property EmailAppPassword As String
        Get
            Return Leer("Email.AppPassword", "")
        End Get
    End Property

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
