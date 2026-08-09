Imports System.IO

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Cargar los códigos en el ListBox
        ListBox1.Items.Add("A001")
        ListBox1.Items.Add("A002")
        ListBox1.Items.Add("A003")
        ListBox1.Items.Add("A004")
        ListBox1.Items.Add("A005")
        ListBox1.Items.Add("A006")
        ListBox1.Items.Add("A007")
        ListBox1.Items.Add("A008")
        ListBox1.Items.Add("A009")
        ListBox1.Items.Add("A010")
        ListBox1.Items.Add("A011")
        ListBox1.Items.Add("A012")
    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged
        ' Mostrar el código seleccionado
        TextBox1.Text = ListBox1.SelectedItem.ToString()

        ' Ruta del video: usa el código + .mp4 (ej. "A001.mp4")
        Dim rutaVideo As String = Path.Combine(Application.StartupPath, TextBox1.Text & ".mp4")

        ' Cargar y reproducir el video
        AxWindowsMediaPlayer1.URL = rutaVideo
        AxWindowsMediaPlayer1.Ctlcontrols.play()

        ' Asignar los datos según el índice (igual que en tu programa de imágenes)
        Select Case (ListBox1.SelectedIndex)
            Case 0   ' A001
                TextBox2.Text = "iPhone 16e"
                TextBox3.Text = "L 18,995"
                TextBox4.Text = "12"

            Case 1   ' A002
                TextBox2.Text = "HONOR Magic7 Pro"
                TextBox3.Text = "L 19,760"
                TextBox4.Text = "8"

            Case 2   ' A003
                TextBox2.Text = "HONOR 400"
                TextBox3.Text = "L 13,999"
                TextBox4.Text = "25"

            Case 3   ' A004
                TextBox2.Text = "Apple Vision Pro"
                TextBox3.Text = "L 89,999"
                TextBox4.Text = "3"

            Case 4   ' A005
                TextBox2.Text = "Meta Quest 3"
                TextBox3.Text = "L 16,999"
                TextBox4.Text = "10"

            Case 5   ' A006
                TextBox2.Text = "Starlink Kit"
                TextBox3.Text = "L 9,999"
                TextBox4.Text = "18"

            Case 6   ' A007
                TextBox2.Text = "Samsung Galaxy Ring"
                TextBox3.Text = "L 10,499"
                TextBox4.Text = "15"

            Case 7   ' A008
                TextBox2.Text = "DJI Air 3S"
                TextBox3.Text = "L 34,999"
                TextBox4.Text = "6"

            Case 8   ' A009
                TextBox2.Text = "PlayStation 5 Pro"
                TextBox3.Text = "L 20,400"
                TextBox4.Text = "9"

            Case 9   ' A010
                TextBox2.Text = "Nintendo Switch 2"
                TextBox3.Text = "L 16,500"
                TextBox4.Text = "14"

            Case 10  ' A011
                TextBox2.Text = "MacBook Pro M4"
                TextBox3.Text = "L 49,999"
                TextBox4.Text = "5"

            Case 11  ' A012
                TextBox2.Text = "Hisense MiniLED TV 65"
                TextBox3.Text = "L 24,999"
                TextBox4.Text = "11"

            Case Else
                TextBox2.Text = "otrito"
                TextBox3.Text = "560"
                TextBox4.Text = "85"
        End Select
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
