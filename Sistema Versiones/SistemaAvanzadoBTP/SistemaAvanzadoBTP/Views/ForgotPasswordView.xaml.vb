Imports System.Threading.Tasks
Imports System.Windows
Imports System.Windows.Input
Imports System.Windows.Media

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class ForgotPasswordView
        Inherits Window

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Async Sub BtnEnviarCodigo_Click(sender As Object, e As RoutedEventArgs)
            If String.IsNullOrWhiteSpace(TxtEmail.Text) Then
                MostrarMensaje("⚠️ Ingresa tu email", False) : Return
            End If
            If Not Validator.EsEmailValido(TxtEmail.Text) Then
                MostrarMensaje("⚠️ Email inválido", False) : Return
            End If
            Dim codigo As String = AuthService.GenerarCodigoRecuperacion(TxtEmail.Text)
            If codigo IsNot Nothing Then
                Dim resultado As Boolean = Await EmailService.EnviarCodigoRecuperacion(TxtEmail.Text, codigo)
                If resultado Then
                    MostrarMensaje("✓ Código enviado a tu email", True)
                    PnlCodigo.Visibility = Windows.Visibility.Visible
                    BtnRestablecerContrasena.Visibility = Windows.Visibility.Visible
                    BtnEnviarCodigo.IsEnabled = False
                Else
                    MostrarMensaje("✗ Error al enviar el email", False)
                End If
            Else
                MostrarMensaje("✗ Email no registrado", False)
            End If
        End Sub

        Private Sub BtnRestablecerContrasena_Click(sender As Object, e As RoutedEventArgs)
            If String.IsNullOrWhiteSpace(TxtCodigo.Text) OrElse
               String.IsNullOrWhiteSpace(PwdNueva.Password) OrElse
               String.IsNullOrWhiteSpace(PwdConfirmarNueva.Password) Then
                MostrarMensaje("⚠️ Completa todos los campos", False) : Return
            End If
            If PwdNueva.Password <> PwdConfirmarNueva.Password Then
                MostrarMensaje("⚠️ Las contraseñas no coinciden", False) : Return
            End If
            Dim resClave = Validator.ValidarContrasena(PwdNueva.Password)
            If Not resClave.EsValida Then
                MostrarMensaje($"⚠️ {resClave.Mensaje}", False) : Return
            End If
            If Not AuthService.VerificarCodigoRecuperacion(TxtEmail.Text, TxtCodigo.Text) Then
                MostrarMensaje("✗ Código inválido o expirado", False) : Return
            End If
            If AuthService.RestablecerContrasena(TxtEmail.Text, PwdNueva.Password) Then
                MostrarMensaje("✓ Contraseña restablecida. Redirigiendo...", True)
                Dim timer As New Threading.DispatcherTimer()
                AddHandler timer.Tick, Sub()
                                           Dim login As New LoginView()
                                           login.Show()
                                           Me.Close()
                                           timer.Stop()
                                       End Sub
                timer.Interval = New TimeSpan(0, 0, 2)
                timer.Start()
            Else
                MostrarMensaje("✗ Error al restablecer la contraseña", False)
            End If
        End Sub

        Private Sub MostrarMensaje(texto As String, esExito As Boolean)
            TxtMensaje.Text = texto
            TxtMensaje.Foreground = New SolidColorBrush(
                If(esExito, Color.FromArgb(255, 76, 175, 80), Color.FromArgb(255, 230, 57, 70)))
        End Sub

        Private Sub BtnVolver_Click(sender As Object, e As RoutedEventArgs)
            Dim login As New LoginView()
            login.Show()
            Me.Close()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub

    End Class

End Namespace
