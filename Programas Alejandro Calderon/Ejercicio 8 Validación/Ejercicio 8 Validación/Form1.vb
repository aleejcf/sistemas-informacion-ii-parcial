Public Class Form1
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub btnenviar_Click(sender As Object, e As EventArgs) Handles btnenviar.Click
        Try
            If Me.ValidateChildren And txtnombre.Text <> String.Empty And
               Val(txtedad.Text) - Int(Val(txtedad.Text)) = 0 And
               txtsalario.Text <> String.Empty Then
                MessageBox.Show("Datos Registrados Correctamente",
                                "Registro de Usuarios",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Exclamation)
            Else
                MessageBox.Show("Ingrese correctamente algunos Datos remarcados",
                                "Registro de Usuarios",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Exclamation)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        txtnombre.Clear()
        txtedad.Clear()
        txtsalario.Clear()
        txtdescripcion.Clear()
        txtnombre.Focus()
    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        Dim opcion As DialogResult
        opcion = MessageBox.Show("Realmente desea Salir",
                                 "Salir del Programa",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question)
        If (opcion = DialogResult.Yes) Then
            Me.Close()
        End If
    End Sub

    Private Sub txtnombre_TextChanged(sender As Object,
        e As System.ComponentModel.CancelEventArgs) Handles txtnombre.Validating
        If DirectCast(sender, TextBox).Text.Length > 0 Then
            Me.erroricono.SetError(sender, "")
        Else
            Me.erroricono.SetError(sender, "Ingrese el nombre del usuario, este dato es obligatorio")
        End If
    End Sub

    Private Sub txtedad_Validating(sender As Object,
    e As System.ComponentModel.CancelEventArgs) Handles txtedad.Validating
        If txtedad.Text = "" Then
            Me.erroricono.SetError(sender, "Ingrese la edad del usuario, este dato es obligatorio")
        ElseIf Val(txtedad.Text) - Int(Val(txtedad.Text)) <> 0 Then
            Me.erroricono.SetError(sender, "Ingrese solo números enteros")
        Else
            Me.erroricono.SetError(sender, "")
        End If
    End Sub

    Private Sub txtsalario_TextChanged(sender As Object,
        e As System.ComponentModel.CancelEventArgs) Handles txtsalario.Validating, txtsalario.TextChanged
        If DirectCast(sender, TextBox).Text.Length > 0 Then
            erroricono.SetError(sender, "")
        Else
            erroricono.SetError(sender, "Ingrese el salario del usuario, este dato es obligatorio")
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
End Class
