Public Class Form1
    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles txtnotaC.TextChanged

    End Sub

    Private Sub btncalcular_Click(sender As Object, e As EventArgs) Handles btncalcular.Click
        Dim notaa As Byte, notab As Byte, notac As Byte
        Dim prom As Single
        Dim situacion As String

        notaa = Val(txtnotaA.Text)
        notab = Val(txtnotaB.Text)
        notac = Val(txtnotaC.Text)

        prom = (notaa * 3 + notab * 4 + notac * 2) / 9

        If (prom >= 10.5) Then
            situacion = "Aprobado"
        Else
            situacion = "Desaprobado"
        End If

        txtpromedio.Text = prom.ToString()
        txtsituacion.Text = situacion
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        txtnotaA.Clear()
        txtnotaB.Clear()
        txtnotaC.Clear()
        txtpromedio.Clear()
        txtsituacion.Clear()
        txtnotaA.Focus()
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
