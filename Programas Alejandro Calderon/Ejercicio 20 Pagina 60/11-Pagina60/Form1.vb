Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListBox1.Items.Add("SQL SERVER 2008")
        ListBox1.Items.Add("BASE DE DATOS AVANZADAS")
        ListBox1.Items.Add("ORACLE")
        ListBox1.Items.Add("VISUAL STUDIO 2010")
        ListBox1.Items.Add("OFFICE")
        ListBox1.Items.Add("MACROMEDIA FLASH MX")
        ListBox1.Items.Add("TIMERS")
        ListBox1.Items.Add("TEXTOS DE CUENTOS")
        ListBox1.Items.Add("HOJAS DE CALCULO")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ListBox2.Items.Add(ListBox1.SelectedItem)
        ListBox1.Items.RemoveAt(ListBox1.SelectedIndex)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ListBox1.Items.Add(ListBox2.SelectedItem)
        ListBox2.Items.RemoveAt(ListBox2.SelectedIndex)
    End Sub
End Class
