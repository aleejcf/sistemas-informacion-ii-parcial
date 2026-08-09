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
        btnsalir = New Button()
        btncalcular = New Button()
        btnnuevo = New Button()
        txtnumero = New TextBox()
        Label1 = New Label()
        GroupBox2 = New GroupBox()
        txtdia = New TextBox()
        Label2 = New Label()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(CByte(198), CByte(165), CByte(149))
        GroupBox1.Controls.Add(btnsalir)
        GroupBox1.Controls.Add(btncalcular)
        GroupBox1.Controls.Add(btnnuevo)
        GroupBox1.Controls.Add(txtnumero)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(7, 9)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(532, 153)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Ingresar Datos"
        ' 
        ' btnsalir
        ' 
        btnsalir.Font = New Font("Berlin Sans FB", 13.8F)
        btnsalir.Location = New Point(315, 98)
        btnsalir.Name = "btnsalir"
        btnsalir.Size = New Size(133, 38)
        btnsalir.TabIndex = 4
        btnsalir.Text = "Salir"
        btnsalir.UseVisualStyleBackColor = True
        ' 
        ' btncalcular
        ' 
        btncalcular.Font = New Font("Berlin Sans FB", 13.8F)
        btncalcular.Location = New Point(181, 97)
        btncalcular.Name = "btncalcular"
        btncalcular.Size = New Size(119, 38)
        btncalcular.TabIndex = 3
        btncalcular.Text = "Calcular"
        btncalcular.UseVisualStyleBackColor = True
        ' 
        ' btnnuevo
        ' 
        btnnuevo.Font = New Font("Berlin Sans FB", 13.8F)
        btnnuevo.Location = New Point(45, 96)
        btnnuevo.Name = "btnnuevo"
        btnnuevo.Size = New Size(130, 40)
        btnnuevo.TabIndex = 2
        btnnuevo.Text = "Nuevo"
        btnnuevo.UseVisualStyleBackColor = True
        ' 
        ' txtnumero
        ' 
        txtnumero.Font = New Font("Berlin Sans FB", 13.8F)
        txtnumero.Location = New Point(148, 42)
        txtnumero.Name = "txtnumero"
        txtnumero.Size = New Size(363, 33)
        txtnumero.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Berlin Sans FB", 13.8F)
        Label1.Location = New Point(45, 42)
        Label1.Name = "Label1"
        Label1.Size = New Size(97, 26)
        Label1.TabIndex = 0
        Label1.Text = "Número:"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.FromArgb(CByte(198), CByte(165), CByte(149))
        GroupBox2.Controls.Add(txtdia)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox2.Location = New Point(7, 168)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(532, 118)
        GroupBox2.TabIndex = 1
        GroupBox2.TabStop = False
        GroupBox2.Text = "Día de la Semana"
        ' 
        ' txtdia
        ' 
        txtdia.Font = New Font("Berlin Sans FB", 13.8F)
        txtdia.Location = New Point(148, 61)
        txtdia.Name = "txtdia"
        txtdia.Size = New Size(262, 33)
        txtdia.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Berlin Sans FB", 13.8F)
        Label2.Location = New Point(59, 61)
        Label2.Name = "Label2"
        Label2.Size = New Size(51, 26)
        Label2.TabIndex = 0
        Label2.Text = "Dia:"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(551, 299)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Font = New Font("Berlin Sans FB", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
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
    Friend WithEvents btnsalir As Button
    Friend WithEvents btncalcular As Button
    Friend WithEvents btnnuevo As Button
    Friend WithEvents txtnumero As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtdia As TextBox
    Friend WithEvents Label2 As Label

End Class
