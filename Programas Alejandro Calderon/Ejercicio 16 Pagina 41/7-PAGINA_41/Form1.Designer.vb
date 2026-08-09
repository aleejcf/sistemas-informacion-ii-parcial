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
        Me.txtSueldoBruto = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtBonifOtro = New System.Windows.Forms.TextBox()
        Me.rbdBonifOtro = New System.Windows.Forms.RadioButton()
        Me.rbdBonif500 = New System.Windows.Forms.RadioButton()
        Me.rbdBonif8 = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtDescOtro = New System.Windows.Forms.TextBox()
        Me.chkDescOtro = New System.Windows.Forms.CheckBox()
        Me.chkDesc15 = New System.Windows.Forms.CheckBox()
        Me.chkDesc10 = New System.Windows.Forms.CheckBox()
        Me.btnCalcular = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtTotalBonif = New System.Windows.Forms.TextBox()
        Me.txtTotalDesc = New System.Windows.Forms.TextBox()
        Me.txtSueldoNeto = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(35, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(143, 26)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Sueldo Bruto:"
        '
        'txtSueldoBruto
        '
        Me.txtSueldoBruto.Location = New System.Drawing.Point(202, 24)
        Me.txtSueldoBruto.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtSueldoBruto.Name = "txtSueldoBruto"
        Me.txtSueldoBruto.Size = New System.Drawing.Size(169, 33)
        Me.txtSueldoBruto.TabIndex = 3
        Me.txtSueldoBruto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtBonifOtro)
        Me.GroupBox1.Controls.Add(Me.rbdBonifOtro)
        Me.GroupBox1.Controls.Add(Me.rbdBonif500)
        Me.GroupBox1.Controls.Add(Me.rbdBonif8)
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(40, 75)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(210, 135)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Bonificación"
        '
        'txtBonifOtro
        '
        Me.txtBonifOtro.Location = New System.Drawing.Point(92, 105)
        Me.txtBonifOtro.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtBonifOtro.Multiline = True
        Me.txtBonifOtro.Name = "txtBonifOtro"
        Me.txtBonifOtro.Size = New System.Drawing.Size(106, 25)
        Me.txtBonifOtro.TabIndex = 3
        Me.txtBonifOtro.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'rbdBonifOtro
        '
        Me.rbdBonifOtro.AutoSize = True
        Me.rbdBonifOtro.Location = New System.Drawing.Point(10, 100)
        Me.rbdBonifOtro.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.rbdBonifOtro.Name = "rbdBonifOtro"
        Me.rbdBonifOtro.Size = New System.Drawing.Size(78, 30)
        Me.rbdBonifOtro.TabIndex = 2
        Me.rbdBonifOtro.TabStop = True
        Me.rbdBonifOtro.Text = "Otro"
        Me.rbdBonifOtro.UseVisualStyleBackColor = True
        '
        'rbdBonif500
        '
        Me.rbdBonif500.AutoSize = True
        Me.rbdBonif500.Location = New System.Drawing.Point(9, 62)
        Me.rbdBonif500.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.rbdBonif500.Name = "rbdBonif500"
        Me.rbdBonif500.Size = New System.Drawing.Size(101, 30)
        Me.rbdBonif500.TabIndex = 1
        Me.rbdBonif500.TabStop = True
        Me.rbdBonif500.Text = "S/. 500"
        Me.rbdBonif500.UseVisualStyleBackColor = True
        '
        'rbdBonif8
        '
        Me.rbdBonif8.AutoSize = True
        Me.rbdBonif8.Location = New System.Drawing.Point(10, 28)
        Me.rbdBonif8.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.rbdBonif8.Name = "rbdBonif8"
        Me.rbdBonif8.Size = New System.Drawing.Size(61, 30)
        Me.rbdBonif8.TabIndex = 0
        Me.rbdBonif8.TabStop = True
        Me.rbdBonif8.Text = "8%"
        Me.rbdBonif8.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtDescOtro)
        Me.GroupBox2.Controls.Add(Me.chkDescOtro)
        Me.GroupBox2.Controls.Add(Me.chkDesc15)
        Me.GroupBox2.Controls.Add(Me.chkDesc10)
        Me.GroupBox2.ForeColor = System.Drawing.Color.White
        Me.GroupBox2.Location = New System.Drawing.Point(288, 76)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox2.Size = New System.Drawing.Size(196, 134)
        Me.GroupBox2.TabIndex = 5
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Descuento"
        '
        'txtDescOtro
        '
        Me.txtDescOtro.Location = New System.Drawing.Point(86, 100)
        Me.txtDescOtro.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtDescOtro.Multiline = True
        Me.txtDescOtro.Name = "txtDescOtro"
        Me.txtDescOtro.Size = New System.Drawing.Size(106, 27)
        Me.txtDescOtro.TabIndex = 4
        Me.txtDescOtro.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'chkDescOtro
        '
        Me.chkDescOtro.AutoSize = True
        Me.chkDescOtro.Location = New System.Drawing.Point(8, 100)
        Me.chkDescOtro.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.chkDescOtro.Name = "chkDescOtro"
        Me.chkDescOtro.Size = New System.Drawing.Size(79, 30)
        Me.chkDescOtro.TabIndex = 2
        Me.chkDescOtro.Text = "Otro"
        Me.chkDescOtro.UseVisualStyleBackColor = True
        '
        'chkDesc15
        '
        Me.chkDesc15.AutoSize = True
        Me.chkDesc15.Location = New System.Drawing.Point(8, 63)
        Me.chkDesc15.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.chkDesc15.Name = "chkDesc15"
        Me.chkDesc15.Size = New System.Drawing.Size(80, 30)
        Me.chkDesc15.TabIndex = 1
        Me.chkDesc15.Text = "S/. 15"
        Me.chkDesc15.UseVisualStyleBackColor = True
        '
        'chkDesc10
        '
        Me.chkDesc10.AutoSize = True
        Me.chkDesc10.Location = New System.Drawing.Point(8, 28)
        Me.chkDesc10.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.chkDesc10.Name = "chkDesc10"
        Me.chkDesc10.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.chkDesc10.Size = New System.Drawing.Size(71, 30)
        Me.chkDesc10.TabIndex = 0
        Me.chkDesc10.Text = "10%"
        Me.chkDesc10.UseVisualStyleBackColor = True
        '
        'btnCalcular
        '
        Me.btnCalcular.BackColor = System.Drawing.Color.Green
        Me.btnCalcular.ForeColor = System.Drawing.Color.White
        Me.btnCalcular.Location = New System.Drawing.Point(411, 19)
        Me.btnCalcular.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnCalcular.Name = "btnCalcular"
        Me.btnCalcular.Size = New System.Drawing.Size(102, 35)
        Me.btnCalcular.TabIndex = 6
        Me.btnCalcular.Text = "Calcular"
        Me.btnCalcular.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(29, 237)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(183, 26)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Total Bonificación"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(29, 318)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(167, 26)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Total Descuento"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(255, 273)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(131, 26)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Sueldo Neto"
        '
        'txtTotalBonif
        '
        Me.txtTotalBonif.Location = New System.Drawing.Point(48, 266)
        Me.txtTotalBonif.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtTotalBonif.Multiline = True
        Me.txtTotalBonif.Name = "txtTotalBonif"
        Me.txtTotalBonif.Size = New System.Drawing.Size(131, 33)
        Me.txtTotalBonif.TabIndex = 10
        Me.txtTotalBonif.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtTotalDesc
        '
        Me.txtTotalDesc.Location = New System.Drawing.Point(46, 346)
        Me.txtTotalDesc.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtTotalDesc.Name = "txtTotalDesc"
        Me.txtTotalDesc.Size = New System.Drawing.Size(133, 33)
        Me.txtTotalDesc.TabIndex = 11
        Me.txtTotalDesc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtSueldoNeto
        '
        Me.txtSueldoNeto.Location = New System.Drawing.Point(255, 311)
        Me.txtSueldoNeto.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtSueldoNeto.Name = "txtSueldoNeto"
        Me.txtSueldoNeto.Size = New System.Drawing.Size(131, 33)
        Me.txtSueldoNeto.TabIndex = 12
        Me.txtSueldoNeto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(525, 422)
        Me.Controls.Add(Me.txtSueldoNeto)
        Me.Controls.Add(Me.txtTotalDesc)
        Me.Controls.Add(Me.txtTotalBonif)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnCalcular)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.txtSueldoBruto)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Berlin Sans FB", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Text = "Calculo de Sueldo Neto"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtSueldoBruto As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rbdBonifOtro As RadioButton
    Friend WithEvents rbdBonif500 As RadioButton
    Friend WithEvents rbdBonif8 As RadioButton
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtBonifOtro As TextBox
    Friend WithEvents txtDescOtro As TextBox
    Friend WithEvents chkDescOtro As CheckBox
    Friend WithEvents chkDesc15 As CheckBox
    Friend WithEvents chkDesc10 As CheckBox
    Friend WithEvents btnCalcular As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtTotalBonif As TextBox
    Friend WithEvents txtTotalDesc As TextBox
    Friend WithEvents txtSueldoNeto As TextBox
End Class
