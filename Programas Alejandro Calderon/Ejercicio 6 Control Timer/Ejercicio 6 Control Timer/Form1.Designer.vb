<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        GroupBox1 = New GroupBox()
        btnstop = New Button()
        btnplay = New Button()
        Label3 = New Label()
        Label1 = New Label()
        Label2 = New Label()
        Timer1 = New Timer(components)
        Timer2 = New Timer(components)
        Label4 = New Label()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(CByte(149), CByte(77), CByte(164))
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(btnstop)
        GroupBox1.Controls.Add(btnplay)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Location = New Point(16, 17)
        GroupBox1.Margin = New Padding(4)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(4)
        GroupBox1.Size = New Size(1090, 300)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        ' 
        ' btnstop
        ' 
        btnstop.Location = New Point(501, 203)
        btnstop.Margin = New Padding(4)
        btnstop.Name = "btnstop"
        btnstop.Size = New Size(161, 56)
        btnstop.TabIndex = 4
        btnstop.Text = "Stop"
        btnstop.UseVisualStyleBackColor = True
        ' 
        ' btnplay
        ' 
        btnplay.Location = New Point(501, 42)
        btnplay.Margin = New Padding(4)
        btnplay.Name = "btnplay"
        btnplay.Size = New Size(161, 56)
        btnplay.TabIndex = 3
        btnplay.Text = "Play"
        btnplay.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(9, 27)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(0, 21)
        Label3.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Label1.ForeColor = Color.Yellow
        Label1.Location = New Point(97, 94)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(198, 27)
        Label1.TabIndex = 1
        Label1.Text = "PROGRAMACIÓNVB"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(255))
        Label2.Location = New Point(97, 167)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(219, 21)
        Label2.TabIndex = 0
        Label2.Text = "ALEJANDRO CALDERON "
        ' 
        ' Timer1
        ' 
        ' 
        ' Timer2
        ' 
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.ForeColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        Label4.Location = New Point(323, 167)
        Label4.Name = "Label4"
        Label4.Size = New Size(98, 21)
        Label4.TabIndex = 5
        Label4.Text = "(EL TORO)"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1119, 340)
        Controls.Add(GroupBox1)
        Font = New Font("Berlin Sans FB", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(4)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.None
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents btnstop As Button
    Friend WithEvents btnplay As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Timer2 As Timer
    Friend WithEvents Label4 As Label

End Class
