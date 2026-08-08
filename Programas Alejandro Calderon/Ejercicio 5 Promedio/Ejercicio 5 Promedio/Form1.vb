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
End Class
