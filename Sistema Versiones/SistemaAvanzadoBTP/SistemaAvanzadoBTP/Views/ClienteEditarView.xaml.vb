Imports System.Windows
Imports System.Windows.Input
Namespace SistemaAvanzadoBTP.Views
    Partial Public Class ClienteEditarView
        Inherits Window
        Private _clienteExistente As Cliente
        Private _esEdicion As Boolean
        ''' <summary>
        ''' Si clienteExistente es Nothing, el formulario crea uno nuevo.
        ''' Si recibe un Cliente, precarga sus datos para editarlo.
        ''' </summary>
        Public Sub New(clienteExistente As Cliente)
            InitializeComponent()

            ' Evita que la ventana sea más alta que la pantalla disponible
            Me.MaxHeight = SystemParameters.WorkArea.Height - 20

            _clienteExistente = clienteExistente
            _esEdicion = clienteExistente IsNot Nothing
            If _esEdicion Then
                TxtTitulo.Text = "EDITAR CLIENTE"
                TxtNombre.Text = clienteExistente.NombreCompleto
                TxtTelefono.Text = clienteExistente.Telefono
                TxtEmail.Text = clienteExistente.Email
                TxtDireccion.Text = clienteExistente.Direccion
            End If
        End Sub
        Private Sub BtnGuardar_Click(sender As Object, e As RoutedEventArgs)
            If Not Validator.EsRequerido(TxtNombre.Text) Then
                MostrarError("⚠️ El nombre es obligatorio")
                Return
            End If
            If Not String.IsNullOrWhiteSpace(TxtEmail.Text) AndAlso Not Validator.EsEmailValido(TxtEmail.Text) Then
                MostrarError("⚠️ El email no tiene un formato válido")
                Return
            End If
            Dim cliente As New Cliente With {
                .NombreCompleto = TxtNombre.Text.Trim(),
                .Telefono = TxtTelefono.Text.Trim(),
                .Email = TxtEmail.Text.Trim(),
                .Direccion = TxtDireccion.Text.Trim()
            }
            Dim exito As Boolean
            If _esEdicion Then
                cliente.ClienteID = _clienteExistente.ClienteID
                exito = ClienteService.Actualizar(cliente)
            Else
                exito = ClienteService.Insertar(cliente)
            End If
            If exito Then
                SoundPlayer.Exito()
                Me.DialogResult = True
                Me.Close()
            Else
                SoundPlayer.Error()
                MostrarError("✗ Ocurrió un error al guardar. Intenta de nuevo.")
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
