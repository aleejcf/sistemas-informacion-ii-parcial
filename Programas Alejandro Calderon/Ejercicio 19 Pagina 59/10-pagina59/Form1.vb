Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Trim(TextBox1.Text) = "" Then
            MessageBox.Show("Ingresa un alumno")
            TextBox1.Focus()

        Else : ListBox1.Items.Add(TextBox1.Text)
            TextBox2.Text = ListBox1.Items.Count()
            TextBox1.Text = Space(0)
            TextBox1.Focus()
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
