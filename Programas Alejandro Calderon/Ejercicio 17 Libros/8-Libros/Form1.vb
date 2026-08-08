Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button

Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim c, monto As Double
        c = 0
        monto = 0
        If CheckBox1.Checked Then
            c = c + 1
            monto = monto + 80.99
        End If
        If CheckBox2.Checked Then
            c = c + 1
            monto = monto + 75.0
        End If
        If CheckBox3.Checked Then
            c = c + 1
            monto = monto + 65.5
        End If
        If CheckBox4.Checked Then
            c = c + 1
            monto = monto + 150.0
        End If
        If CheckBox5.Checked Then
            c = c + 1
            monto = monto + 180.75
        End If
        TextBox1.Text = c
        TextBox2.Text = monto
    End Sub
End Class