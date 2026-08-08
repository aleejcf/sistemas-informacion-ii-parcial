Public Class Form1

    ' Botón AGREGAR (Button1)
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Not String.IsNullOrWhiteSpace(TextBox1.Text) Then
            ListBox1.Items.Add(TextBox1.Text)
            TextBox1.Clear()
            TextBox1.Focus()
        Else
            MessageBox.Show("Escribe algo en el TextBox antes de agregar.", "Aviso")
        End If
    End Sub

    ' Botón CONTAR (Button2)
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TextBox2.Text = ListBox1.Items.Count.ToString()
    End Sub

    ' Evento al seleccionar un elemento en el ListBox
    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged
        If ListBox1.SelectedIndex >= 0 Then
            TextBox3.Text = ListBox1.SelectedItem.ToString()
            TextBox4.Text = (ListBox1.SelectedIndex + 1).ToString()
        Else
            TextBox3.Clear()
            TextBox4.Clear()
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        End
    End Sub
End Class