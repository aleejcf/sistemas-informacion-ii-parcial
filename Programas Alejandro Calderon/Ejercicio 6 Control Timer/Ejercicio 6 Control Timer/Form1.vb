Public Class Form1
    Private num As Integer = 0
    Private dx As Integer = 5
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label3.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load



        Label3.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
        Timer1.Enabled = True
        Timer1.Interval = 1000
        Timer2.Interval = 500
    End Sub

    Private Sub btnplay_Click(sender As Object, e As EventArgs) Handles btnplay.Click
        Timer2.Enabled = True
    End Sub

    Private Sub btnstop_Click(sender As Object, e As EventArgs) Handles btnstop.Click
        Timer2.Enabled = False
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        If (num Mod 2 = 0) Then
            Label1.Visible = True
            Label2.Visible = False
        Else
            Label1.Visible = False
            Label2.Visible = True
        End If
        num = num + 1

        ' Animación de Label4: mover horizontalmente y rebotar dentro de GroupBox1
        Label4.Left = Label4.Left + dx
        If Label4.Left + Label4.Width >= GroupBox1.ClientSize.Width Then
            Label4.Left = GroupBox1.ClientSize.Width - Label4.Width
            dx = -Math.Abs(dx)
        ElseIf Label4.Left <= 0 Then
            Label4.Left = 0
            dx = Math.Abs(dx)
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
