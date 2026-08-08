Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Media

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class RegisterView
        Inherits Window

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub PwdContrasena_PasswordChanged(sender As Object, e As RoutedEventArgs)
            MostrarFortaleza(Validator.ValidarContrasena(PwdContrasena.Password))
        End Sub

        Private Sub MostrarFortaleza(resultado As Validator.ResultadoContrasena)
            If TxtFortaleza Is Nothing Then Return
            TxtFortaleza.Text = resultado.Mensaje
            TxtFortaleza.Foreground = New SolidColorBrush(
                If(resultado.Fortaleza = Validator.FortalezaContrasena.Fuerte,
                   Color.FromRgb(76, 175, 80),
                   If(resultado.Fortaleza = Validator.FortalezaContrasena.Media,
                      Color.FromRgb(255, 152, 0),
                      Color.FromRgb(230, 57, 70))))
        End Sub

        Private Sub BtnRegistrar_Click(sender As Object, e As RoutedEventArgs)
            If Not Validator.EsRequerido(TxtNombreCompleto.Text) OrElse
               Not Validator.EsRequerido(TxtEmail.Text) OrElse
               Not Validator.EsRequerido(TxtUsuario.Text) OrElse
               Not Validator.EsRequerido(PwdContrasena.Password) OrElse
               Not Validator.EsRequerido(PwdConfirmar.Password) OrElse
               Not Validator.EsRequerido(TxtRespuesta.Text) Then
                MostrarMensaje("⚠️ Por favor completa todos los campos", False) : Return
            End If
            If Not Validator.EsEmailValido(TxtEmail.Text) Then
                MostrarMensaje("⚠️ El formato del email no es válido", False) : Return
            End If
            If Not Validator.EsNombreUsuarioValido(TxtUsuario.Text) Then
                MostrarMensaje("⚠️ Usuario: mínimo 3 caracteres, solo letras, números, _ y .", False) : Return
            End If
            Dim resClave = Validator.ValidarContrasena(PwdContrasena.Password)
            If Not resClave.EsValida Then
                MostrarMensaje($"⚠️ {resClave.Mensaje}", False) : Return
            End If
            If Not Validator.ContrasenasCoinciden(PwdContrasena.Password, PwdConfirmar.Password) Then
                MostrarMensaje("⚠️ Las contraseñas no coinciden", False) : Return
            End If
            If AuthService.UsuarioExiste(TxtUsuario.Text, TxtEmail.Text) Then
                MostrarMensaje("⚠️ El usuario o email ya están registrados", False) : Return
            End If
            Dim pregunta As String = CType(CmbPregunta.SelectedItem, ComboBoxItem).Content.ToString()
            Dim ok As Boolean = AuthService.RegistrarUsuario(
                TxtNombreCompleto.Text, TxtEmail.Text, TxtUsuario.Text,
                PwdContrasena.Password, pregunta, TxtRespuesta.Text)
            If ok Then
                MostrarMensaje("✓ ¡Registro exitoso! Redirigiendo...", True)
                Dim t As New Threading.DispatcherTimer() With {.Interval = TimeSpan.FromSeconds(2)}
                AddHandler t.Tick, Sub()
                                       t.Stop()
                                       Dim login As New LoginView()
                                       login.Show()
                                       Me.Close()
                                   End Sub
                t.Start()
            Else
                MostrarMensaje("✗ Error en el registro. Intenta de nuevo", False)
            End If
        End Sub

        Private Sub MostrarMensaje(texto As String, esExito As Boolean)
            TxtMensaje.Text = texto
            TxtMensaje.Foreground = New SolidColorBrush(
                If(esExito, Color.FromRgb(76, 175, 80), Color.FromRgb(230, 57, 70)))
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
