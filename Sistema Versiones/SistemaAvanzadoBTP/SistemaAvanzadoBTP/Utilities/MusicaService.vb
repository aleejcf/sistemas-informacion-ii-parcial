Imports System.IO
Imports System.Windows.Media

''' <summary>
''' Servicio global de música de fondo. Vive durante toda la sesión de la app.
''' Se inicializa una sola vez en Application_Startup y persiste entre ventanas.
'''
''' El MP3 debe estar en:
'''   Resources\musica_fondo.mp3
'''   Build Action  = Content
'''   Copy to Output Directory = Copy always
'''
''' Uso:
'''   MusicaService.Iniciar()   ' en App al arrancar
'''   MusicaService.Detener()   ' opcional, p.ej. al cerrar sesión
'''   MusicaService.Volumen     ' property 0.0 a 1.0
''' </summary>
Public Module MusicaService

    Private _player   As MediaPlayer
    Private _rutaMP3  As String
    Private _iniciado As Boolean = False
    Private _volumenPrevio As Double = 0.5
    Private _muteado As Boolean = False

    ''' <summary>Volumen de 0.0 (silencio) a 1.0 (máximo). Por defecto 0.5 (mitad).</summary>
    Public Property Volumen As Double
        Get
            Return If(_player IsNot Nothing, _player.Volume, 0.5)
        End Get
        Set(value As Double)
            If _player IsNot Nothing Then
                _player.Volume = Math.Max(0.0, Math.Min(1.0, value))
            End If
        End Set
    End Property

    ''' <summary>Indica si la música está actualmente muteada.</summary>
    Public ReadOnly Property EstaMuteado As Boolean
        Get
            Return _muteado
        End Get
    End Property

    ''' <summary>
    ''' Alterna entre silenciar y restaurar el volumen anterior.
    ''' Úsalo desde el botón de mute en la interfaz. Devuelve True si quedó muteada.
    ''' </summary>
    Public Function AlternarMute() As Boolean
        If _player Is Nothing Then Return _muteado

        If _muteado Then
            _player.Volume = _volumenPrevio
            _muteado = False
        Else
            _volumenPrevio = If(_player.Volume > 0, _player.Volume, 0.5)
            _player.Volume = 0.0
            _muteado = True
        End If

        Logger.Info($"Música de fondo {If(_muteado, "muteada", "reactivada")}")
        Return _muteado
    End Function

    ''' <summary>
    ''' Inicia la música de fondo. Llamar una sola vez desde Application_Startup.
    ''' Si ya está iniciada, no hace nada (idempotente).
    ''' </summary>
    Public Sub Iniciar()
        If _iniciado Then Return

        Try
            ' Ruta relativa al ejecutable → Resources\musica_fondo.mp3
            _rutaMP3 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "musica_fondo.mp3")

            If Not File.Exists(_rutaMP3) Then
                Logger.Warning($"Música de fondo no encontrada: {_rutaMP3}")
                Return
            End If

            _player        = New MediaPlayer()
            _player.Volume = 0.5   ' volumen medio

            ' MediaEnded se dispara al terminar → volvemos a abrir y reproducir (loop manual)
            AddHandler _player.MediaEnded, AddressOf AlTerminar

            _player.Open(New Uri(_rutaMP3, UriKind.Absolute))
            _player.Play()

            _iniciado = True
            Logger.Info("Música de fondo iniciada")

        Catch ex As Exception
            Logger.Warning($"Error iniciando música de fondo: {ex.Message}")
        End Try
    End Sub

    ''' <summary>Detiene la música completamente.</summary>
    Public Sub Detener()
        Try
            If _player IsNot Nothing Then
                _player.Stop()
                _player.Close()
                _iniciado = False
                Logger.Info("Música de fondo detenida")
            End If
        Catch ex As Exception
            Logger.Warning($"Error deteniendo música: {ex.Message}")
        End Try
    End Sub

    ''' <summary>Pausa la reproducción.</summary>
    Public Sub Pausar()
        _player?.Pause()
    End Sub

    ''' <summary>Reanuda si estaba pausada.</summary>
    Public Sub Reanudar()
        _player?.Play()
    End Sub

    ' ── Interno: loop ────────────────────────────────────────────────────────

    Private Sub AlTerminar(sender As Object, e As EventArgs)
        Try
            ' Reabrimos desde el inicio para hacer loop
            _player.Position = TimeSpan.Zero
            _player.Play()
        Catch ex As Exception
            Logger.Warning($"Error en loop de música: {ex.Message}")
        End Try
    End Sub

End Module
