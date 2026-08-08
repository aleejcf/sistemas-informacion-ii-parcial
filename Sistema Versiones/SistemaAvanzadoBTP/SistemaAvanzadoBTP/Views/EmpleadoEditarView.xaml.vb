Imports System.Globalization
Imports System.Windows
Imports System.Windows.Input

Namespace SistemaAvanzadoBTP.Views
    Partial Public Class EmpleadoEditarView
        Inherits Window
        Private _empleadoExistente As Empleado
        Private _esEdicion As Boolean

        ''' <summary>
        ''' Si empleadoExistente es Nothing, el formulario crea uno nuevo.
        ''' Si recibe un Empleado, precarga sus datos para editarlo.
        ''' </summary>
        Public Sub New(empleadoExistente As Empleado)
            InitializeComponent()

            ' Evita que la ventana sea más alta que la pantalla disponible (mismo fix que ClienteEditarView)
            Me.MaxHeight = SystemParameters.WorkArea.Height - 20

            _empleadoExistente = empleadoExistente
            _esEdicion = empleadoExistente IsNot Nothing

            If _esEdicion Then
                TxtTitulo.Text = "EDITAR EMPLEADO"
                TxtNombre.Text = empleadoExistente.NombreCompleto
                TxtCargo.Text = empleadoExistente.Cargo
                TxtTelefono.Text = empleadoExistente.Telefono
                TxtEmail.Text = empleadoExistente.Email
                TxtSueldo.Text = FormatearMoneda(empleadoExistente.SueldoMensual)
                DpFechaContratacion.SelectedDate = empleadoExistente.FechaContratacion
            Else
                ' Por defecto, en un empleado nuevo se sugiere la fecha de hoy,
                ' pero el usuario puede cambiarla manualmente en el DatePicker.
                DpFechaContratacion.SelectedDate = Date.Today
                TxtSueldo.Text = FormatearMoneda(0D)
            End If
        End Sub

        ' ── Manejo del campo de Sueldo con formato moneda "L. 0.00" ──────────

        ''' <summary>Al entrar al campo, se quita el formato para facilitar la edición del número puro.</summary>
        Private Sub TxtSueldo_GotFocus(sender As Object, e As RoutedEventArgs)
            Dim valor As Decimal = ObtenerSueldoNumerico()
            TxtSueldo.Text = If(valor = 0D, "", valor.ToString("0.##", CultureInfo.InvariantCulture))
            TxtSueldo.SelectAll()
        End Sub

        ''' <summary>Al salir del campo, se aplica el formato de moneda "L. 0.00".</summary>
        Private Sub TxtSueldo_LostFocus(sender As Object, e As RoutedEventArgs)
            Dim valor As Decimal = ObtenerSueldoNumerico()
            TxtSueldo.Text = FormatearMoneda(valor)
        End Sub

        ''' <summary>Solo permite dígitos y un único punto decimal mientras se escribe.</summary>
        Private Sub TxtSueldo_PreviewTextInput(sender As Object, e As TextCompositionEventArgs)
            Dim caracter As String = e.Text
            Dim yaTienePunto As Boolean = TxtSueldo.Text.Contains(".")

            If caracter = "." AndAlso Not yaTienePunto Then
                e.Handled = False
            ElseIf Char.IsDigit(caracter, 0) Then
                e.Handled = False
            Else
                e.Handled = True ' bloquea cualquier otro carácter (letras, signos, segundo punto)
            End If
        End Sub

        ''' <summary>Convierte el texto actual del campo Sueldo (con o sin formato) a Decimal de forma segura.</summary>
        Private Function ObtenerSueldoNumerico() As Decimal
            Dim textoLimpio As String = TxtSueldo.Text.Replace("L.", "").Replace("L", "").Trim()
            Dim valor As Decimal
            If Decimal.TryParse(textoLimpio, NumberStyles.Any, CultureInfo.InvariantCulture, valor) Then
                Return valor
            End If
            Return 0D
        End Function

        Private Function FormatearMoneda(valor As Decimal) As String
            Return "L. " & valor.ToString("N2", CultureInfo.InvariantCulture)
        End Function

        ' ── Guardar / Cancelar ────────────────────────────────────────────

        Private Sub BtnGuardar_Click(sender As Object, e As RoutedEventArgs)
            If Not Validator.EsRequerido(TxtNombre.Text) Then
                MostrarError("⚠️ El nombre es obligatorio")
                Return
            End If
            If Not String.IsNullOrWhiteSpace(TxtEmail.Text) AndAlso Not Validator.EsEmailValido(TxtEmail.Text) Then
                MostrarError("⚠️ El email no tiene un formato válido")
                Return
            End If
            If DpFechaContratacion.SelectedDate Is Nothing Then
                MostrarError("⚠️ Selecciona la fecha de contratación")
                Return
            End If

            Dim empleado As New Empleado With {
                .NombreCompleto = TxtNombre.Text.Trim(),
                .Cargo = TxtCargo.Text.Trim(),
                .Telefono = TxtTelefono.Text.Trim(),
                .Email = TxtEmail.Text.Trim(),
                .SueldoMensual = ObtenerSueldoNumerico(),
                .FechaContratacion = DpFechaContratacion.SelectedDate.Value
            }

            Dim exito As Boolean
            If _esEdicion Then
                empleado.EmpleadoID = _empleadoExistente.EmpleadoID
                exito = EmpleadoService.Actualizar(empleado)
            Else
                exito = EmpleadoService.Insertar(empleado)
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
