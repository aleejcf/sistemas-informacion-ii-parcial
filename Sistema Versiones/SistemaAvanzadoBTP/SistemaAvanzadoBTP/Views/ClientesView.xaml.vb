Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class ClientesView
        Inherits Window

        ''' <summary>
        ''' ObservableCollection en vez de List normal: cuando agregamos o quitamos
        ''' un elemento aquí, el DataGrid se actualiza solo, sin código adicional.
        ''' Esto es lo que da el efecto de "tiempo real" sin recargar la ventana.
        ''' </summary>
        Private _clientes As ObservableCollection(Of Cliente)

        Public Sub New()
            InitializeComponent()
            CargarClientes()
        End Sub

        ''' <summary>Trae los datos frescos de la base y los conecta al DataGrid.</summary>
        Private Sub CargarClientes()
            Dim lista = ClienteService.ObtenerTodos()
            _clientes = New ObservableCollection(Of Cliente)(lista)
            GridClientes.ItemsSource = _clientes
            ActualizarContador()
        End Sub

        Private Sub ActualizarContador()
            TxtContador.Text = $"{_clientes.Count} cliente(s) registrado(s)"
        End Sub

        ''' <summary>Buscador en tiempo real: filtra en cada tecla presionada.</summary>
        Private Sub TxtBuscar_TextChanged(sender As Object, e As TextChangedEventArgs)
            PlaceholderBuscar.Visibility = If(String.IsNullOrEmpty(TxtBuscar.Text), Visibility.Visible, Visibility.Collapsed)

            Dim resultados = ClienteService.Buscar(TxtBuscar.Text)
            _clientes = New ObservableCollection(Of Cliente)(resultados)
            GridClientes.ItemsSource = _clientes
            ActualizarContador()
        End Sub

        ' ── CRUD ─────────────────────────────────────────────────────

        Private Sub BtnAgregar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim dialogo As New ClienteEditarView(Nothing)
            If dialogo.ShowDialog() = True Then
                CargarClientes()
                DialogoBTP.MostrarInformacion("Cliente agregado correctamente.", "Listo")
            End If
        End Sub

        Private Sub BtnEditar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim seleccionado As Cliente = TryCast(GridClientes.SelectedItem, Cliente)
            If seleccionado Is Nothing Then
                DialogoBTP.MostrarAdvertencia("Selecciona un cliente de la lista primero.", "Atención")
                Return
            End If

            Dim dialogo As New ClienteEditarView(seleccionado)
            If dialogo.ShowDialog() = True Then
                CargarClientes()
                DialogoBTP.MostrarInformacion("Cliente actualizado correctamente.", "Listo")
            End If
        End Sub

        Private Sub BtnEliminar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim seleccionado As Cliente = TryCast(GridClientes.SelectedItem, Cliente)
            If seleccionado Is Nothing Then
                DialogoBTP.MostrarAdvertencia("Selecciona un cliente de la lista primero.", "Atención")
                Return
            End If

            Dim confirmar As Boolean = DialogoBTP.MostrarPregunta(
                $"¿Deseas eliminar a '{seleccionado.NombreCompleto}'?",
                "Confirmar eliminación")

            If confirmar Then
                If ClienteService.Eliminar(seleccionado.ClienteID) Then
                    _clientes.Remove(seleccionado) ' Refleja el cambio en el Grid al instante
                    ActualizarContador()
                    SoundPlayer.Exito()
                Else
                    SoundPlayer.Error()
                    DialogoBTP.MostrarError("No se pudo eliminar el cliente.", "Error")
                End If
            End If
        End Sub

        Private Sub BtnActualizar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            TxtBuscar.Text = ""
            CargarClientes()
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
