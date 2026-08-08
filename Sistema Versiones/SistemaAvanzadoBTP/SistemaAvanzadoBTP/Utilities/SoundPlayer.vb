Imports System.IO
Imports System.Windows
Imports System.Windows.Media

''' <summary>
''' Reproduce los efectos de sonido de la interfaz (click, éxito, error) a un
''' volumen controlado. Usa MediaPlayer en vez de System.Media.SoundPlayer
''' porque este último no permite ajustar el volumen.
''' </summary>
Public Module SoundPlayer

    ''' <summary>Volumen de los efectos de sonido, de 0.0 a 1.0. Por defecto bajo (15%).</summary>
    Public Property Volumen As Double = 0.15

    ' Cacheamos las rutas temporales para no re-extraer el recurso en cada clic.
    Private ReadOnly _rutasTemp As New Dictionary(Of String, String)

    Public Sub Click()
        Reproducir("Resources/click.wav")
    End Sub

    Public Sub Exito()
        Reproducir("Resources/exito.wav")
    End Sub

    Public Sub [Error]()
        Reproducir("Resources/error.wav")
    End Sub

    Private Sub Reproducir(rutaRecurso As String)
        Try
            Dim rutaTemp As String = ObtenerRutaTemporal(rutaRecurso)
            If rutaTemp Is Nothing Then Return

            Dim player As New MediaPlayer()
            player.Volume = Math.Max(0.0, Math.Min(1.0, Volumen))
            player.Open(New Uri(rutaTemp, UriKind.Absolute))
            player.Play()

            ' Liberamos el MediaPlayer después de reproducir para no acumular instancias.
            AddHandler player.MediaEnded, Sub()
                                               player.Close()
                                           End Sub

        Catch ex As Exception
            Logger.Warning($"Error reproduciendo sonido '{rutaRecurso}': {ex.Message}")
        End Try
    End Sub

    ''' <summary>
    ''' Extrae el recurso embebido a un archivo temporal una sola vez por sesión,
    ''' y reutiliza esa misma ruta en reproducciones posteriores.
    ''' </summary>
    Private Function ObtenerRutaTemporal(rutaRecurso As String) As String
        If _rutasTemp.ContainsKey(rutaRecurso) Then
            Return _rutasTemp(rutaRecurso)
        End If

        Dim asm   As System.Reflection.Assembly = System.Reflection.Assembly.GetExecutingAssembly()
        Dim clave As String = $"{asm.GetName().Name};component/{rutaRecurso}"

        Dim info As Windows.Resources.StreamResourceInfo =
            Application.GetResourceStream(New Uri(clave, UriKind.Relative))

        If info Is Nothing Then
            Logger.Warning($"Recurso de sonido no encontrado: {clave}")
            Return Nothing
        End If

        Dim rutaTemp As String = Path.Combine(Path.GetTempPath(), "btp_" & Path.GetFileName(rutaRecurso))

        Using fs As New FileStream(rutaTemp, FileMode.Create, FileAccess.Write)
            info.Stream.CopyTo(fs)
        End Using

        _rutasTemp(rutaRecurso) = rutaTemp
        Return rutaTemp
    End Function

End Module
