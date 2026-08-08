Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Media
Imports SistemaAvanzadoBTP.Services
Imports SistemaAvanzadoBTP.SistemaAvanzadoBTP.Services

Namespace SistemaAvanzadoBTP.Views
    Partial Public Class RegisterView
        Inherits Window

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub BtnRegistrar_Click(sender As Object, e As RoutedEventArgs)
            ' Validar campos vacíos
            If String.IsNullOrWhiteSpace(TxtNombreCompleto.Text) OrElse
               String.IsNullOrWhiteSpace(TxtEmail.Text) OrElse
               String.IsNullOrWhiteSpace(TxtUsuario.Text) OrElse
               String.IsNullOrWhiteSpace(PwdContrasena.Password) OrElse
               String.IsNullOrWhiteSpace(PwdConfirmar.Password) OrElse
               String.IsNullOrWhiteSpace(TxtRespuesta.Text) Then
                TxtMensaje.Text = "⚠️ Por favor completa todos los campos"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 255, 152, 0))
                Return
            End If

            ' Validar que las contraseñas coincidan
            If PwdContrasena.Password <> PwdConfirmar.Password Then
                TxtMensaje.Text = "⚠️ Las contraseñas no coinciden"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
                Return
            End If

            ' Validar longitud de contraseña
            If PwdContrasena.Password.Length < 6 Then
                TxtMensaje.Text = "⚠️ La contraseña debe tener al menos 6 caracteres"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
                Return
            End If

            ' Validar si el usuario o email ya existen
            If AuthService.UsuarioExiste(TxtUsuario.Text, TxtEmail.Text) Then
                TxtMensaje.Text = "⚠️ El usuario o email ya están registrados"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
                Return
            End If

            ' Registrar usuario
            Dim pregunta As String = CType(CmbPregunta.SelectedItem, ComboBoxItem).Content.ToString()
            Dim resultado As Boolean = AuthService.RegistrarUsuario(
                TxtNombreCompleto.Text,
                TxtEmail.Text,
                TxtUsuario.Text,
                PwdContrasena.Password,
                pregunta,
                TxtRespuesta.Text)

            If resultado Then
                TxtMensaje.Text = "✓ ¡Registro exitoso! Redirigiendo al login..."
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 76, 175, 80))

                ' Esperar 2 segundos y redirigir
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
                TxtMensaje.Text = "✗ Error en el registro. Intenta de nuevo"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
            End If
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
