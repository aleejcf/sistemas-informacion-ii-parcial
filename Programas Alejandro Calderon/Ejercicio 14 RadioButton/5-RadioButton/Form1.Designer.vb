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
        Me.txtSueldo = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rb35 = New System.Windows.Forms.RadioButton()
        Me.rb20 = New System.Windows.Forms.RadioButton()
        Me.rb10 = New System.Windows.Forms.RadioButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtBonificacion = New System.Windows.Forms.TextBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(26, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(138, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Sueldo Bruto"
        '
        'txtSueldo
        '
        Me.txtSueldo.Location = New System.Drawing.Point(209, 25)
        Me.txtSueldo.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSueldo.Name = "txtSueldo"
        Me.txtSueldo.Size = New System.Drawing.Size(201, 33)
        Me.txtSueldo.TabIndex = 1
        Me.txtSueldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rb35)
        Me.GroupBox1.Controls.Add(Me.rb20)
        Me.GroupBox1.Controls.Add(Me.rb10)
        Me.GroupBox1.ForeColor = System.Drawing.Color.Black
        Me.GroupBox1.Location = New System.Drawing.Point(386, 88)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(191, 154)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "BONIFICACIÓN"
        '
        'rb35
        '
        Me.rb35.AutoSize = True
        Me.rb35.Location = New System.Drawing.Point(12, 114)
        Me.rb35.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.rb35.Name = "rb35"
        Me.rb35.Size = New System.Drawing.Size(72, 30)
        Me.rb35.TabIndex = 2
        Me.rb35.TabStop = True
        Me.rb35.Text = "35%"
        Me.rb35.UseVisualStyleBackColor = True
        '
        'rb20
        '
        Me.rb20.AutoSize = True
        Me.rb20.Location = New System.Drawing.Point(12, 72)
        Me.rb20.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.rb20.Name = "rb20"
        Me.rb20.Size = New System.Drawing.Size(75, 30)
        Me.rb20.TabIndex = 1
        Me.rb20.TabStop = True
        Me.rb20.Text = "20%"
        Me.rb20.UseVisualStyleBackColor = True
        '
        'rb10
        '
        Me.rb10.AutoSize = True
        Me.rb10.ForeColor = System.Drawing.Color.Black
        Me.rb10.Location = New System.Drawing.Point(12, 32)
        Me.rb10.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.rb10.Name = "rb10"
        Me.rb10.Size = New System.Drawing.Size(70, 30)
        Me.rb10.TabIndex = 0
        Me.rb10.TabStop = True
        Me.rb10.Text = "10%"
        Me.rb10.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(26, 96)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(132, 26)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Bonificación:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(3, 164)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(194, 26)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Descuento Neto S/."
        '
        'txtBonificacion
        '
        Me.txtBonificacion.Location = New System.Drawing.Point(209, 89)
        Me.txtBonificacion.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtBonificacion.Name = "txtBonificacion"
        Me.txtBonificacion.Size = New System.Drawing.Size(134, 33)
        Me.txtBonificacion.TabIndex = 5
        Me.txtBonificacion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtTotal
        '
        Me.txtTotal.Location = New System.Drawing.Point(209, 165)
        Me.txtTotal.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(134, 33)
        Me.txtTotal.TabIndex = 6
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Button1.ForeColor = System.Drawing.Color.Black
        Me.Button1.Location = New System.Drawing.Point(457, 21)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(99, 33)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "Salir"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(146, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(589, 253)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.txtBonificacion)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtSueldo)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Berlin Sans FB", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Text = "Radio Button"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtSueldo As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rb35 As RadioButton
    Friend WithEvents rb20 As RadioButton
    Friend WithEvents rb10 As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtBonificacion As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents Button1 As Button
End Class
