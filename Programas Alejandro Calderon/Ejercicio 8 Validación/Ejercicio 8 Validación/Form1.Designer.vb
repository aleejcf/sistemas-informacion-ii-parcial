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
        btnsalir = New Button()
        btnenviar = New Button()
        btnnuevo = New Button()
        txtdescripcion = New TextBox()
        txtsalario = New TextBox()
        txtedad = New TextBox()
        txtnombre = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        erroricono = New ErrorProvider(components)
        GroupBox1.SuspendLayout()
        CType(erroricono, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        GroupBox1.Controls.Add(btnsalir)
        GroupBox1.Controls.Add(btnenviar)
        GroupBox1.Controls.Add(btnnuevo)
        GroupBox1.Controls.Add(txtdescripcion)
        GroupBox1.Controls.Add(txtsalario)
        GroupBox1.Controls.Add(txtedad)
        GroupBox1.Controls.Add(txtnombre)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(14, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(577, 425)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        ' 
        ' btnsalir
        ' 
        btnsalir.BackColor = Color.Red
        btnsalir.ForeColor = SystemColors.ButtonHighlight
        btnsalir.Location = New Point(485, 14)
        btnsalir.Name = "btnsalir"
        btnsalir.Size = New Size(86, 34)
        btnsalir.TabIndex = 10
        btnsalir.Text = "Salir"
        btnsalir.UseVisualStyleBackColor = False
        ' 
        ' btnenviar
        ' 
        btnenviar.Location = New Point(254, 305)
        btnenviar.Name = "btnenviar"
        btnenviar.Size = New Size(168, 43)
        btnenviar.TabIndex = 9
        btnenviar.Text = "Enviar"
        btnenviar.UseVisualStyleBackColor = True
        ' 
        ' btnnuevo
        ' 
        btnnuevo.Location = New Point(60, 305)
        btnnuevo.Name = "btnnuevo"
        btnnuevo.Size = New Size(166, 43)
        btnnuevo.TabIndex = 8
        btnnuevo.Text = "Nuevo"
        btnnuevo.UseVisualStyleBackColor = True
        ' 
        ' txtdescripcion
        ' 
        txtdescripcion.Location = New Point(155, 183)
        txtdescripcion.Multiline = True
        txtdescripcion.Name = "txtdescripcion"
        txtdescripcion.Size = New Size(267, 83)
        txtdescripcion.TabIndex = 7
        ' 
        ' txtsalario
        ' 
        txtsalario.Location = New Point(154, 132)
        txtsalario.Name = "txtsalario"
        txtsalario.Size = New Size(268, 33)
        txtsalario.TabIndex = 6
        ' 
        ' txtedad
        ' 
        txtedad.Location = New Point(154, 81)
        txtedad.Name = "txtedad"
        txtedad.Size = New Size(268, 33)
        txtedad.TabIndex = 5
        ' 
        ' txtnombre
        ' 
        txtnombre.Location = New Point(154, 33)
        txtnombre.Name = "txtnombre"
        txtnombre.Size = New Size(267, 33)
        txtnombre.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.ForeColor = SystemColors.ButtonHighlight
        Label4.Location = New Point(25, 186)
        Label4.Name = "Label4"
        Label4.Size = New Size(124, 26)
        Label4.TabIndex = 3
        Label4.Text = "Descripción:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(25, 139)
        Label3.Name = "Label3"
        Label3.Size = New Size(84, 26)
        Label3.TabIndex = 2
        Label3.Text = "Salario:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(25, 88)
        Label2.Name = "Label2"
        Label2.Size = New Size(68, 26)
        Label2.TabIndex = 1
        Label2.Text = "Edad:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(25, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(97, 26)
        Label1.TabIndex = 0
        Label1.Text = "Nombre:"
        ' 
        ' erroricono
        ' 
        erroricono.ContainerControl = Me
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(603, 449)
        Controls.Add(GroupBox1)
        Font = New Font("Berlin Sans FB", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.None
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(erroricono, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtsalario As TextBox
    Friend WithEvents txtedad As TextBox
    Friend WithEvents txtnombre As TextBox
    Friend WithEvents btnsalir As Button
    Friend WithEvents btnenviar As Button
    Friend WithEvents btnnuevo As Button
    Friend WithEvents txtdescripcion As TextBox
    Friend WithEvents erroricono As ErrorProvider

End Class
