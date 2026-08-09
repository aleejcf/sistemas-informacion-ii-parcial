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
        btnCalcular = New Button()
        txtingresar = New TextBox()
        lblradio = New Label()
        GroupBox2 = New GroupBox()
        txtresultado = New TextBox()
        lblArea = New Label()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(CByte(215), CByte(202), CByte(149))
        GroupBox1.Controls.Add(btnsalir)
        GroupBox1.Controls.Add(btnCalcular)
        GroupBox1.Controls.Add(txtingresar)
        GroupBox1.Controls.Add(lblradio)
        GroupBox1.Location = New Point(13, 14)
        GroupBox1.Margin = New Padding(4, 5, 4, 5)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(4, 5, 4, 5)
        GroupBox1.Size = New Size(542, 187)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Área del Circulo"
        ' 
        ' btnsalir
        ' 
        btnsalir.BackColor = Color.Salmon
        btnsalir.Location = New Point(304, 121)
        btnsalir.Margin = New Padding(4, 5, 4, 5)
        btnsalir.Name = "btnsalir"
        btnsalir.Size = New Size(110, 42)
        btnsalir.TabIndex = 3
        btnsalir.Text = "Salir"
        btnsalir.UseVisualStyleBackColor = False
        ' 
        ' btnCalcular
        ' 
        btnCalcular.BackColor = SystemColors.GradientActiveCaption
        btnCalcular.Location = New Point(124, 121)
        btnCalcular.Margin = New Padding(4, 5, 4, 5)
        btnCalcular.Name = "btnCalcular"
        btnCalcular.Size = New Size(110, 42)
        btnCalcular.TabIndex = 2
        btnCalcular.Text = "Calcular"
        btnCalcular.UseVisualStyleBackColor = False
        ' 
        ' txtingresar
        ' 
        txtingresar.Location = New Point(171, 58)
        txtingresar.Margin = New Padding(4, 5, 4, 5)
        txtingresar.Name = "txtingresar"
        txtingresar.Size = New Size(339, 33)
        txtingresar.TabIndex = 1
        ' 
        ' lblradio
        ' 
        lblradio.AutoSize = True
        lblradio.Location = New Point(36, 61)
        lblradio.Margin = New Padding(4, 0, 4, 0)
        lblradio.Name = "lblradio"
        lblradio.Size = New Size(69, 26)
        lblradio.TabIndex = 0
        lblradio.Text = "Radio"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.FromArgb(CByte(215), CByte(202), CByte(149))
        GroupBox2.Controls.Add(txtresultado)
        GroupBox2.Controls.Add(lblArea)
        GroupBox2.Location = New Point(13, 211)
        GroupBox2.Margin = New Padding(4, 5, 4, 5)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(4, 5, 4, 5)
        GroupBox2.Size = New Size(542, 125)
        GroupBox2.TabIndex = 1
        GroupBox2.TabStop = False
        ' 
        ' txtresultado
        ' 
        txtresultado.Location = New Point(111, 58)
        txtresultado.Margin = New Padding(4, 5, 4, 5)
        txtresultado.Name = "txtresultado"
        txtresultado.Size = New Size(293, 33)
        txtresultado.TabIndex = 1
        ' 
        ' lblArea
        ' 
        lblArea.AutoSize = True
        lblArea.Location = New Point(26, 58)
        lblArea.Margin = New Padding(4, 0, 4, 0)
        lblArea.Name = "lblArea"
        lblArea.Size = New Size(59, 26)
        lblArea.TabIndex = 0
        lblArea.Text = "Área"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(12.0F, 26.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(578, 357)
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
    Friend WithEvents btnCalcular As Button
    Friend WithEvents txtingresar As TextBox
    Friend WithEvents lblradio As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtresultado As TextBox
    Friend WithEvents lblArea As Label
    Friend WithEvents btnsalir As Button

End Class

