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
        chkseleccion = New CheckBox()
        txtcantidad = New TextBox()
        txtprecio = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        GroupBox2 = New GroupBox()
        txtneto = New TextBox()
        txtdescuento = New TextBox()
        txtparcial = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        GroupBox1.Controls.Add(btnsalir)
        GroupBox1.Controls.Add(btncalcular)
        GroupBox1.Controls.Add(btnnuevo)
        GroupBox1.Controls.Add(chkseleccion)
        GroupBox1.Controls.Add(txtcantidad)
        GroupBox1.Controls.Add(txtprecio)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Location = New Point(18, 17)
        GroupBox1.Margin = New Padding(4, 5, 4, 5)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(4, 5, 4, 5)
        GroupBox1.Size = New Size(484, 377)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Datos Ingresados"
        ' 
        ' btnsalir
        ' 
        btnsalir.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btnsalir.ForeColor = SystemColors.ButtonHighlight
        btnsalir.Location = New Point(298, 295)
        btnsalir.Margin = New Padding(4, 5, 4, 5)
        btnsalir.Name = "btnsalir"
        btnsalir.Size = New Size(149, 47)
        btnsalir.TabIndex = 7
        btnsalir.Text = "Salir"
        btnsalir.UseVisualStyleBackColor = False
        ' 
        ' btncalcular
        ' 
        btncalcular.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btncalcular.ForeColor = SystemColors.ButtonHighlight
        btncalcular.Location = New Point(298, 235)
        btncalcular.Margin = New Padding(4, 5, 4, 5)
        btncalcular.Name = "btncalcular"
        btncalcular.Size = New Size(149, 47)
        btncalcular.TabIndex = 6
        btncalcular.Text = "Calcular"
        btncalcular.UseVisualStyleBackColor = False
        ' 
        ' btnnuevo
        ' 
        btnnuevo.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btnnuevo.ForeColor = SystemColors.ButtonHighlight
        btnnuevo.Location = New Point(298, 179)
        btnnuevo.Margin = New Padding(4, 5, 4, 5)
        btnnuevo.Name = "btnnuevo"
        btnnuevo.Size = New Size(149, 47)
        btnnuevo.TabIndex = 5
        btnnuevo.Text = "Nuevo"
        btnnuevo.UseVisualStyleBackColor = False
        ' 
        ' chkseleccion
        ' 
        chkseleccion.AutoSize = True
        chkseleccion.Location = New Point(65, 188)
        chkseleccion.Margin = New Padding(4, 5, 4, 5)
        chkseleccion.Name = "chkseleccion"
        chkseleccion.Size = New Size(207, 30)
        chkseleccion.TabIndex = 4
        chkseleccion.Text = "Aplicar Descuento"
        chkseleccion.UseVisualStyleBackColor = True
        ' 
        ' txtcantidad
        ' 
        txtcantidad.Location = New Point(195, 118)
        txtcantidad.Margin = New Padding(4, 5, 4, 5)
        txtcantidad.Name = "txtcantidad"
        txtcantidad.Size = New Size(252, 33)
        txtcantidad.TabIndex = 3
        ' 
        ' txtprecio
        ' 
        txtprecio.Location = New Point(192, 58)
        txtprecio.Margin = New Padding(4, 5, 4, 5)
        txtprecio.Name = "txtprecio"
        txtprecio.Size = New Size(255, 33)
        txtprecio.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(18, 121)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(108, 26)
        Label2.TabIndex = 1
        Label2.Text = "Cantidad:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(18, 65)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(160, 26)
        Label1.TabIndex = 0
        Label1.Text = "Precio Unitario:"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        GroupBox2.Controls.Add(txtneto)
        GroupBox2.Controls.Add(txtdescuento)
        GroupBox2.Controls.Add(txtparcial)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Location = New Point(18, 414)
        GroupBox2.Margin = New Padding(4, 5, 4, 5)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(4, 5, 4, 5)
        GroupBox2.Size = New Size(484, 245)
        GroupBox2.TabIndex = 1
        GroupBox2.TabStop = False
        GroupBox2.Text = "Total Venta"
        ' 
        ' txtneto
        ' 
        txtneto.Location = New Point(218, 181)
        txtneto.Margin = New Padding(4, 5, 4, 5)
        txtneto.Name = "txtneto"
        txtneto.Size = New Size(229, 33)
        txtneto.TabIndex = 5
        ' 
        ' txtdescuento
        ' 
        txtdescuento.Location = New Point(218, 121)
        txtdescuento.Margin = New Padding(4, 5, 4, 5)
        txtdescuento.Name = "txtdescuento"
        txtdescuento.Size = New Size(229, 33)
        txtdescuento.TabIndex = 4
        ' 
        ' txtparcial
        ' 
        txtparcial.Location = New Point(218, 66)
        txtparcial.Margin = New Padding(4, 5, 4, 5)
        txtparcial.Name = "txtparcial"
        txtparcial.Size = New Size(229, 33)
        txtparcial.TabIndex = 3
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(48, 184)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(130, 26)
        Label5.TabIndex = 2
        Label5.Text = "Precio Neto:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(48, 124)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(116, 26)
        Label4.TabIndex = 1
        Label4.Text = "Descuento:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(48, 67)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(149, 26)
        Label3.TabIndex = 0
        Label3.Text = "Precio Parcial:"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(12F, 26F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(520, 679)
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
    Friend WithEvents btnsalir As Button
    Friend WithEvents btncalcular As Button
    Friend WithEvents btnnuevo As Button
    Friend WithEvents chkseleccion As CheckBox
    Friend WithEvents txtcantidad As TextBox
    Friend WithEvents txtprecio As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtneto As TextBox
    Friend WithEvents txtdescuento As TextBox
    Friend WithEvents txtparcial As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label

End Class
