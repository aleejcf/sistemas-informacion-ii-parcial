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
        cboantiguedad = New ComboBox()
        txtsalario = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        btnsalir = New Button()
        btncalcular = New Button()
        btnnuevo = New Button()
        GroupBox2 = New GroupBox()
        txtutilidad = New TextBox()
        Label3 = New Label()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(CByte(64), CByte(225), CByte(153))
        GroupBox1.Controls.Add(cboantiguedad)
        GroupBox1.Controls.Add(txtsalario)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(btnsalir)
        GroupBox1.Controls.Add(btncalcular)
        GroupBox1.Controls.Add(btnnuevo)
        GroupBox1.Location = New Point(15, 12)
        GroupBox1.Margin = New Padding(4, 5, 4, 5)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(4, 5, 4, 5)
        GroupBox1.Size = New Size(511, 262)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Datos Ingresados"
        ' 
        ' cboantiguedad
        ' 
        cboantiguedad.FormattingEnabled = True
        cboantiguedad.Items.AddRange(New Object() {"0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"})
        cboantiguedad.Location = New Point(212, 123)
        cboantiguedad.Margin = New Padding(4, 5, 4, 5)
        cboantiguedad.Name = "cboantiguedad"
        cboantiguedad.Size = New Size(236, 34)
        cboantiguedad.TabIndex = 7
        ' 
        ' txtsalario
        ' 
        txtsalario.Location = New Point(212, 66)
        txtsalario.Margin = New Padding(4, 5, 4, 5)
        txtsalario.Name = "txtsalario"
        txtsalario.Size = New Size(236, 33)
        txtsalario.TabIndex = 6
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(50, 131)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(127, 26)
        Label2.TabIndex = 4
        Label2.Text = "Antiguedad"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(50, 73)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(79, 26)
        Label1.TabIndex = 3
        Label1.Text = "Salario"
        ' 
        ' btnsalir
        ' 
        btnsalir.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        btnsalir.ForeColor = SystemColors.ControlLightLight
        btnsalir.Location = New Point(330, 195)
        btnsalir.Margin = New Padding(4, 5, 4, 5)
        btnsalir.Name = "btnsalir"
        btnsalir.Size = New Size(122, 40)
        btnsalir.TabIndex = 2
        btnsalir.Text = "Salir"
        btnsalir.UseVisualStyleBackColor = False
        ' 
        ' btncalcular
        ' 
        btncalcular.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        btncalcular.ForeColor = SystemColors.ControlLightLight
        btncalcular.Location = New Point(186, 195)
        btncalcular.Margin = New Padding(4, 5, 4, 5)
        btncalcular.Name = "btncalcular"
        btncalcular.Size = New Size(122, 40)
        btncalcular.TabIndex = 1
        btncalcular.Text = "Calcular"
        btncalcular.UseVisualStyleBackColor = False
        ' 
        ' btnnuevo
        ' 
        btnnuevo.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        btnnuevo.ForeColor = SystemColors.ControlLightLight
        btnnuevo.Location = New Point(41, 195)
        btnnuevo.Margin = New Padding(4, 5, 4, 5)
        btnnuevo.Name = "btnnuevo"
        btnnuevo.Size = New Size(122, 40)
        btnnuevo.TabIndex = 0
        btnnuevo.Text = "Nuevo"
        btnnuevo.UseVisualStyleBackColor = False
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.FromArgb(CByte(64), CByte(225), CByte(153))
        GroupBox2.Controls.Add(txtutilidad)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Location = New Point(15, 284)
        GroupBox2.Margin = New Padding(4, 5, 4, 5)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(4, 5, 4, 5)
        GroupBox2.Size = New Size(511, 131)
        GroupBox2.TabIndex = 1
        GroupBox2.TabStop = False
        ' 
        ' txtutilidad
        ' 
        txtutilidad.Location = New Point(152, 62)
        txtutilidad.Margin = New Padding(4, 5, 4, 5)
        txtutilidad.Name = "txtutilidad"
        txtutilidad.Size = New Size(296, 33)
        txtutilidad.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(51, 65)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(89, 26)
        Label3.TabIndex = 0
        Label3.Text = "Utilidad"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(12F, 26F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(551, 441)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(4, 5, 4, 5)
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
    Friend WithEvents cboantiguedad As ComboBox
    Friend WithEvents txtsalario As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnsalir As Button
    Friend WithEvents btncalcular As Button
    Friend WithEvents btnnuevo As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtutilidad As TextBox
    Friend WithEvents Label3 As Label

End Class
