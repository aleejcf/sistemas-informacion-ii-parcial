Imports System.Windows.Forms

Partial Class Form1
    Private Sub btnCalcular_Click(sender As Object, e As EventArgs) Handles btnCalcular.Click
        Const pi As Double = 3.14159
        Dim radio, area As Double

        radio = Val(txtingresar.Text)
        area = pi * radio ^ 2

        txtresultado.Text = area.ToString()
    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        End
    End Sub
End Class
