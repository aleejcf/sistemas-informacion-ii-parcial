Public Class Form1

    Private Sub rb10_CheckedChanged(sender As Object, e As EventArgs) Handles rb10.CheckedChanged
        If rb10.Checked Then
            CalcularBonificacion(0.1)
        End If
    End Sub

    Private Sub rb20_CheckedChanged(sender As Object, e As EventArgs) Handles rb20.CheckedChanged
        If rb20.Checked Then
            CalcularBonificacion(0.2)
        End If
    End Sub

    Private Sub rb35_CheckedChanged(sender As Object, e As EventArgs) Handles rb35.CheckedChanged
        If rb35.Checked Then
            CalcularBonificacion(0.35)
        End If
    End Sub

    Private Sub CalcularBonificacion(porcentaje As Double)
        Dim sueldo As Double

        If Not Double.TryParse(txtSueldo.Text, sueldo) Then
            MessageBox.Show("Ingrese un sueldo válido (número).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSueldo.Focus()
            Return
        End If

        Dim bonificacion As Double = sueldo * porcentaje
        Dim total As Double = sueldo + bonificacion

        txtBonificacion.Text = bonificacion.ToString("N2")
        txtTotal.Text = total.ToString("N2")
    End Sub

    Private Sub txtSueldo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSueldo.KeyPress
        ' Solo números, punto y retroceso
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso Asc(e.KeyChar) <> 8 Then
            e.Handled = True
        End If
        If e.KeyChar = "."c AndAlso txtSueldo.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtSueldo.Clear()
        txtBonificacion.Clear()
        txtTotal.Clear()
        txtSueldo.Focus()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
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
