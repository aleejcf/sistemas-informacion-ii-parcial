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
        btningresar = New Button()
        btnsalir = New Button()
        SuspendLayout()
        ' 
        ' btningresar
        ' 
        btningresar.BackColor = SystemColors.GradientActiveCaption
        btningresar.Font = New Font("Berlin Sans FB", 13.8F)
        btningresar.Location = New Point(51, 84)
        btningresar.Name = "btningresar"
        btningresar.Size = New Size(159, 84)
        btningresar.TabIndex = 0
        btningresar.Text = "Ingresar Datos"
        btningresar.UseVisualStyleBackColor = False
        ' 
        ' btnsalir
        ' 
        btnsalir.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(128))
        btnsalir.Font = New Font("Berlin Sans FB", 13.8F)
        btnsalir.Location = New Point(255, 84)
        btnsalir.Name = "btnsalir"
        btnsalir.Size = New Size(153, 84)
        btnsalir.TabIndex = 1
        btnsalir.Text = "Salir"
        btnsalir.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.MenuHighlight
        ClientSize = New Size(466, 262)
        Controls.Add(btnsalir)
        Controls.Add(btningresar)
        Font = New Font("Berlin Sans FB", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.None
        Text = "Form1"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btningresar As Button
    Friend WithEvents btnsalir As Button

End Class
