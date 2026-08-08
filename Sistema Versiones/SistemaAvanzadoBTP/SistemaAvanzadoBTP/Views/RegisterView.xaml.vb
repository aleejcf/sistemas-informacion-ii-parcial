Imports System.Reflection
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Controls.Primitives
Imports System.Windows.Input
Imports System.Windows.Media

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class RegisterView
        Inherits Window

        Private _posicionCursorContrasena As Integer = -1
        Private _posicionCursorConfirmar As Integer = -1
        Private _asignandoContrasena As Boolean = False
        Private _asignandoConfirmar As Boolean = False

        Public Sub New()
            InitializeComponent()
            AddHandler PwdContrasena.PreviewKeyDown, AddressOf PwdContrasena_PreviewKeyDown
            AddHandler PwdContrasena.PreviewMouseUp, AddressOf PwdContrasena_PreviewMouseUp
            AddHandler PwdConfirmar.PreviewKeyDown, AddressOf PwdConfirmar_PreviewKeyDown
            AddHandler PwdConfirmar.PreviewMouseUp, AddressOf PwdConfirmar_PreviewMouseUp
        End Sub

        ' ── Rastreo de posición en PasswordBox ──────────────────────────────

        Private Sub PwdContrasena_PreviewKeyDown(sender As Object, e As KeyEventArgs)
            _posicionCursorContrasena = CalcularNuevaPosicion(_posicionCursorContrasena, PwdContrasena.Password.Length, e)
        End Sub

        Private Sub PwdContrasena_PreviewMouseUp(sender As Object, e As MouseButtonEventArgs)
            _posicionCursorContrasena = PwdContrasena.Password.Length
        End Sub

        Private Sub PwdConfirmar_PreviewKeyDown(sender As Object, e As KeyEventArgs)
            _posicionCursorConfirmar = CalcularNuevaPosicion(_posicionCursorConfirmar, PwdConfirmar.Password.Length, e)
        End Sub

        Private Sub PwdConfirmar_PreviewMouseUp(sender As Object, e As MouseButtonEventArgs)
            _posicionCursorConfirmar = PwdConfirmar.Password.Length
        End Sub

        ''' <summary>Calcula la nueva posición del cursor según la tecla presionada.</summary>
        Private Shared Function CalcularNuevaPosicion(posActual As Integer, largo As Integer, e As KeyEventArgs) As Integer
            Dim pos As Integer = If(posActual = -1, largo, posActual)
            Select Case e.Key
                Case Key.End   : Return largo
                Case Key.Home  : Return 0
                Case Key.Right : Return Math.Min(pos + 1, largo)
                Case Key.Left  : Return Math.Max(pos - 1, 0)
                Case Key.Back
                    Return If(pos > 0, pos - 1, 0)
                Case Key.Delete
                    Return pos ' el cursor no se mueve con Delete
                Case Else
                    If Not e.Key = Key.Tab AndAlso Not e.Key = Key.Enter AndAlso
                       Not e.Key = Key.Escape AndAlso Not (e.KeyboardDevice.Modifiers And ModifierKeys.Control) <> 0 Then
                        Return Math.Min(pos + 1, largo + 1)
                    End If
                    Return pos
            End Select
        End Function

        ' ── Fortaleza de contraseña ──────────────────────────────────────────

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

        ' ── Mostrar/ocultar contraseña ───────────────────────────────────────

        Private Sub OjoPassword_Click(sender As Object, e As RoutedEventArgs)
            Dim boton As ToggleButton = CType(sender, ToggleButton)
            Dim mostrar As Boolean = boton.IsChecked.GetValueOrDefault()
            If mostrar Then
                Dim posicion As Integer = If(_posicionCursorContrasena = -1,
                                             PwdContrasena.Password.Length,
                                             _posicionCursorContrasena)
                _asignandoContrasena = True
                TxtContrasenaVisible.Text = PwdContrasena.Password
                _asignandoContrasena = False
                TxtContrasenaVisible.Visibility = Visibility.Visible
                PwdContrasena.Visibility = Visibility.Collapsed
                Dim posSegura As Integer = Math.Min(posicion, TxtContrasenaVisible.Text.Length)
                TxtContrasenaVisible.Dispatcher.BeginInvoke(
                    Sub()
                        TxtContrasenaVisible.Focus()
                        TxtContrasenaVisible.CaretIndex = posSegura
                    End Sub,
                    Windows.Threading.DispatcherPriority.Input)
            Else
                _posicionCursorContrasena = TxtContrasenaVisible.CaretIndex
                _asignandoContrasena = True
                PwdContrasena.Password = TxtContrasenaVisible.Text
                _asignandoContrasena = False
                PwdContrasena.Visibility = Visibility.Visible
                TxtContrasenaVisible.Visibility = Visibility.Collapsed
                CursorEnPosicion(PwdContrasena, _posicionCursorContrasena)
            End If
        End Sub

        Private Sub OjoConfirmar_Click(sender As Object, e As RoutedEventArgs)
            Dim boton As ToggleButton = CType(sender, ToggleButton)
            Dim mostrar As Boolean = boton.IsChecked.GetValueOrDefault()
            If mostrar Then
                Dim posicion As Integer = If(_posicionCursorConfirmar = -1,
                                             PwdConfirmar.Password.Length,
                                             _posicionCursorConfirmar)
                _asignandoConfirmar = True
                TxtConfirmarVisible.Text = PwdConfirmar.Password
                _asignandoConfirmar = False
                TxtConfirmarVisible.Visibility = Visibility.Visible
                PwdConfirmar.Visibility = Visibility.Collapsed
                Dim posSegura As Integer = Math.Min(posicion, TxtConfirmarVisible.Text.Length)
                TxtConfirmarVisible.Dispatcher.BeginInvoke(
                    Sub()
                        TxtConfirmarVisible.Focus()
                        TxtConfirmarVisible.CaretIndex = posSegura
                    End Sub,
                    Windows.Threading.DispatcherPriority.Input)
            Else
                _posicionCursorConfirmar = TxtConfirmarVisible.CaretIndex
                _asignandoConfirmar = True
                PwdConfirmar.Password = TxtConfirmarVisible.Text
                _asignandoConfirmar = False
                PwdConfirmar.Visibility = Visibility.Visible
                TxtConfirmarVisible.Visibility = Visibility.Collapsed
                CursorEnPosicion(PwdConfirmar, _posicionCursorConfirmar)
            End If
        End Sub

        Private Sub TxtContrasenaVisible_TextChanged(sender As Object, e As TextChangedEventArgs)
            If _asignandoContrasena Then Return
            PwdContrasena.Password = TxtContrasenaVisible.Text
            _posicionCursorContrasena = TxtContrasenaVisible.CaretIndex
            MostrarFortaleza(Validator.ValidarContrasena(PwdContrasena.Password))
        End Sub

        Private Sub TxtContrasenaVisible_SelectionChanged(sender As Object, e As RoutedEventArgs)
            If _asignandoContrasena Then Return
            _posicionCursorContrasena = TxtContrasenaVisible.CaretIndex
        End Sub

        Private Sub TxtConfirmarVisible_TextChanged(sender As Object, e As TextChangedEventArgs)
            If _asignandoConfirmar Then Return
            PwdConfirmar.Password = TxtConfirmarVisible.Text
            _posicionCursorConfirmar = TxtConfirmarVisible.CaretIndex
        End Sub

        Private Sub TxtConfirmarVisible_SelectionChanged(sender As Object, e As RoutedEventArgs)
            If _asignandoConfirmar Then Return
            _posicionCursorConfirmar = TxtConfirmarVisible.CaretIndex
        End Sub

        Private Sub CursorEnPosicion(pwd As PasswordBox, posicion As Integer)
            pwd.Focus()
            Dim posicionSegura As Integer = Math.Min(posicion, pwd.Password.Length)
            Dim accion As Action = Sub()
                                        Dim tipos As Type() = {GetType(Integer), GetType(Integer)}
                                        Dim metodo As MethodInfo = GetType(PasswordBox).GetMethod(
                                            "Select", BindingFlags.NonPublic Or BindingFlags.Instance,
                                            Nothing, tipos, Nothing)
                                        If metodo IsNot Nothing Then
                                            metodo.Invoke(pwd, New Object() {posicionSegura, 0})
                                        End If
                                    End Sub
            pwd.Dispatcher.BeginInvoke(accion, Windows.Threading.DispatcherPriority.Input)
        End Sub

        ' ── Registro ─────────────────────────────────────────────────────────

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
                                       Utilities.TransicionVentana.TransicionarA(Me, login)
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

            If esExito Then
                SoundPlayer.Exito()
            Else
                SoundPlayer.Error()
            End If
        End Sub

        Private Sub BtnVolver_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim welcome As New WelcomeView()
            Utilities.TransicionVentana.TransicionarA(Me, welcome)
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub

        Private Sub Window_PreviewKeyDown(sender As Object, e As KeyEventArgs)
            If e.Key = Key.Enter Then
                BtnRegistrar_Click(sender, New RoutedEventArgs())
                e.Handled = True
            End If
        End Sub

    End Class

End Namespace
