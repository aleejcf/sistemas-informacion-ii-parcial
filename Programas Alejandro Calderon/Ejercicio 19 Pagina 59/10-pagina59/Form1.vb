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
End Class
