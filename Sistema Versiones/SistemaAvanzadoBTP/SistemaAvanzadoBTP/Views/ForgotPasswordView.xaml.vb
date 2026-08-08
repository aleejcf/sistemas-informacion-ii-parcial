Imports System.Windows
Imports System.Windows.Controls.Primitives
Imports System.Windows.Input
Imports System.Windows.Media

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class ForgotPasswordView
        Inherits Window

        Private _asignandoNueva      As Boolean = False
        Private _asignandoConfirmar  As Boolean = False

        Public Sub New()
            InitializeComponent()
        End Sub

        ' ── Ojos ─────────────────────────────────────────────────────────────

        Private Sub OjoNueva_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim mostrar As Boolean = OjoNueva.IsChecked.GetValueOrDefault()
            If mostrar Then
                _asignandoNueva = True
                TxtNuevaVisible.Text = PwdNueva.Password
                _asignandoNueva = False
                TxtNuevaVisible.Visibility = Visibility.Visible
                PwdNueva.Visibility        = Visibility.Collapsed
                TxtNuevaVisible.Dispatcher.BeginInvoke(
                    Sub()
                        TxtNuevaVisible.Focus()
                        TxtNuevaVisible.CaretIndex = TxtNuevaVisible.Text.Length
                    End Sub,
                    Windows.Threading.DispatcherPriority.Input)
            Else
                _asignandoNueva = True
                PwdNueva.Password          = TxtNuevaVisible.Text
                _asignandoNueva = False
                PwdNueva.Visibility        = Visibility.Visible
                TxtNuevaVisible.Visibility = Visibility.Collapsed
                PwdNueva.Focus()
            End If
        End Sub

        Private Sub OjoConfirmar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim mostrar As Boolean = OjoConfirmar.IsChecked.GetValueOrDefault()
            If mostrar Then
                _asignandoConfirmar = True
                TxtConfirmarVisible.Text = PwdConfirmarNueva.Password
                _asignandoConfirmar = False
                TxtConfirmarVisible.Visibility = Visibility.Visible
                PwdConfirmarNueva.Visibility   = Visibility.Collapsed
                TxtConfirmarVisible.Dispatcher.BeginInvoke(
                    Sub()
                        TxtConfirmarVisible.Focus()
                        TxtConfirmarVisible.CaretIndex = TxtConfirmarVisible.Text.Length
                    End Sub,
                    Windows.Threading.DispatcherPriority.Input)
            Else
                _asignandoConfirmar = True
                PwdConfirmarNueva.Password     = TxtConfirmarVisible.Text
                _asignandoConfirmar = False
                PwdConfirmarNueva.Visibility   = Visibility.Visible
                TxtConfirmarVisible.Visibility = Visibility.Collapsed
                PwdConfirmarNueva.Focus()
            End If
        End Sub

        Private Sub TxtNuevaVisible_TextChanged(sender As Object, e As Windows.Controls.TextChangedEventArgs)
            If _asignandoNueva Then Return
            PwdNueva.Password = TxtNuevaVisible.Text
        End Sub

        Private Sub TxtConfirmarVisible_TextChanged(sender As Object, e As Windows.Controls.TextChangedEventArgs)
            If _asignandoConfirmar Then Return
            PwdConfirmarNueva.Password = TxtConfirmarVisible.Text
        End Sub

        ' ── Enviar código ─────────────────────────────────────────────────────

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
                    PnlCodigo.Visibility               = Visibility.Visible
                    BtnRestablecerContrasena.Visibility = Visibility.Visible
                    BtnEnviarCodigo.IsEnabled           = False
                Else
                    MostrarMensaje("✗ Error al enviar el email", False)
                End If
            Else
                MostrarMensaje("✗ Email no registrado", False)
            End If
        End Sub

        ' ── Restablecer contraseña ────────────────────────────────────────────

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
                                           timer.Stop()
                                           Dim login As New LoginView()
                                           Utilities.TransicionVentana.TransicionarA(Me, login)
                                       End Sub
                timer.Interval = New TimeSpan(0, 0, 2)
                timer.Start()
            Else
                MostrarMensaje("✗ Error al restablecer la contraseña", False)
            End If
        End Sub

        ' ── Helpers ───────────────────────────────────────────────────────────

        Private Sub MostrarMensaje(texto As String, esExito As Boolean)
            TxtMensaje.Text = texto
            TxtMensaje.Foreground = New SolidColorBrush(
                If(esExito, Color.FromArgb(255, 76, 175, 80), Color.FromArgb(255, 230, 57, 70)))
            If esExito Then SoundPlayer.Exito() Else SoundPlayer.Error()
        End Sub

        Private Sub BtnVolver_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim login As New LoginView()
            Utilities.TransicionVentana.TransicionarA(Me, login)
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub

        Private Sub Window_PreviewKeyDown(sender As Object, e As KeyEventArgs)
            If e.Key = Key.Enter Then
                If PnlCodigo.Visibility = Visibility.Visible Then
                    BtnRestablecerContrasena_Click(sender, New RoutedEventArgs())
                Else
                    BtnEnviarCodigo_Click(sender, New RoutedEventArgs())
                End If
                e.Handled = True
            End If
        End Sub

    End Class

End Namespace
