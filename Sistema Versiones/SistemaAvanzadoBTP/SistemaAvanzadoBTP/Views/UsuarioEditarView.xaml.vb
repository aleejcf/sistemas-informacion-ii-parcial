Imports System.Windows
Imports System.Windows.Input

Namespace SistemaAvanzadoBTP.Views
    Partial Public Class UsuarioEditarView
        Inherits Window
        Private _usuarioExistente As Usuario
        Private _esEdicion As Boolean

        ''' <summary>
        ''' Si usuarioExistente es Nothing, el formulario crea una cuenta nueva
        ''' (genera contraseña temporal y la envía por correo).
        ''' Si recibe un Usuario, edita solo sus datos básicos y rol.
        ''' </summary>
        Public Sub New(usuarioExistente As Usuario)
            InitializeComponent()

            ' Evita que la ventana sea más alta que la pantalla disponible
            Me.MaxHeight = SystemParameters.WorkArea.Height - 20

            CmbRol.ItemsSource = Permisos.RolesDisponibles

            _usuarioExistente = usuarioExistente
            _esEdicion = usuarioExistente IsNot Nothing

            If _esEdicion Then
                TxtTitulo.Text = "EDITAR USUARIO"
                TxtNombre.Text = usuarioExistente.NombreCompleto
                TxtEmail.Text = usuarioExistente.Email
                TxtNombreUsuario.Text = usuarioExistente.NombreUsuario
                TxtNombreUsuario.IsEnabled = False ' no se permite cambiar el nombre de usuario al editar
                CmbRol.SelectedItem = usuarioExistente.Rol
                TxtNotaContrasena.Visibility = Visibility.Collapsed ' no aplica al editar
            Else
                CmbRol.SelectedIndex = 0
            End If
        End Sub

        Private Async Sub BtnGuardar_Click(sender As Object, e As RoutedEventArgs)
            If Not Validator.EsRequerido(TxtNombre.Text) Then
                MostrarError("⚠️ El nombre es obligatorio")
                Return
            End If
            If Not Validator.EsEmailValido(TxtEmail.Text) Then
                MostrarError("⚠️ El email no tiene un formato válido")
                Return
            End If
            If Not Validator.EsRequerido(TxtNombreUsuario.Text) Then
                MostrarError("⚠️ El nombre de usuario es obligatorio")
                Return
            End If
            If CmbRol.SelectedItem Is Nothing Then
                MostrarError("⚠️ Selecciona un rol")
                Return
            End If

            Dim rolSeleccionado As String = CmbRol.SelectedItem.ToString()

            ' Deshabilitar el botón mientras se procesa, para evitar doble clic
            ' (especialmente importante al crear, porque envía un correo).
            BtnGuardar.IsEnabled = False

            If _esEdicion Then
                Dim usuario As New Usuario With {
                    .UsuarioID = _usuarioExistente.UsuarioID,
                    .NombreCompleto = TxtNombre.Text.Trim(),
                    .Email = TxtEmail.Text.Trim(),
                    .Rol = rolSeleccionado
                }
                If UsuarioService.Actualizar(usuario) Then
                    SoundPlayer.Exito()
                    Me.DialogResult = True
                    Me.Close()
                Else
                    SoundPlayer.Error()
                    MostrarError("✗ Ocurrió un error al guardar. Intenta de nuevo.")
                    BtnGuardar.IsEnabled = True
                End If
            Else
                Dim exito As Boolean = Await AuthService.CrearUsuarioPorGerente(
                    TxtNombre.Text.Trim(), TxtEmail.Text.Trim(), TxtNombreUsuario.Text.Trim(), rolSeleccionado)

                If exito Then
                    SoundPlayer.Exito()
                    Me.DialogResult = True
                    Me.Close()
                Else
                    SoundPlayer.Error()
                    MostrarError("✗ No se pudo crear el usuario. Verifica que el usuario o el email no existan ya.")
                    BtnGuardar.IsEnabled = True
                End If
            End If
        End Sub

        Private Sub MostrarError(texto As String)
            TxtMensaje.Text = texto
            SoundPlayer.Error()
        End Sub

        Private Sub BtnCancelar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Me.DialogResult = False
            Me.Close()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub
    End Class
End Namespace
