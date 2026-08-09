Public Class Form1

    Private Sub btnCalcular_Click(sender As Object, e As EventArgs) Handles btnCalcular.Click
        Dim anguloGrados As Double
        Dim radianes As Double
        Dim seno, coseno, tangente As Double

        ' Validar que se haya ingresado un número válido
        If Not Double.TryParse(txtAngulo.Text, anguloGrados) Then
            MessageBox.Show("Ingrese un ángulo válido (número).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAngulo.Focus()
            Return
        End If

        ' Convertir grados a radianes
        radianes = anguloGrados * Math.PI / 180.0

        ' Calcular seno y coseno
        seno = Math.Sin(radianes)
        coseno = Math.Cos(radianes)

        ' Mostrar SENO y COSENO con notación científica automática (sin formato fijo)
        txtSeno.Text = seno.ToString()
        txtCoseno.Text = coseno.ToString()

        ' Calcular TANGENTE evitando división por cero (ángulos de 90°, 270°, etc.)
        If Math.Abs(coseno) < 0.0000000001 Then
            txtTangente.Text = "No definido (infinito)"
        Else
            tangente = Math.Tan(radianes)
            txtTangente.Text = tangente.ToString()
        End If
    End Sub

    ' Opcional: Permitir solo números, punto y signo negativo en el ángulo
    Private Sub txtAngulo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAngulo.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso e.KeyChar <> "-"c AndAlso Asc(e.KeyChar) <> 8 Then
            e.Handled = True
        End If
        ' Evitar múltiples puntos o múltiples signos negativos
        If e.KeyChar = "."c AndAlso txtAngulo.Text.Contains(".") Then
            e.Handled = True
        End If
        If e.KeyChar = "-"c AndAlso (txtAngulo.Text.Length > 0 OrElse txtAngulo.Text.Contains("-")) Then
            e.Handled = True
        End If
    End Sub

    ' Limpiar los campos al cargar el formulario
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtAngulo.Clear()
        txtSeno.Clear()
        txtCoseno.Clear()
        txtTangente.Clear()
        txtAngulo.Focus()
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
