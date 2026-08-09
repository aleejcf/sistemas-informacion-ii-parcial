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
        GroupBox1 = New GroupBox()
        txtnotaC = New TextBox()
        txtnotaB = New TextBox()
        txtnotaA = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        btnsalir = New Button()
        btncalcular = New Button()
        btnnuevo = New Button()
        GroupBox2 = New GroupBox()
        Label5 = New Label()
        Label4 = New Label()
        txtsituacion = New TextBox()
        txtpromedio = New TextBox()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(CByte(225), CByte(204), CByte(106))
        GroupBox1.Controls.Add(txtnotaC)
        GroupBox1.Controls.Add(txtnotaB)
        GroupBox1.Controls.Add(txtnotaA)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(btnsalir)
        GroupBox1.Controls.Add(btncalcular)
        GroupBox1.Controls.Add(btnnuevo)
        GroupBox1.Location = New Point(6, 10)
        GroupBox1.Margin = New Padding(6)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(6)
        GroupBox1.Size = New Size(467, 315)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Datos Ingresados"
        ' 
        ' txtnotaC
        ' 
        txtnotaC.Location = New Point(227, 171)
        txtnotaC.Margin = New Padding(6)
        txtnotaC.Name = "txtnotaC"
        txtnotaC.Size = New Size(208, 28)
        txtnotaC.TabIndex = 8
        ' 
        ' txtnotaB
        ' 
        txtnotaB.Location = New Point(227, 109)
        txtnotaB.Margin = New Padding(6)
        txtnotaB.Name = "txtnotaB"
        txtnotaB.Size = New Size(208, 28)
        txtnotaB.TabIndex = 7
        ' 
        ' txtnotaA
        ' 
        txtnotaA.Location = New Point(227, 49)
        txtnotaA.Margin = New Padding(6)
        txtnotaA.Name = "txtnotaA"
        txtnotaA.Size = New Size(208, 28)
        txtnotaA.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(31, 171)
        Label3.Margin = New Padding(6, 0, 6, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(165, 21)
        Label3.TabIndex = 5
        Label3.Text = "Nota C (2 Créditos)"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(31, 109)
        Label2.Margin = New Padding(6, 0, 6, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(167, 21)
        Label2.TabIndex = 4
        Label2.Text = "Nota B (4 Créditos)"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(31, 45)
        Label1.Margin = New Padding(6, 0, 6, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(167, 21)
        Label1.TabIndex = 3
        Label1.Text = "Nota A (3 Créditos)"
        ' 
        ' btnsalir
        ' 
        btnsalir.BackColor = Color.FromArgb(CByte(220), CByte(185), CByte(112))
        btnsalir.Location = New Point(298, 235)
        btnsalir.Margin = New Padding(6)
        btnsalir.Name = "btnsalir"
        btnsalir.Size = New Size(98, 46)
        btnsalir.TabIndex = 2
        btnsalir.Text = "Salir"
        btnsalir.UseVisualStyleBackColor = False
        ' 
        ' btncalcular
        ' 
        btncalcular.BackColor = Color.FromArgb(CByte(220), CByte(185), CByte(112))
        btncalcular.Location = New Point(175, 235)
        btncalcular.Margin = New Padding(6)
        btncalcular.Name = "btncalcular"
        btncalcular.Size = New Size(98, 46)
        btncalcular.TabIndex = 1
        btncalcular.Text = "Calcular"
        btncalcular.UseVisualStyleBackColor = False
        ' 
        ' btnnuevo
        ' 
        btnnuevo.BackColor = Color.FromArgb(CByte(220), CByte(185), CByte(112))
        btnnuevo.Location = New Point(53, 235)
        btnnuevo.Margin = New Padding(6)
        btnnuevo.Name = "btnnuevo"
        btnnuevo.Size = New Size(98, 46)
        btnnuevo.TabIndex = 0
        btnnuevo.Text = "Nuevo"
        btnnuevo.UseVisualStyleBackColor = False
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.FromArgb(CByte(225), CByte(204), CByte(106))
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(txtsituacion)
        GroupBox2.Controls.Add(txtpromedio)
        GroupBox2.Location = New Point(6, 337)
        GroupBox2.Margin = New Padding(6)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(6)
        GroupBox2.Size = New Size(467, 153)
        GroupBox2.TabIndex = 1
        GroupBox2.TabStop = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(93, 100)
        Label5.Margin = New Padding(6, 0, 6, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(83, 21)
        Label5.TabIndex = 3
        Label5.Text = "Situación"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(93, 36)
        Label4.Margin = New Padding(6, 0, 6, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(88, 21)
        Label4.TabIndex = 2
        Label4.Text = "Promedio"
        ' 
        ' txtsituacion
        ' 
        txtsituacion.Location = New Point(227, 100)
        txtsituacion.Margin = New Padding(6)
        txtsituacion.Name = "txtsituacion"
        txtsituacion.Size = New Size(129, 28)
        txtsituacion.TabIndex = 1
        ' 
        ' txtpromedio
        ' 
        txtpromedio.Location = New Point(227, 33)
        txtpromedio.Margin = New Padding(6)
        txtpromedio.Name = "txtpromedio"
        txtpromedio.Size = New Size(129, 28)
        txtpromedio.TabIndex = 0
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(483, 503)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Font = New Font("Berlin Sans FB", 14F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(6)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.None
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtnotaC As TextBox
    Friend WithEvents txtnotaB As TextBox
    Friend WithEvents txtnotaA As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnsalir As Button
    Friend WithEvents btncalcular As Button
    Friend WithEvents btnnuevo As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtsituacion As TextBox
    Friend WithEvents txtpromedio As TextBox

End Class
