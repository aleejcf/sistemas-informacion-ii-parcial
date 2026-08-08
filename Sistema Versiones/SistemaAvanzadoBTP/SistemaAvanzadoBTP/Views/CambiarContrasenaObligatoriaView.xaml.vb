Imports System.Windows
Imports System.Windows.Input

Namespace SistemaAvanzadoBTP.Views
    Partial Public Class CambiarContrasenaObligatoriaView
        Inherits Window

        Private _usuario As Usuario

        ''' <summary>Recibe al usuario que acaba de iniciar sesión y debe cambiar su contraseña.</summary>
        Public Sub New(usuario As Usuario)
            InitializeComponent()
            _usuario = usuario
        End Sub

        Private Sub BtnContinuar_Click(sender As Object, e As RoutedEventArgs)
            Dim nueva As String = PwdNueva.Password
            Dim confirmar As String = PwdConfirmar.Password

            If String.IsNullOrWhiteSpace(nueva) OrElse String.IsNullOrWhiteSpace(confirmar) Then
                MostrarError("⚠️ Completa ambos campos")
                Return
            End If

            Dim resultadoValidacion = Validator.ValidarContrasena(nueva)
            If Not resultadoValidacion.EsValida Then
                MostrarError($"⚠️ {resultadoValidacion.Mensaje}")
                Return
            End If

            If nueva <> confirmar Then
                MostrarError("⚠️ Las contraseñas no coinciden")
                Return
            End If

            BtnContinuar.IsEnabled = False

            If AuthService.EstablecerContrasenaInicial(_usuario.UsuarioID, nueva) Then
                SoundPlayer.Exito()
                _usuario.DebeCambiarContrasena = False
                Application.Current.Properties("UsuarioActual") = _usuario

                Dim main As New MainView()
                Utilities.TransicionVentana.TransicionarA(Me, main)
            Else
                SoundPlayer.Error()
                MostrarError("✗ Ocurrió un error al guardar la contraseña. Intenta de nuevo.")
                BtnContinuar.IsEnabled = True
            End If
        End Sub

        Private Sub MostrarError(texto As String)
            TxtMensaje.Text = texto
            SoundPlayer.Error()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub

        Private Sub Window_PreviewKeyDown(sender As Object, e As KeyEventArgs)
            If e.Key = Key.Enter Then
                BtnContinuar_Click(sender, New RoutedEventArgs())
                e.Handled = True
            End If
        End Sub
    End Class
End Namespace
