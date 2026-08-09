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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtAngulo = New System.Windows.Forms.TextBox()
        Me.txtSeno = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtCoseno = New System.Windows.Forms.TextBox()
        Me.txtTangente = New System.Windows.Forms.TextBox()
        Me.btnCalcular = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 25)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(340, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Ángulo en el Sistema Sexagesimal:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(46, 86)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 26)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "SENO:"
        '
        'txtAngulo
        '
        Me.txtAngulo.Location = New System.Drawing.Point(373, 22)
        Me.txtAngulo.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtAngulo.Name = "txtAngulo"
        Me.txtAngulo.Size = New System.Drawing.Size(136, 33)
        Me.txtAngulo.TabIndex = 2
        Me.txtAngulo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtSeno
        '
        Me.txtSeno.Location = New System.Drawing.Point(166, 86)
        Me.txtSeno.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtSeno.Name = "txtSeno"
        Me.txtSeno.Size = New System.Drawing.Size(216, 33)
        Me.txtSeno.TabIndex = 3
        Me.txtSeno.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(33, 137)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(105, 26)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "COSENO:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(22, 187)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(130, 26)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "TANGENTE:"
        '
        'txtCoseno
        '
        Me.txtCoseno.Location = New System.Drawing.Point(165, 134)
        Me.txtCoseno.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtCoseno.Name = "txtCoseno"
        Me.txtCoseno.Size = New System.Drawing.Size(217, 33)
        Me.txtCoseno.TabIndex = 6
        Me.txtCoseno.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtTangente
        '
        Me.txtTangente.Location = New System.Drawing.Point(165, 185)
        Me.txtTangente.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtTangente.Name = "txtTangente"
        Me.txtTangente.Size = New System.Drawing.Size(217, 33)
        Me.txtTangente.TabIndex = 7
        Me.txtTangente.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnCalcular
        '
        Me.btnCalcular.BackColor = System.Drawing.Color.FromArgb(CType(CType(115, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(189, Byte), Integer))
        Me.btnCalcular.Location = New System.Drawing.Point(412, 106)
        Me.btnCalcular.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.btnCalcular.Name = "btnCalcular"
        Me.btnCalcular.Size = New System.Drawing.Size(147, 47)
        Me.btnCalcular.TabIndex = 8
        Me.btnCalcular.Text = "CALCULAR"
        Me.btnCalcular.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(115, Byte), Integer), CType(CType(159, Byte), Integer), CType(CType(189, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(412, 170)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(142, 43)
        Me.Button1.TabIndex = 9
        Me.Button1.Text = "Salir"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 26.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(143, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(579, 256)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnCalcular)
        Me.Controls.Add(Me.txtTangente)
        Me.Controls.Add(Me.txtCoseno)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtSeno)
        Me.Controls.Add(Me.txtAngulo)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Berlin Sans FB", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Text = "Razones Trigonometricas"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtAngulo As TextBox
    Friend WithEvents txtSeno As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtCoseno As TextBox
    Friend WithEvents txtTangente As TextBox
    Friend WithEvents btnCalcular As Button
    Friend WithEvents Button1 As Button
End Class
