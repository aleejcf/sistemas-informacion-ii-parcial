Public Class Form1

    ' Botón Calcular
    Private Sub btnCalcular_Click(sender As Object, e As EventArgs) Handles btnCalcular.Click
        Dim vn1, vn2, vn3, vnp As Double

        ' Validar que los campos no estén vacíos y sean números
        If Not Double.TryParse(txtNota1.Text, vn1) Then
            MessageBox.Show("Ingrese un número válido en Nota 1", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNota1.Focus()
            Return
        End If

        If Not Double.TryParse(txtNota2.Text, vn2) Then
            MessageBox.Show("Ingrese un número válido en Nota 2", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNota2.Focus()
            Return
        End If

        If Not Double.TryParse(txtNota3.Text, vn3) Then
            MessageBox.Show("Ingrese un número válido en Nota 3", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNota3.Focus()
            Return
        End If

        ' Calcular promedio
        vnp = (vn1 + vn2 + vn3) / 3

        ' Mostrar promedio con 2 decimales
        txtPromedio.Text = vnp.ToString("N2")

        ' Cambiar color y mostrar mensaje según nota
        If vnp >= 10.5 Then
            txtPromedio.ForeColor = Color.Blue
            MessageBox.Show("Aprobado", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            txtPromedio.ForeColor = Color.Red
            MessageBox.Show("Desaprobado", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Botón Borrar (Nuevo)
    Private Sub btnBorrar_Click(sender As Object, e As EventArgs) Handles btnBorrar.Click
        ' Limpiar todos los TextBox
        txtNota1.Clear()
        txtNota2.Clear()
        txtNota3.Clear()
        txtPromedio.Clear()

        ' Restablecer color del promedio (opcional)
        txtPromedio.ForeColor = SystemColors.WindowText

        ' Poner el cursor en la primera nota
        txtNota1.Focus()
    End Sub

    ' Opcional: Permitir solo números y punto decimal en las notas
    Private Sub txtNota1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNota1.KeyPress
        SoloNumerosYPunto(sender, e)
    End Sub

    Private Sub txtNota2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNota2.KeyPress
        SoloNumerosYPunto(sender, e)
    End Sub

    Private Sub txtNota3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNota3.KeyPress
        SoloNumerosYPunto(sender, e)
    End Sub

    ' Función para permitir solo dígitos, punto y retroceso
    Private Sub SoloNumerosYPunto(sender As Object, e As KeyPressEventArgs)
        Dim txt As TextBox = CType(sender, TextBox)
        If Char.IsDigit(e.KeyChar) OrElse e.KeyChar = "."c OrElse Asc(e.KeyChar) = 8 Then
            ' Evitar más de un punto decimal
            If e.KeyChar = "."c AndAlso txt.Text.Contains(".") Then
                e.Handled = True
            Else
                e.Handled = False
            End If
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        End
    End Sub

    ' Sin barra de título no hay de dónde agarrar la ventana con el mouse,
    ' así que se puede mover haciendo clic y arrastrando sobre el fondo.
    Private arrastrando As Boolean = False
    Private puntoInicialCursor As Point
    Private puntoInicialForma As Point

    Private Sub Form1_MouseDown(sender As Object, e As MouseEventArgs) Handles Me.MouseDown
        arrastrando = True
        puntoInicialCursor = Cursor.Position
        puntoInicialForma = Me.Location
    End Sub

    Private Sub Form1_MouseMove(sender As Object, e As MouseEventArgs) Handles Me.MouseMove
        If arrastrando Then
            Dim dx = Cursor.Position.X - puntoInicialCursor.X
            Dim dy = Cursor.Position.Y - puntoInicialCursor.Y
            Me.Location = New Point(puntoInicialForma.X + dx, puntoInicialForma.Y + dy)
        End If
    End Sub

    Private Sub Form1_MouseUp(sender As Object, e As MouseEventArgs) Handles Me.MouseUp
        arrastrando = False
    End Sub
End Class
