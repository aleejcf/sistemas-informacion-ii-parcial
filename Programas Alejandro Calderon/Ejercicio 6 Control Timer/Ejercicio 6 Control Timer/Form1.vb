Public Class Form1
    Private num As Integer = 0
    Private dx As Integer = 5
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label3.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load



        Label3.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
        Timer1.Enabled = True
        Timer1.Interval = 1000
        Timer2.Interval = 500
    End Sub

    Private Sub btnplay_Click(sender As Object, e As EventArgs) Handles btnplay.Click
        Timer2.Enabled = True
    End Sub

    Private Sub btnstop_Click(sender As Object, e As EventArgs) Handles btnstop.Click
        Timer2.Enabled = False
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        If (num Mod 2 = 0) Then
            Label1.Visible = True
            Label2.Visible = False
        Else
            Label1.Visible = False
            Label2.Visible = True
        End If
        num = num + 1

        ' Animación de Label4: mover horizontalmente y rebotar dentro de GroupBox1
        Label4.Left = Label4.Left + dx
        If Label4.Left + Label4.Width >= GroupBox1.ClientSize.Width Then
            Label4.Left = GroupBox1.ClientSize.Width - Label4.Width
            dx = -Math.Abs(dx)
        ElseIf Label4.Left <= 0 Then
            Label4.Left = 0
            dx = Math.Abs(dx)
        End If
    End Sub

End Class
