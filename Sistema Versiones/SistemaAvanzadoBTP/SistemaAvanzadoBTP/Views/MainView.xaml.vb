Imports System.Windows.Threading
Imports SistemaAvanzadoBTP.Models
Imports SistemaAvanzadoBTP.Services
Imports SistemaAvanzadoBTP.SistemaAvanzadoBTP.Models
Imports SistemaAvanzadoBTP.SistemaAvanzadoBTP.Services

Namespace SistemaAvanzadoBTP.Views
    Partial Public Class MainView
        Inherits Window

        Private todosLlosProgramas As List(Of Programa)
        Private timer As DispatcherTimer

        Public Sub New()
            InitializeComponent()
            CargarDatos()
            InicializarReloj()
        End Sub

        Private Sub CargarDatos()
            ' Obtener usuario actual
            Dim usuarioActual As Usuario = CType(Application.Current.Properties("UsuarioActual"), Usuario)
            If usuarioActual IsNot Nothing Then
                TxtNombreUsuario.Text = usuarioActual.NombreCompleto
            End If

            ' Cargar programas
            todosLlosProgramas = ProgramLauncher.ObtenerProgramas()
            MostrarProgramas(todosLlosProgramas)
        End Sub

        Private Sub InicializarReloj()
            timer = New DispatcherTimer()
            AddHandler timer.Tick, AddressOf Timer_Tick
            timer.Interval = New TimeSpan(0, 0, 1)
            timer.Start()
            ActualizarReloj()
        End Sub

        Private Sub Timer_Tick(sender As Object, e As EventArgs)
            ActualizarReloj()
        End Sub

        Private Sub ActualizarReloj()
            TxtHora.Text = DateTime.Now.ToString("HH:mm:ss")
            TxtFecha.Text = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy")
        End Sub

        Private Sub MostrarProgramas(programas As List(Of Programa))
            ItemsProgramas.ItemsSource = programas
        End Sub

        Private Sub TxtBuscador_TextChanged(sender As Object, e As TextChangedEventArgs)
            ' Mostrar/ocultar placeholder
            If String.IsNullOrWhiteSpace(TxtBuscador.Text) Then
                PlaceholderBuscador.Visibility = Windows.Visibility.Visible
            Else
                PlaceholderBuscador.Visibility = Windows.Visibility.Collapsed
            End If

            ' Filtrar programas
            Dim textoBusqueda As String = TxtBuscador.Text.ToLower()

            If String.IsNullOrWhiteSpace(textoBusqueda) Then
                MostrarProgramas(todosLlosProgramas)
            Else
                Dim resultados = todosLlosProgramas.Where(Function(p) p.Nombre.ToLower().Contains(textoBusqueda)).ToList()
                MostrarProgramas(resultados)
            End If
        End Sub

        Private Sub Border_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Dim border As Border = CType(sender, Border)
            Dim programa As Programa = CType(border.DataContext, Programa)

            If programa IsNot Nothing Then
                ' Cambiar color a presionado
                border.Background = New SolidColorBrush(Color.FromArgb(255, 0, 188, 212))

                ' Reproducir sonido de click (opcional)
                ReproducirSonido()

                ' Lanzar programa
                Dim exito As Boolean = ProgramLauncher.LanzarPrograma(programa.RutaEjecutable)

                If exito Then
                    ' Mostrar notificación
                    MostrarNotificacion("✓ " & programa.Nombre & " iniciado", True)
                Else
                    MostrarNotificacion("✗ Error al iniciar " & programa.Nombre, False)
                End If

                ' Restaurar color después de 200ms
                Dim dispatcherTimer As New DispatcherTimer()
                AddHandler dispatcherTimer.Tick, Sub()
                                                     border.Background = New SolidColorBrush(Colors.White)
                                                     dispatcherTimer.Stop()
                                                 End Sub
                dispatcherTimer.Interval = New TimeSpan(0, 0, 0, 0, 200)
                dispatcherTimer.Start()
            End If
        End Sub

        Private Sub ReproducirSonido()
            Try
                Dim rutaSonido As String = "C:\Users\Alejandro Calderon\Downloads\Compressed\Programas Alejandro Calderon\musica\click.wav"
                If System.IO.File.Exists(rutaSonido) Then
                    Dim player As New Media.SoundPlayer(rutaSonido)
                    player.Play()
                End If
            Catch ex As Exception
                ' Ignorar errores de sonido
            End Try
        End Sub

        Private Sub MostrarNotificacion(mensaje As String, esExito As Boolean)
            ' Aquí puedes agregar una notificación visual
            ' Por ahora solo lo mostramos en la consola
            System.Diagnostics.Debug.WriteLine(mensaje)
        End Sub

        Private Sub BtnInicio_Click(sender As Object, e As RoutedEventArgs)
            TxtTituloPrincipal.Text = "INICIO"
            TxtSubtituloPrincipal.Text = "Panel de bienvenida"
            ' Aquí puedes agregar contenido del inicio
        End Sub

        Private Sub BtnProgramas_Click(sender As Object, e As RoutedEventArgs)
            TxtTituloPrincipal.Text = "PROGRAMAS"
            TxtSubtituloPrincipal.Text = "Selecciona un programa para ejecutar"
        End Sub

        Private Sub BtnConfiguracion_Click(sender As Object, e As RoutedEventArgs)
            TxtTituloPrincipal.Text = "CONFIGURACIÓN"
            TxtSubtituloPrincipal.Text = "Ajusta los parámetros del sistema"
            MessageBox.Show("Sección de configuración - En desarrollo", "Configuración", MessageBoxButton.OK, MessageBoxImage.Information)
        End Sub

        Private Sub BtnReportes_Click(sender As Object, e As RoutedEventArgs)
            TxtTituloPrincipal.Text = "REPORTES"
            TxtSubtituloPrincipal.Text = "Visualiza reportes del sistema"
            MessageBox.Show("Sección de reportes - En desarrollo", "Reportes", MessageBoxButton.OK, MessageBoxImage.Information)
        End Sub

        Private Sub BtnAcercaDe_Click(sender As Object, e As RoutedEventArgs)
            MessageBox.Show("Sistema Avanzado BTP Informática" & vbCrLf &
                          "Versión 1.0" & vbCrLf &
                          "© 2026 - Todos los derechos reservados",
                          "Acerca de", MessageBoxButton.OK, MessageBoxImage.Information)
        End Sub

        Private Sub BtnCerrarSesion_Click(sender As Object, e As RoutedEventArgs)
            Dim resultado = MessageBox.Show("¿Deseas cerrar sesión?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question)

            If resultado = MessageBoxResult.Yes Then
                Application.Current.Properties("UsuarioActual") = Nothing
                Dim welcome As New WelcomeView()
                welcome.Show()
                Me.Close()
            End If
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            If e.OriginalSource Is Me Then
                Me.DragMove()
            End If
        End Sub

        Private Sub Window_Closed(sender As Object, e As EventArgs) Handles Me.Closed
            If timer IsNot Nothing Then
                timer.Stop()
            End If
        End Sub
    End Class
End Namespace
