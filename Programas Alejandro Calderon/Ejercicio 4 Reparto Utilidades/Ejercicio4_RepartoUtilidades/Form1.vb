Public Class Form1
    Private Sub btncalcular_Click(sender As Object, e As EventArgs) Handles btncalcular.Click
        Dim salario As Single
        Dim antiguedad As Byte
        Dim utilidad As Single

        salario = Val(txtsalario.Text)
        antiguedad = CByte(Val(cboantiguedad.Text))

        If (antiguedad < 1) Then
            utilidad = salario * 5 / 100
        ElseIf (antiguedad >= 1 And antiguedad < 2) Then
            utilidad = salario * 7 / 100
        ElseIf (antiguedad >= 2 And antiguedad < 5) Then
            utilidad = salario * 10 / 100
        ElseIf (antiguedad >= 5 And antiguedad < 10) Then
            utilidad = salario * 15 / 100
        ElseIf (antiguedad >= 10) Then
            utilidad = salario * 20 / 100
        End If

        txtutilidad.Text = utilidad.ToString()
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        txtsalario.Clear()
        txtutilidad.Clear()
        cboantiguedad.Text = ""
        txtsalario.Focus()
    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        End
    End Sub

    Private Sub cboantiguedad_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboantiguedad.SelectedIndexChanged
       
    End Sub
End Class
