<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TextBoxOtros = New System.Windows.Forms.TextBox()
        Me.CheckBoxOtros = New System.Windows.Forms.CheckBox()
        Me.CheckBoxCPI = New System.Windows.Forms.CheckBox()
        Me.CheckBoxAFP = New System.Windows.Forms.CheckBox()
        Me.ButtonCalcular = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextBoxDescuento = New System.Windows.Forms.TextBox()
        Me.TextBoxNeto = New System.Windows.Forms.TextBox()
        Me.TextBoxSueldoBruto = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(28, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(287, 31)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Ingrese Sueldo Bruto S/."
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.TextBoxOtros)
        Me.GroupBox1.Controls.Add(Me.CheckBoxOtros)
        Me.GroupBox1.Controls.Add(Me.CheckBoxCPI)
        Me.GroupBox1.Controls.Add(Me.CheckBoxAFP)
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(34, 87)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(318, 180)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Descuento"
        '
        'TextBoxOtros
        '
        Me.TextBoxOtros.Location = New System.Drawing.Point(146, 132)
        Me.TextBoxOtros.Name = "TextBoxOtros"
        Me.TextBoxOtros.Size = New System.Drawing.Size(154, 37)
        Me.TextBoxOtros.TabIndex = 3
        '
        'CheckBoxOtros
        '
        Me.CheckBoxOtros.AutoSize = True
        Me.CheckBoxOtros.Location = New System.Drawing.Point(14, 134)
        Me.CheckBoxOtros.Name = "CheckBoxOtros"
        Me.CheckBoxOtros.Size = New System.Drawing.Size(97, 35)
        Me.CheckBoxOtros.TabIndex = 2
        Me.CheckBoxOtros.Text = "Otros"
        Me.CheckBoxOtros.UseVisualStyleBackColor = True
        '
        'CheckBoxCPI
        '
        Me.CheckBoxCPI.AutoSize = True
        Me.CheckBoxCPI.Location = New System.Drawing.Point(14, 86)
        Me.CheckBoxCPI.Name = "CheckBoxCPI"
        Me.CheckBoxCPI.Size = New System.Drawing.Size(160, 35)
        Me.CheckBoxCPI.TabIndex = 1
        Me.CheckBoxCPI.Text = "S/. 15% CPI"
        Me.CheckBoxCPI.UseVisualStyleBackColor = True
        '
        'CheckBoxAFP
        '
        Me.CheckBoxAFP.AutoSize = True
        Me.CheckBoxAFP.Location = New System.Drawing.Point(12, 39)
        Me.CheckBoxAFP.Name = "CheckBoxAFP"
        Me.CheckBoxAFP.Size = New System.Drawing.Size(130, 35)
        Me.CheckBoxAFP.TabIndex = 0
        Me.CheckBoxAFP.Text = "11% AFP"
        Me.CheckBoxAFP.UseVisualStyleBackColor = True
        '
        'ButtonCalcular
        '
        Me.ButtonCalcular.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.ButtonCalcular.Font = New System.Drawing.Font("Berlin Sans FB", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonCalcular.ForeColor = System.Drawing.Color.White
        Me.ButtonCalcular.Location = New System.Drawing.Point(648, 30)
        Me.ButtonCalcular.Name = "ButtonCalcular"
        Me.ButtonCalcular.Size = New System.Drawing.Size(135, 44)
        Me.ButtonCalcular.TabIndex = 3
        Me.ButtonCalcular.Text = "Calcular"
        Me.ButtonCalcular.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Berlin Sans FB", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(439, 128)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(138, 26)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "DESCUENTO"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Berlin Sans FB", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(418, 199)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(159, 26)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "SUELDO NETO"
        '
        'TextBoxDescuento
        '
        Me.TextBoxDescuento.Location = New System.Drawing.Point(583, 126)
        Me.TextBoxDescuento.Name = "TextBoxDescuento"
        Me.TextBoxDescuento.Size = New System.Drawing.Size(152, 37)
        Me.TextBoxDescuento.TabIndex = 6
        '
        'TextBoxNeto
        '
        Me.TextBoxNeto.Location = New System.Drawing.Point(583, 188)
        Me.TextBoxNeto.Name = "TextBoxNeto"
        Me.TextBoxNeto.Size = New System.Drawing.Size(152, 37)
        Me.TextBoxNeto.TabIndex = 7
        '
        'TextBoxSueldoBruto
        '
        Me.TextBoxSueldoBruto.Location = New System.Drawing.Point(344, 32)
        Me.TextBoxSueldoBruto.Name = "TextBoxSueldoBruto"
        Me.TextBoxSueldoBruto.Size = New System.Drawing.Size(263, 37)
        Me.TextBoxSueldoBruto.TabIndex = 8
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(14.0!, 30.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(57, Byte), Integer), CType(CType(188, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(807, 290)
        Me.Controls.Add(Me.TextBoxSueldoBruto)
        Me.Controls.Add(Me.TextBoxNeto)
        Me.Controls.Add(Me.TextBoxDescuento)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ButtonCalcular)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Berlin Sans FB", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.Margin = New System.Windows.Forms.Padding(5)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Text = "Sueldos y Descuentos"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TextBoxOtros As TextBox
    Friend WithEvents CheckBoxOtros As CheckBox
    Friend WithEvents CheckBoxCPI As CheckBox
    Friend WithEvents CheckBoxAFP As CheckBox
    Friend WithEvents ButtonCalcular As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TextBoxDescuento As TextBox
    Friend WithEvents TextBoxNeto As TextBox
    Friend WithEvents TextBoxSueldoBruto As TextBox
End Class
