
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Partial Class OperadoresAritmeticos

    Private Sub btnlimpiar_Click(sender As Object, e As EventArgs) Handles btnlimpiar.Click

        txtnum1.Clear()
        txtnum2.Clear()
        txtsuma.Clear()
        txtresta.Clear()
        txtmul.Clear()
        txtdiv.Clear()
        txtpot.Clear()
        txtraiz.Clear()

        txtnum1.Focus()

    End Sub

    Private Sub btncalcular_Click(sender As Object, e As EventArgs) Handles btncalcular.Click

        ' Variables
        Dim num1, num2 As Double

        ' Obtener números
        num1 = Val(txtnum1.Text)
        num2 = Val(txtnum2.Text)

        ' Mostrar resultados en TextBox
        txtsuma.Text = num1 + num2
        txtresta.Text = num1 - num2
        txtmul.Text = num1 * num2
        txtdiv.Text = num1 / num2
        txtpot.Text = num1 ^ num2
        txtraiz.Text = Math.Sqrt(num1)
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
