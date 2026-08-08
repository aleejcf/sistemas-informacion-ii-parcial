Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Media
Imports System.Windows.Media.Animation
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
            AddHandler Me.Loaded, Sub() ActualizarIconoMute()
            Logger.Info("MainView inicializado")
        End Sub

        Private Sub BtnMuteMusica_Click(sender As Object, e As RoutedEventArgs)
            MusicaService.AlternarMute()
            ActualizarIconoMute()
        End Sub

        ''' <summary>Refleja en el ícono si la música está actualmente silenciada o activa.</summary>
        Private Sub ActualizarIconoMute()
            Dim icono As TextBlock = TryCast(BtnMuteMusica.Template.FindName("IconoMute", BtnMuteMusica), TextBlock)
            If icono Is Nothing Then Return
            icono.Text = If(MusicaService.EstaMuteado, "🔇", "🔊")
            BtnMuteMusica.IsChecked = MusicaService.EstaMuteado
        End Sub

        Private Sub CargarDatos()
            Dim usuario As Usuario = CType(Application.Current.Properties("UsuarioActual"), Usuario)
            If usuario IsNot Nothing Then
                TxtNombreUsuario.Text = usuario.NombreCompleto
                Logger.Info($"Sesión activa: {usuario.NombreUsuario} (Rol: {usuario.Rol})")
                AplicarPermisos(usuario.Rol)
            End If
            _todosProgramas = ProgramLauncher.ObtenerProgramas()
            MostrarProgramas(_todosProgramas)
        End Sub
        Private Sub AplicarPermisos(rol As String)
            BtnClientes.Visibility = If(Permisos.PuedeGestionarClientes(rol), Visibility.Visible, Visibility.Collapsed)
            BtnEmpleados.Visibility = If(Permisos.PuedeGestionarEmpleados(rol), Visibility.Visible, Visibility.Collapsed)
            BtnUsuarios.Visibility = If(Permisos.PuedeGestionarUsuarios(rol), Visibility.Visible, Visibility.Collapsed)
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

            AnimarPresionCard(border)
            SoundPlayer.Click()

            If ProgramLauncher.LanzarPrograma(programa.RutaEjecutable) Then
                MostrarNotificacion($"✓  {programa.NombreLimpio} iniciado", True)
            Else
                MostrarNotificacion($"✗  No se pudo abrir {programa.NombreLimpio}", False)
            End If
        End Sub

        ''' <summary>Pequeña animación de "hundimiento" al hacer clic, simulando presión física.</summary>
        Private Sub AnimarPresionCard(border As Border)
            Dim transform As ScaleTransform = TryCast(border.RenderTransform, ScaleTransform)
            If transform Is Nothing Then Return

            Dim animX As New DoubleAnimation(0.94, TimeSpan.FromMilliseconds(80))
            Dim animY As New DoubleAnimation(0.94, TimeSpan.FromMilliseconds(80))
            transform.BeginAnimation(ScaleTransform.ScaleXProperty, animX)
            transform.BeginAnimation(ScaleTransform.ScaleYProperty, animY)

            Dim t As New DispatcherTimer() With {.Interval = TimeSpan.FromMilliseconds(90)}
            AddHandler t.Tick, Sub()
                                   Dim regresoX As New DoubleAnimation(1.04, TimeSpan.FromMilliseconds(100))
                                   Dim regresoY As New DoubleAnimation(1.04, TimeSpan.FromMilliseconds(100))
                                   transform.BeginAnimation(ScaleTransform.ScaleXProperty, regresoX)
                                   transform.BeginAnimation(ScaleTransform.ScaleYProperty, regresoY)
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

            If esExito Then
                SoundPlayer.Exito()
            Else
                SoundPlayer.Error()
            End If

            If _timerNotificacion IsNot Nothing Then _timerNotificacion.Stop()
            _timerNotificacion = New DispatcherTimer() With {.Interval = TimeSpan.FromSeconds(3)}
            AddHandler _timerNotificacion.Tick, Sub()
                                                    BrdNotificacion.Visibility = Visibility.Collapsed
                                                    _timerNotificacion.Stop()
                                                End Sub
            _timerNotificacion.Start()
        End Sub

        Private Sub BtnInicio_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            TxtTituloPrincipal.Text    = "INICIO"
            TxtSubtituloPrincipal.Text = "Panel de bienvenida"
        End Sub

        Private Sub BtnProgramas_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            TxtTituloPrincipal.Text    = "PROGRAMAS"
            TxtSubtituloPrincipal.Text = "Selecciona un programa para ejecutar"
        End Sub

        Private Sub BtnClientes_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim vista As New ClientesView()
            vista.ShowDialog()
        End Sub

        Private Sub BtnEmpleados_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim vista As New EmpleadosView()
            vista.ShowDialog()
        End Sub

        Private Sub BtnUsuarios_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim vista As New UsuariosView()
            vista.ShowDialog()
        End Sub

        Private Sub BtnConfiguracion_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            TxtTituloPrincipal.Text    = "CONFIGURACIÓN"
            TxtSubtituloPrincipal.Text = "Ajusta los parámetros del sistema"
            DialogoBTP.MostrarInformacion("En desarrollo", "Configuración")
        End Sub

        Private Sub BtnReportes_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            TxtTituloPrincipal.Text    = "REPORTES"
            TxtSubtituloPrincipal.Text = "Visualiza reportes del sistema"
            DialogoBTP.MostrarInformacion("En desarrollo", "Reportes")
        End Sub

        Private Sub BtnAcercaDe_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            DialogoBTP.MostrarInformacion(
                "Sistema Avanzado BTP Informática" & vbCrLf &
                "Versión 2.0" & vbCrLf & "© 2026",
                "Acerca de")
        End Sub

        Private Sub BtnCerrarSesion_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            If DialogoBTP.MostrarPregunta("¿Deseas cerrar sesión?", "Confirmar") Then
                Logger.Info("Sesión cerrada")
                Application.Current.Properties("UsuarioActual") = Nothing
                Dim welcome As New WelcomeView()
                Utilities.TransicionVentana.TransicionarA(Me, welcome)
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
