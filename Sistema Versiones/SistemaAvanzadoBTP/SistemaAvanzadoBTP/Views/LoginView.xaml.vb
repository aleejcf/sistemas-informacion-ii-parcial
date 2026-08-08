Imports System.Reflection
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Controls.Primitives
Imports System.Windows.Input
Imports System.Windows.Media

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class LoginView
        Inherits Window

        Private _posicionCursorContrasena As Integer = -1
        Private _asignandoProgramaticamente As Boolean = False

        Public Sub New()
            InitializeComponent()
            ' Rastreamos teclas de movimiento en el PasswordBox para mantener la posición del cursor
            AddHandler PwdContrasena.PreviewKeyDown, AddressOf PwdContrasena_PreviewKeyDown
            AddHandler PwdContrasena.PreviewMouseUp, AddressOf PwdContrasena_PreviewMouseUp
        End Sub

        ' ── Rastreo de posición en PasswordBox ──────────────────────────────

        ''' <summary>
        ''' Intercepta teclas en el PasswordBox para estimar la posición del cursor.
        ''' PasswordBox no expone CaretIndex, así que lo calculamos manualmente.
        ''' </summary>
        Private Sub PwdContrasena_PreviewKeyDown(sender As Object, e As KeyEventArgs)
            Dim largo As Integer = PwdContrasena.Password.Length
            Dim pos As Integer = If(_posicionCursorContrasena = -1, largo, _posicionCursorContrasena)

            Select Case e.Key
                Case Key.End
                    _posicionCursorContrasena = largo
                Case Key.Home
                    _posicionCursorContrasena = 0
                Case Key.Right
                    _posicionCursorContrasena = Math.Min(pos + 1, largo)
                Case Key.Left
                    _posicionCursorContrasena = Math.Max(pos - 1, 0)
                Case Key.Back
                    ' Backspace borra el carácter antes del cursor → el cursor retrocede uno
                    If pos > 0 Then _posicionCursorContrasena = pos - 1
                Case Key.Delete
                    ' Delete borra el carácter después → el cursor no se mueve
                    ' (no cambiamos _posicionCursorContrasena)
                Case Else
                    ' Cualquier tecla imprimible escribe en la posición actual y avanza uno
                    If Not e.Key = Key.Tab AndAlso Not e.Key = Key.Enter AndAlso
                       Not e.Key = Key.Escape AndAlso Not (e.KeyboardDevice.Modifiers And ModifierKeys.Control) <> 0 Then
                        _posicionCursorContrasena = Math.Min(pos + 1, largo + 1)
                    End If
            End Select
        End Sub

        ''' <summary>
        ''' Al soltar el botón del mouse en el PasswordBox no podemos saber dónde quedó
        ''' el cursor (WPF no lo expone), así que asumimos el final — es el caso más común
        ''' cuando el usuario hace clic para enfocar el campo.
        ''' </summary>
        Private Sub PwdContrasena_PreviewMouseUp(sender As Object, e As MouseButtonEventArgs)
            _posicionCursorContrasena = PwdContrasena.Password.Length
        End Sub

        ' ── Mostrar/ocultar contraseña ───────────────────────────────────────

        Private Sub OjoPassword_Click(sender As Object, e As RoutedEventArgs)
            Dim boton As ToggleButton = CType(sender, ToggleButton)
            Dim mostrar As Boolean = boton.IsChecked.GetValueOrDefault()

            If mostrar Then
                Dim posicion As Integer = If(_posicionCursorContrasena = -1,
                                             PwdContrasena.Password.Length,
                                             _posicionCursorContrasena)
                _asignandoProgramaticamente = True
                TxtContrasenaVisible.Text = PwdContrasena.Password
                _asignandoProgramaticamente = False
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
                _asignandoProgramaticamente = True
                PwdContrasena.Password = TxtContrasenaVisible.Text
                _asignandoProgramaticamente = False
                PwdContrasena.Visibility = Visibility.Visible
                TxtContrasenaVisible.Visibility = Visibility.Collapsed
                CursorEnPosicion(PwdContrasena, _posicionCursorContrasena)
            End If
        End Sub

        Private Sub TxtContrasenaVisible_TextChanged(sender As Object, e As TextChangedEventArgs)
            If _asignandoProgramaticamente Then Return
            PwdContrasena.Password = TxtContrasenaVisible.Text
            _posicionCursorContrasena = TxtContrasenaVisible.CaretIndex
        End Sub

        Private Sub TxtContrasenaVisible_SelectionChanged(sender As Object, e As RoutedEventArgs)
            If _asignandoProgramaticamente Then Return
            _posicionCursorContrasena = TxtContrasenaVisible.CaretIndex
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

        ' ── Resto de la pantalla ─────────────────────────────────────────────

        Private Sub BtnIngresar_Click(sender As Object, e As RoutedEventArgs)
            If String.IsNullOrWhiteSpace(TxtUsuario.Text) OrElse
               String.IsNullOrWhiteSpace(PwdContrasena.Password) Then
                TxtMensaje.Text = "⚠️ Completa usuario y contraseña"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 255, 152, 0))
                SoundPlayer.Error()
                Return
            End If
            Dim usuario As Usuario = AuthService.AutenticarUsuario(TxtUsuario.Text, PwdContrasena.Password)
            If usuario IsNot Nothing Then
                TxtMensaje.Text = "✓ ¡Bienvenido!"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 76, 175, 80))
                SoundPlayer.Exito()
                Application.Current.Properties("UsuarioActual") = usuario
                Dim timer As New Threading.DispatcherTimer()
                AddHandler timer.Tick, Sub()
                                           timer.Stop()
                                           ' Si es su primer ingreso (contraseña temporal generada por el Gerente),
                                           ' lo obligamos a establecer una nueva antes de entrar al sistema.
                                           If usuario.DebeCambiarContrasena Then
                                               Dim cambiarContrasena As New CambiarContrasenaObligatoriaView(usuario)
                                               Utilities.TransicionVentana.TransicionarA(Me, cambiarContrasena)
                                           Else
                                               Dim main As New MainView()
                                               Utilities.TransicionVentana.TransicionarA(Me, main)
                                           End If
                                       End Sub
                timer.Interval = New TimeSpan(0, 0, 0, 0, 1500)
                timer.Start()
            Else
                TxtMensaje.Text = "✗ Usuario o contraseña incorrectos"
                TxtMensaje.Foreground = New SolidColorBrush(Color.FromArgb(255, 230, 57, 70))
                SoundPlayer.Error()
            End If
        End Sub

        Private Sub BtnOlvideContrasena_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim forgot As New ForgotPasswordView()
            Utilities.TransicionVentana.TransicionarA(Me, forgot)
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
                BtnIngresar_Click(sender, New RoutedEventArgs())
                e.Handled = True
            End If
        End Sub

    End Class

End Namespace
