Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Media
Imports System.Windows.Threading

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class MainView
        Inherits Window

        Private _todosProgramas As List(Of Programa)
        Private _reloj As DispatcherTimer
        Private _timerNotificacion As DispatcherTimer

        Public Sub New()
            InitializeComponent()
            CargarDatos()
            InicializarReloj()
            Logger.Info("MainView inicializado")
        End Sub

        Private Sub CargarDatos()
            Dim usuario As Usuario = CType(Application.Current.Properties("UsuarioActual"), Usuario)
            If usuario IsNot Nothing Then
                TxtNombreUsuario.Text = usuario.NombreCompleto
                Logger.Info($"Sesión activa: {usuario.NombreUsuario}")
            End If
            _todosProgramas = ProgramLauncher.ObtenerProgramas()
            MostrarProgramas(_todosProgramas)
        End Sub

        Private Sub InicializarReloj()
            _reloj = New DispatcherTimer() With {.Interval = TimeSpan.FromSeconds(1)}
            AddHandler _reloj.Tick, Sub() ActualizarReloj()
            _reloj.Start()
            ActualizarReloj()
        End Sub

        Private Sub ActualizarReloj()
            TxtHora.Text  = DateTime.Now.ToString("HH:mm:ss")
            TxtFecha.Text = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy")
        End Sub

        Private Sub MostrarProgramas(programas As List(Of Programa))
            ItemsProgramas.ItemsSource = programas
        End Sub

        Private Sub TxtBuscador_TextChanged(sender As Object, e As TextChangedEventArgs)
            Dim texto As String = TxtBuscador.Text.ToLower().Trim()
            If PlaceholderBuscador IsNot Nothing Then
                PlaceholderBuscador.Visibility =
                    If(String.IsNullOrWhiteSpace(TxtBuscador.Text),
                       Visibility.Visible, Visibility.Collapsed)
            End If
            If String.IsNullOrWhiteSpace(texto) Then
                MostrarProgramas(_todosProgramas)
            Else
                MostrarProgramas(_todosProgramas.Where(Function(p)
                    Return p.Nombre.ToLower().Contains(texto) OrElse
                           p.NombreLimpio.ToLower().Contains(texto)
                End Function).ToList())
            End If
        End Sub

        Private Sub Border_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Dim border As Border = CType(sender, Border)
            Dim programa As Programa = CType(border.DataContext, Programa)
            If programa Is Nothing Then Return
            border.Background = New SolidColorBrush(Color.FromRgb(0, 188, 212))
            ReproducirSonidoClick()
            If ProgramLauncher.LanzarPrograma(programa.RutaEjecutable) Then
                MostrarNotificacion($"✓  {programa.NombreLimpio} iniciado", True)
            Else
                MostrarNotificacion($"✗  No se pudo abrir {programa.NombreLimpio}", False)
            End If
            Dim t As New DispatcherTimer() With {.Interval = TimeSpan.FromMilliseconds(200)}
            AddHandler t.Tick, Sub()
                                   border.Background = New SolidColorBrush(Colors.White)
                                   t.Stop()
                               End Sub
            t.Start()
        End Sub

        Private Sub MostrarNotificacion(mensaje As String, esExito As Boolean)
            If BrdNotificacion Is Nothing OrElse TxtNotificacion Is Nothing Then Return
            TxtNotificacion.Text = mensaje
            BrdNotificacion.Background = New SolidColorBrush(
                If(esExito, Color.FromArgb(230, 30, 140, 80), Color.FromArgb(230, 200, 40, 50)))
            BrdNotificacion.Visibility = Visibility.Visible
            If _timerNotificacion IsNot Nothing Then _timerNotificacion.Stop()
            _timerNotificacion = New DispatcherTimer() With {.Interval = TimeSpan.FromSeconds(3)}
            AddHandler _timerNotificacion.Tick, Sub()
                                                    BrdNotificacion.Visibility = Visibility.Collapsed
                                                    _timerNotificacion.Stop()
                                                End Sub
            _timerNotificacion.Start()
        End Sub

        Private Sub ReproducirSonidoClick()
            Try
                Dim ruta As String = AppSettings.SonidoClick
                If System.IO.File.Exists(ruta) Then
                    Dim player As New System.Media.SoundPlayer(ruta)
                    player.Play()
                End If
            Catch ex As Exception
                Logger.Warning($"Sonido: {ex.Message}")
            End Try
        End Sub

        Private Sub BtnInicio_Click(sender As Object, e As RoutedEventArgs)
            TxtTituloPrincipal.Text    = "INICIO"
            TxtSubtituloPrincipal.Text = "Panel de bienvenida"
        End Sub

        Private Sub BtnProgramas_Click(sender As Object, e As RoutedEventArgs)
            TxtTituloPrincipal.Text    = "PROGRAMAS"
            TxtSubtituloPrincipal.Text = "Selecciona un programa para ejecutar"
        End Sub

        Private Sub BtnConfiguracion_Click(sender As Object, e As RoutedEventArgs)
            TxtTituloPrincipal.Text    = "CONFIGURACIÓN"
            TxtSubtituloPrincipal.Text = "Ajusta los parámetros del sistema"
            MessageBox.Show("En desarrollo", "Configuración", MessageBoxButton.OK, MessageBoxImage.Information)
        End Sub

        Private Sub BtnReportes_Click(sender As Object, e As RoutedEventArgs)
            TxtTituloPrincipal.Text    = "REPORTES"
            TxtSubtituloPrincipal.Text = "Visualiza reportes del sistema"
            MessageBox.Show("En desarrollo", "Reportes", MessageBoxButton.OK, MessageBoxImage.Information)
        End Sub

        Private Sub BtnAcercaDe_Click(sender As Object, e As RoutedEventArgs)
            MessageBox.Show("Sistema Avanzado BTP Informática" & vbCrLf &
                            "Versión 2.0" & vbCrLf & "© 2026",
                            "Acerca de", MessageBoxButton.OK, MessageBoxImage.Information)
        End Sub

        Private Sub BtnCerrarSesion_Click(sender As Object, e As RoutedEventArgs)
            If MessageBox.Show("¿Deseas cerrar sesión?", "Confirmar",
                               MessageBoxButton.YesNo, MessageBoxImage.Question) = MessageBoxResult.Yes Then
                Logger.Info("Sesión cerrada")
                Application.Current.Properties("UsuarioActual") = Nothing
                Dim welcome As New WelcomeView()
                welcome.Show()
                Me.Close()
            End If
        End Sub

        Private Sub Window_Closed(sender As Object, e As EventArgs) Handles Me.Closed
            _reloj?.Stop()
            _timerNotificacion?.Stop()
            Logger.Info("MainView cerrado")
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            If e.OriginalSource Is Me Then Me.DragMove()
        End Sub

    End Class

End Namespace
