Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim C As Integer = 0   ' Contador inicializado a 0

        If CheckBox1.Checked Then
            C = C + 1
        End If

        If CheckBox2.Checked Then
            C = C + 1
        End If

        If CheckBox3.Checked Then
            C = C + 1
        End If

        ' Mostrar el resultado
        MessageBox.Show("Han sido seleccionados " & C.ToString() & " checkbox(es)")
    End Sub
End Class
