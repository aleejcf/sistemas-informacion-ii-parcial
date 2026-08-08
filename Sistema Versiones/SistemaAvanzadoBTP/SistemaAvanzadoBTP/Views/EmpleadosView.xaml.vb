Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input

Namespace SistemaAvanzadoBTP.Views

    Partial Public Class EmpleadosView
        Inherits Window

        ''' <summary>
        ''' ObservableCollection en vez de List normal: cuando agregamos o quitamos
        ''' un elemento aquí, el DataGrid se actualiza solo, sin código adicional.
        ''' </summary>
        Private _empleados As ObservableCollection(Of Empleado)

        Public Sub New()
            InitializeComponent()
            CargarEmpleados()
        End Sub

        ''' <summary>Trae los datos frescos de la base y los conecta al DataGrid.</summary>
        Private Sub CargarEmpleados()
            Dim lista = EmpleadoService.ObtenerTodos()
            _empleados = New ObservableCollection(Of Empleado)(lista)
            GridEmpleados.ItemsSource = _empleados
            ActualizarContador()
        End Sub

        Private Sub ActualizarContador()
            TxtContador.Text = $"{_empleados.Count} empleado(s) registrado(s)"
        End Sub

        ''' <summary>Buscador en tiempo real: filtra en cada tecla presionada.</summary>
        Private Sub TxtBuscar_TextChanged(sender As Object, e As TextChangedEventArgs)
            PlaceholderBuscar.Visibility = If(String.IsNullOrEmpty(TxtBuscar.Text), Visibility.Visible, Visibility.Collapsed)

            Dim resultados = EmpleadoService.Buscar(TxtBuscar.Text)
            _empleados = New ObservableCollection(Of Empleado)(resultados)
            GridEmpleados.ItemsSource = _empleados
            ActualizarContador()
        End Sub

        ' ── CRUD ─────────────────────────────────────────────────────

        Private Sub BtnAgregar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim dialogo As New EmpleadoEditarView(Nothing)
            If dialogo.ShowDialog() = True Then
                CargarEmpleados()
                DialogoBTP.MostrarInformacion("Empleado agregado correctamente.", "Listo")
            End If
        End Sub

        Private Sub BtnEditar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim seleccionado As Empleado = TryCast(GridEmpleados.SelectedItem, Empleado)
            If seleccionado Is Nothing Then
                DialogoBTP.MostrarAdvertencia("Selecciona un empleado de la lista primero.", "Atención")
                Return
            End If

            Dim dialogo As New EmpleadoEditarView(seleccionado)
            If dialogo.ShowDialog() = True Then
                CargarEmpleados()
                DialogoBTP.MostrarInformacion("Empleado actualizado correctamente.", "Listo")
            End If
        End Sub

        Private Sub BtnEliminar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            Dim seleccionado As Empleado = TryCast(GridEmpleados.SelectedItem, Empleado)
            If seleccionado Is Nothing Then
                DialogoBTP.MostrarAdvertencia("Selecciona un empleado de la lista primero.", "Atención")
                Return
            End If

            Dim confirmar As Boolean = DialogoBTP.MostrarPregunta(
                $"¿Deseas eliminar a '{seleccionado.NombreCompleto}'?",
                "Confirmar eliminación")

            If confirmar Then
                If EmpleadoService.Eliminar(seleccionado.EmpleadoID) Then
                    _empleados.Remove(seleccionado) ' Refleja el cambio en el Grid al instante
                    ActualizarContador()
                    SoundPlayer.Exito()
                Else
                    SoundPlayer.Error()
                    DialogoBTP.MostrarError("No se pudo eliminar el empleado.", "Error")
                End If
            End If
        End Sub

        Private Sub BtnActualizar_Click(sender As Object, e As RoutedEventArgs)
            SoundPlayer.Click()
            TxtBuscar.Text = ""
            CargarEmpleados()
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
