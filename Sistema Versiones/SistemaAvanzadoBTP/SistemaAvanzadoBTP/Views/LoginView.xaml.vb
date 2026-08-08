Imports System.Windows
Imports System.Windows.Input
Imports System.Windows.Media

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class LoginView
        Inherits Window

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub BtnIngresar_Click(sender As Object, e As RoutedEventArgs)
            If String.IsNullOrWhiteSpace(TxtUsuario.Text) OrElse
               String.IsNullOrWhiteSpace(PwdContrasena.Password) Then
                TxtMensaje.Text = "⚠️ Completa usuario y contraseña"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 255, 152, 0))
                Return
            End If

            Dim usuario As Usuario = AuthService.AutenticarUsuario(TxtUsuario.Text, PwdContrasena.Password)

            If usuario IsNot Nothing Then
                TxtMensaje.Text = "✓ ¡Bienvenido!"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 76, 175, 80))
                Application.Current.Properties("UsuarioActual") = usuario
                Dim timer As New Threading.DispatcherTimer()
                AddHandler timer.Tick, Sub()
                                           Dim main As New MainView()
                                           main.Show()
                                           Me.Close()
                                           timer.Stop()
                                       End Sub
                timer.Interval = New TimeSpan(0, 0, 0, 0, 1500)
                timer.Start()
            Else
                TxtMensaje.Text = "✗ Usuario o contraseña incorrectos"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
            End If
        End Sub

        Private Sub BtnOlvideContrasena_Click(sender As Object, e As RoutedEventArgs)
            Dim forgot As New ForgotPasswordView()
            forgot.Show()
            Me.Close()
        End Sub

        Private Sub BtnVolver_Click(sender As Object, e As RoutedEventArgs)
            Dim welcome As New WelcomeView()
            welcome.Show()
            Me.Close()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub

    End Class

End Namespace
