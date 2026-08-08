Imports System.Threading.Tasks
Imports System.Windows
Imports System.Windows.Input
Imports System.Windows.Media
Imports SistemaAvanzadoBTP.Services
Imports SistemaAvanzadoBTP.SistemaAvanzadoBTP.Services

Namespace SistemaAvanzadoBTP.Views
    Partial Public Class ForgotPasswordView
        Inherits Window

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Async Sub BtnEnviarCodigo_Click(sender As Object, e As RoutedEventArgs)
            ' Validar email
            If String.IsNullOrWhiteSpace(TxtEmail.Text) Then
                TxtMensaje.Text = "⚠️ Ingresa tu email"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 255, 152, 0))
                Return
            End If

            ' Validar formato de email
            If Not AuthService.ValidarEmail(TxtEmail.Text) Then
                TxtMensaje.Text = "⚠️ Email inválido"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
                Return
            End If

            ' Generar código
            Dim codigo As String = AuthService.GenerarCodigoRecuperacion(TxtEmail.Text)

            If codigo IsNot Nothing Then
                ' Enviar email
                Dim resultado As Boolean = Await EmailService.EnviarCodigoRecuperacion(TxtEmail.Text, codigo)

                If resultado Then
                    TxtMensaje.Text = "✓ Código enviado a tu email"
                    TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 76, 175, 80))

                    ' Mostrar campos de recuperación
                    PnlCodigo.Visibility = Windows.Visibility.Visible
                    BtnRestablecerContrasena.Visibility = Windows.Visibility.Visible
                    BtnEnviarCodigo.IsEnabled = False
                Else
                    TxtMensaje.Text = "✗ Error al enviar el email"
                    TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
                End If
            Else
                TxtMensaje.Text = "✗ Email no registrado"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
            End If
        End Sub

        Private Sub BtnRestablecerContrasena_Click(sender As Object, e As RoutedEventArgs)
            ' Validar campos
            If String.IsNullOrWhiteSpace(TxtCodigo.Text) OrElse
               String.IsNullOrWhiteSpace(PwdNueva.Password) OrElse
               String.IsNullOrWhiteSpace(PwdConfirmarNueva.Password) Then
                TxtMensaje.Text = "⚠️ Completa todos los campos"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 255, 152, 0))
                Return
            End If

            ' Validar que las contraseñas coincidan
            If PwdNueva.Password <> PwdConfirmarNueva.Password Then
                TxtMensaje.Text = "⚠️ Las contraseñas no coinciden"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
                Return
            End If

            ' Validar longitud
            If PwdNueva.Password.Length < 6 Then
                TxtMensaje.Text = "⚠️ La contraseña debe tener al menos 6 caracteres"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
                Return
            End If

            ' Verificar código
            If Not AuthService.VerificarCodigoRecuperacion(TxtEmail.Text, TxtCodigo.Text) Then
                TxtMensaje.Text = "✗ Código inválido o expirado"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
                Return
            End If

            ' Restablecer contraseña
            If AuthService.RestablecerContrasena(TxtEmail.Text, PwdNueva.Password) Then
                TxtMensaje.Text = "✓ Contraseña restablecida. Redirigiendo..."
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 76, 175, 80))

                ' Esperar y redirigir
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
                TxtMensaje.Text = "✗ Error al restablecer la contraseña"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
            End If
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