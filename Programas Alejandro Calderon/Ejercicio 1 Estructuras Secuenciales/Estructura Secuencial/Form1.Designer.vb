<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class OperadoresAritmeticos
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
        btnsalir = New Button()
        btncalcular = New Button()
        btnlimpiar = New Button()
        txtnum2 = New TextBox()
        txtnum1 = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        GroupBox2 = New GroupBox()
        txtraiz = New TextBox()
        txtpot = New TextBox()
        txtdiv = New TextBox()
        txtmul = New TextBox()
        txtresta = New TextBox()
        txtsuma = New TextBox()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Thistle
        GroupBox1.Controls.Add(btnsalir)
        GroupBox1.Controls.Add(btncalcular)
        GroupBox1.Controls.Add(btnlimpiar)
        GroupBox1.Controls.Add(txtnum2)
        GroupBox1.Controls.Add(txtnum1)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(12, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(765, 208)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Calcular"
        ' 
        ' btneliminar
        ' 
        btnsalir.BackColor = Color.Red
        btnsalir.ForeColor = SystemColors.ButtonFace
        btnsalir.Location = New Point(412, 144)
        btnsalir.Name = "btnsalir"
        btnsalir.Size = New Size(125, 50)
        btnsalir.TabIndex = 6
        btnsalir.Text = "Salir"
        btnsalir.UseVisualStyleBackColor = False
        ' 
        ' btncalcular
        ' 
        btncalcular.BackColor = Color.Yellow
        btncalcular.ForeColor = SystemColors.ControlText
        btncalcular.Location = New Point(412, 88)
        btncalcular.Name = "btncalcular"
        btncalcular.Size = New Size(125, 50)
        btncalcular.TabIndex = 5
        btncalcular.Text = "Calcular"
        btncalcular.UseVisualStyleBackColor = False
        ' 
        ' btnnuevo
        ' 
        btnlimpiar.BackColor = Color.Lime
        btnlimpiar.ForeColor = SystemColors.ControlText
        btnlimpiar.Location = New Point(412, 32)
        btnlimpiar.Name = "btnlimpiar"
        btnlimpiar.Size = New Size(125, 50)
        btnlimpiar.TabIndex = 4
        btnlimpiar.Text = "Nuevo"
        btnlimpiar.UseVisualStyleBackColor = False
        ' 
        ' txtnum2
        ' 
        txtnum2.Location = New Point(186, 117)
        txtnum2.Name = "txtnum2"
        txtnum2.Size = New Size(132, 33)
        txtnum2.TabIndex = 3
        ' 
        ' txtnum1
        ' 
        txtnum1.Location = New Point(186, 61)
        txtnum1.Name = "txtnum1"
        txtnum1.Size = New Size(133, 33)
        txtnum1.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(38, 124)
        Label2.Name = "Label2"
        Label2.Size = New Size(114, 26)
        Label2.TabIndex = 1
        Label2.Text = "Numero 2:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(39, 61)
        Label1.Name = "Label1"
        Label1.Size = New Size(109, 26)
        Label1.TabIndex = 0
        Label1.Text = "Numero 1:"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.Thistle
        GroupBox2.Controls.Add(txtraiz)
        GroupBox2.Controls.Add(txtpot)
        GroupBox2.Controls.Add(txtdiv)
        GroupBox2.Controls.Add(txtmul)
        GroupBox2.Controls.Add(txtresta)
        GroupBox2.Controls.Add(txtsuma)
        GroupBox2.Controls.Add(Label8)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox2.Location = New Point(12, 226)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(765, 183)
        GroupBox2.TabIndex = 1
        GroupBox2.TabStop = False
        ' 
        ' txtraiz
        ' 
        txtraiz.Location = New Point(575, 120)
        txtraiz.Name = "txtraiz"
        txtraiz.Size = New Size(114, 33)
        txtraiz.TabIndex = 11
        ' 
        ' txtpot
        ' 
        txtpot.Location = New Point(575, 78)
        txtpot.Name = "txtpot"
        txtpot.Size = New Size(114, 33)
        txtpot.TabIndex = 10
        ' 
        ' txtdiv
        ' 
        txtdiv.Location = New Point(575, 39)
        txtdiv.Name = "txtdiv"
        txtdiv.Size = New Size(114, 33)
        txtdiv.TabIndex = 9
        ' 
        ' txtmul
        ' 
        txtmul.Location = New Point(216, 113)
        txtmul.Name = "txtmul"
        txtmul.Size = New Size(114, 33)
        txtmul.TabIndex = 8
        ' 
        ' txtresta
        ' 
        txtresta.Location = New Point(216, 74)
        txtresta.Name = "txtresta"
        txtresta.Size = New Size(114, 33)
        txtresta.TabIndex = 7
        ' 
        ' txtsuma
        ' 
        txtsuma.Location = New Point(216, 35)
        txtsuma.Name = "txtsuma"
        txtsuma.Size = New Size(114, 33)
        txtsuma.TabIndex = 6
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(450, 120)
        Label8.Name = "Label8"
        Label8.Size = New Size(59, 26)
        Label8.TabIndex = 5
        Label8.Text = "Raíz:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(450, 81)
        Label7.Name = "Label7"
        Label7.Size = New Size(101, 26)
        Label7.TabIndex = 4
        Label7.Text = "Potencia:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(450, 42)
        Label6.Name = "Label6"
        Label6.Size = New Size(92, 26)
        Label6.TabIndex = 3
        Label6.Text = "División:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(42, 120)
        Label5.Name = "Label5"
        Label5.Size = New Size(148, 26)
        Label5.TabIndex = 2
        Label5.Text = "Multiplicación:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(42, 81)
        Label4.Name = "Label4"
        Label4.Size = New Size(70, 26)
        Label4.TabIndex = 1
        Label4.Text = "Resta:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(42, 39)
        Label3.Name = "Label3"
        Label3.Size = New Size(73, 26)
        Label3.TabIndex = 0
        Label3.Text = "Suma:"
        ' 
        ' OperadoresAritmeticos
        ' 
        AutoScaleDimensions = New SizeF(8F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(789, 426)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Font = New Font("Berlin Sans FB", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Name = "OperadoresAritmeticos"
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.None
        Text = "Operadores Aritmeticos"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtnum2 As TextBox
    Friend WithEvents txtnum1 As TextBox
    Friend WithEvents btnlimpiar As Button
    Friend WithEvents btnsalir As Button
    Friend WithEvents btncalcular As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtdiv As TextBox
    Friend WithEvents txtmul As TextBox
    Friend WithEvents txtresta As TextBox
    Friend WithEvents txtsuma As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtraiz As TextBox
    Friend WithEvents txtpot As TextBox

End Class
