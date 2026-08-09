Public Class Form1

    ' Botón Calcular
    Private Sub ButtonCalcular_Click(sender As Object, e As EventArgs) Handles ButtonCalcular.Click
        Dim sueldoBruto, descuento As Double
        descuento = 0
        sueldoBruto = CDbl(TextBoxSueldoBruto.Text)

        If CheckBoxAFP.Checked Then
            descuento = descuento + sueldoBruto * 0.11
        End If
        If CheckBoxCPI.Checked Then
            descuento = descuento + 15
        End If
        If CheckBoxOtros.Checked Then
            descuento = descuento + CDbl(TextBoxOtros.Text)
        End If

        TextBoxDescuento.Text = descuento
        TextBoxNeto.Text = CStr(sueldoBruto - descuento)
    End Sub

    ' Al marcar/desmarcar "otros", se habilita/deshabilita el TextBox de otros
    Private Sub CheckBoxOtros_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxOtros.CheckedChanged
        TextBoxOtros.Enabled = CheckBoxOtros.Checked
    End Sub

    ' Al cargar el formulario, deshabilitar el cuadro de "otros"
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBoxOtros.Enabled = False
        ' Asegurar que el sueldo bruto se pueda escribir
        TextBoxSueldoBruto.Enabled = True
        TextBoxSueldoBruto.ReadOnly = False
    End Sub

    ' Opcional: limpiar el texto de "otros" cuando se deshabilita (evita valores antiguos)
    Private Sub TextBoxOtros_EnabledChanged(sender As Object, e As EventArgs) Handles TextBoxOtros.EnabledChanged
        If Not TextBoxOtros.Enabled Then
            TextBoxOtros.Clear()
        End If
    End Sub

    ' (Opcional) Para evitar errores si el usuario escribe letras, agrega esta validación simple
    ' Si quieres mantener exactamente tu código original, puedes borrar estos dos eventos.
    Private Sub TextBoxSueldoBruto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBoxSueldoBruto.KeyPress
        ' Permitir solo números, punto y retroceso
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso Asc(e.KeyChar) <> 8 Then
            e.Handled = True
        End If
        ' Evitar dos puntos
        If e.KeyChar = "."c AndAlso TextBoxSueldoBruto.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    Private Sub TextBoxOtros_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBoxOtros.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso Asc(e.KeyChar) <> 8 Then
            e.Handled = True
        End If
        If e.KeyChar = "."c AndAlso TextBoxOtros.Text.Contains(".") Then
            e.Handled = True
        End If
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

    ' Sin barra de título tampoco hay botón de cierre de Windows; este
    ' ejercicio no traía su propio botón "Salir", así que se agrega uno
    ' flotante arriba a la derecha.
    Private WithEvents btnSalirFlotante As New Button

    Private Sub AgregarBotonSalir(sender As Object, e As EventArgs) Handles MyBase.Load
        btnSalirFlotante.Text = "X"
        btnSalirFlotante.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnSalirFlotante.Size = New Size(28, 24)
        btnSalirFlotante.Location = New Point(Me.ClientSize.Width - 34, 6)
        btnSalirFlotante.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSalirFlotante.FlatStyle = FlatStyle.Flat
        btnSalirFlotante.BackColor = Color.FromArgb(240, 240, 240)
        btnSalirFlotante.TabStop = False
        Me.Controls.Add(btnSalirFlotante)
        btnSalirFlotante.BringToFront()
    End Sub

    Private Sub btnSalirFlotante_Click(sender As Object, e As EventArgs) Handles btnSalirFlotante.Click
        Me.Close()
    End Sub
End Class
