Public Class Form1
    Private Sub btncalcular_Click(sender As Object, e As EventArgs) Handles btncalcular.Click
        Dim vsuel, vdessoles, vneto As Double
        Dim vdespor As Integer

        ' Validar que el TextBox1 no esté vacío y contenga un número
        If String.IsNullOrWhiteSpace(TextBox1.Text) Then
            MessageBox.Show("Ingrese un sueldo válido.")
            Return
        End If

        ' Intentar convertir el texto a número
        If Not Double.TryParse(TextBox1.Text, vsuel) Then
            MessageBox.Show("El sueldo debe ser un valor numérico.")
            Return
        End If

        ' Validar sueldo mínimo
        If vsuel < 350 Then
            MessageBox.Show("EL SUELDO DEBE SER MAYOR O IGUAL A 350" & vbCrLf & "ARREGLALO")
            Return
        End If

        ' Calcular descuento según rangos
        If vsuel <= 1200 Then
            vdespor = 22
            vdessoles = vsuel * 0.22
        ElseIf vsuel <= 2500 Then
            vdespor = 19
            vdessoles = vsuel * 0.19
        ElseIf vsuel <= 5000 Then
            vdespor = 15
            vdessoles = vsuel * 0.15
        ElseIf vsuel <= 10000 Then
            vdespor = 9
            vdessoles = vsuel * 0.09
        Else ' Sueldo > 10000
            vdespor = 3
            vdessoles = vsuel * 0.03
        End If

        vneto = vsuel - vdessoles

        ' Mostrar resultados
        TextBox2.Text = vdespor.ToString()
        TextBox3.Text = vdessoles.ToString("N2")
        TextBox4.Text = vneto.ToString("N2")
    End Sub

    ' Permitir solo números, punto decimal y tecla de borrar
    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        ' Permitir dígitos, punto decimal, y tecla de retroceso (8)
        If Char.IsDigit(e.KeyChar) OrElse e.KeyChar = "."c OrElse Asc(e.KeyChar) = 8 Then
            ' Evitar múltiples puntos decimales
            If e.KeyChar = "."c AndAlso TextBox1.Text.Contains(".") Then
                e.Handled = True
            Else
                e.Handled = False
            End If
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        ' Limpiar cajas de texto
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""

        ' Colocar el cursor en el primer campo
        TextBox1.Focus()
    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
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
