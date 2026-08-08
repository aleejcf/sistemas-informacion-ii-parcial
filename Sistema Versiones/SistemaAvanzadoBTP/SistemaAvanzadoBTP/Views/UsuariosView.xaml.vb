Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class UsuariosView
        Inherits Window

        Private _usuarios As ObservableCollection(Of Usuario)

        Public Sub New()
            InitializeComponent()
            CargarUsuarios()
        End Sub

        Private Sub CargarUsuarios()
            Dim lista = UsuarioService.ObtenerTodos()
            _usuarios = New ObservableCollection(Of Usuario)(lista)
            GridUsuarios.ItemsSource = _usuarios
            ActualizarContador()
        End Sub

        Private Sub ActualizarContador()
            TxtContador.Text = $"{_usuarios.Count} usuario(s) registrado(s)"
        End Sub

        Private Sub TxtBuscar_TextChanged(sender As Object, e As TextChangedEventArgs)
            PlaceholderBuscar.Visibility = If(String.IsNullOrEmpty(TxtBuscar.Text), Visibility.Visible, Visibility.Collapsed)

            Dim resultados = UsuarioService.Buscar(TxtBuscar.Text)
            _usuarios = New ObservableCollection(Of Usuario)(resultados)
            GridUsuarios.ItemsSource = _usuarios
            ActualizarContador()
        End Sub

        ' ── CRUD ─────────────────────────────────────────────────────

        Private Sub BtnAgregar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim dialogo As New UsuarioEditarView(Nothing)
            If dialogo.ShowDialog() = True Then
                CargarUsuarios()
                DialogoBTP.MostrarInformacion(
                    "Usuario creado correctamente. Se envió la contraseña temporal a su correo.", "Listo")
            End If
        End Sub

        Private Sub BtnEditar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim seleccionado As Usuario = TryCast(GridUsuarios.SelectedItem, Usuario)
            If seleccionado Is Nothing Then
                DialogoBTP.MostrarAdvertencia("Selecciona un usuario de la lista primero.", "Atención")
                Return
            End If

            Dim dialogo As New UsuarioEditarView(seleccionado)
            If dialogo.ShowDialog() = True Then
                CargarUsuarios()
                DialogoBTP.MostrarInformacion("Usuario actualizado correctamente.", "Listo")
            End If
        End Sub

        Private Sub BtnEliminar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim seleccionado As Usuario = TryCast(GridUsuarios.SelectedItem, Usuario)
            If seleccionado Is Nothing Then
                DialogoBTP.MostrarAdvertencia("Selecciona un usuario de la lista primero.", "Atención")
                Return
            End If

            Dim confirmar As Boolean = DialogoBTP.MostrarPregunta(
                $"¿Deseas desactivar a '{seleccionado.NombreCompleto}'? No podrá iniciar sesión.",
                "Confirmar desactivación")

            If confirmar Then
                If UsuarioService.Eliminar(seleccionado.UsuarioID) Then
                    _usuarios.Remove(seleccionado)
                    ActualizarContador()
                    SoundPlayer.Exito()
                Else
                    SoundPlayer.Error()
                    DialogoBTP.MostrarError("No se pudo desactivar el usuario.", "Error")
                End If
            End If
        End Sub

        Private Sub BtnActualizar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            TxtBuscar.Text = ""
            CargarUsuarios()
        End Sub

        Private Sub BtnCerrar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Me.Close()
        End Sub

        Private Sub Window_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Me.DragMove()
        End Sub

    End Class

End Namespace
