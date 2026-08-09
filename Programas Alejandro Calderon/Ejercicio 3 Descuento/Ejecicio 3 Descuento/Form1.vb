Public Class Form1
    Private Sub btncalcular_Click(sender As Object, e As EventArgs) Handles btncalcular.Click
        'Declaración de variables
        Dim cant As Integer
        Dim punitario As Single, pparcial As Single
        Dim desc As Single, pneto As Single
        Dim marcadodesc As Boolean

        'Entrada de datos
        cant = Val(txtcantidad.Text)
        punitario = Val(txtprecio.Text)
        marcadodesc = chkseleccion.Checked

        'Inicializamos el descuento en 0
        desc = 0

        'Proceso
        pparcial = cant * punitario

        'Evaluamos si tiene o no descuento
        If marcadodesc = True Then
            desc = pparcial * 0.07
        End If

        pneto = pparcial - desc

        'Salida de Información
        txtparcial.Text = pparcial.ToString()
        txtdescuento.Text = desc.ToString()
        txtneto.Text = pneto.ToString()

    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        End
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        txtcantidad.Clear()
        txtprecio.Clear()
        txtparcial.Clear()
        txtdescuento.Clear()
        txtneto.Clear()
        chkseleccion.Checked = False
        txtprecio.Focus()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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
