Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Al iniciar, deshabilitar los campos "Otro"
        txtBonifOtro.Enabled = False
        txtDescOtro.Enabled = False
        LimpiarCampos()
    End Sub

    ' Habilitar/Deshabilitar el campo de bonificación "Otro"
    Private Sub rbdBonifOtro_CheckedChanged(sender As Object, e As EventArgs) Handles rbdBonifOtro.CheckedChanged
        txtBonifOtro.Enabled = rbdBonifOtro.Checked
        If Not rbdBonifOtro.Checked Then txtBonifOtro.Clear()
    End Sub

    ' Habilitar/Deshabilitar el campo de descuento "Otro"
    Private Sub chkDescOtro_CheckedChanged(sender As Object, e As EventArgs) Handles chkDescOtro.CheckedChanged
        txtDescOtro.Enabled = chkDescOtro.Checked
        If Not chkDescOtro.Checked Then txtDescOtro.Clear()
    End Sub

    ' Botón Calcular
    Private Sub btnCalcular_Click(sender As Object, e As EventArgs) Handles btnCalcular.Click
        Dim sueldoBruto As Double
        Dim bonificacion As Double = 0
        Dim descuento As Double = 0

        ' Validar sueldo bruto
        If Not Double.TryParse(txtSueldoBruto.Text, sueldoBruto) Then
            MessageBox.Show("Ingrese un sueldo bruto válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSueldoBruto.Focus()
            Return
        End If

        ' ---- BONIFICACIÓN ----
        If rbdBonif8.Checked Then
            bonificacion = sueldoBruto * 0.08
        ElseIf rbdBonif500.Checked Then
            bonificacion = 500
        ElseIf rbdBonifOtro.Checked Then
            If Not Double.TryParse(txtBonifOtro.Text, bonificacion) Then
                MessageBox.Show("Ingrese un monto válido para la bonificación 'Otro'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtBonifOtro.Focus()
                Return
            End If
        End If

        ' ---- DESCUENTO ----
        If chkDesc10.Checked Then
            descuento += sueldoBruto * 0.1
        End If
        If chkDesc15.Checked Then
            descuento += 15
        End If
        If chkDescOtro.Checked Then
            Dim otroDesc As Double
            If Not Double.TryParse(txtDescOtro.Text, otroDesc) Then
                MessageBox.Show("Ingrese un monto válido para el descuento 'Otro'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDescOtro.Focus()
                Return
            End If
            descuento += otroDesc
        End If

        ' ---- RESULTADOS ----
        txtTotalBonif.Text = bonificacion.ToString("N2")
        txtTotalDesc.Text = descuento.ToString("N2")
        txtSueldoNeto.Text = (sueldoBruto + bonificacion - descuento).ToString("N2")
    End Sub

    ' Limpiar todos los campos (puedes llamarlo desde un botón "Nuevo" si lo agregas)
    Private Sub LimpiarCampos()
        txtSueldoBruto.Clear()
        txtBonifOtro.Clear()
        txtDescOtro.Clear()
        txtTotalBonif.Clear()
        txtTotalDesc.Clear()
        txtSueldoNeto.Clear()
        rbdBonif8.Checked = False
        rbdBonif500.Checked = False
        rbdBonifOtro.Checked = False
        chkDesc10.Checked = False
        chkDesc15.Checked = False
        chkDescOtro.Checked = False
        txtBonifOtro.Enabled = False
        txtDescOtro.Enabled = False
    End Sub

    ' Opcional: Permitir solo números y punto decimal en los TextBox de entrada
    Private Sub txtSueldoBruto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSueldoBruto.KeyPress
        SoloNumerosYPunto(e, txtSueldoBruto)
    End Sub
    Private Sub txtBonifOtro_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBonifOtro.KeyPress
        SoloNumerosYPunto(e, txtBonifOtro)
    End Sub
    Private Sub txtDescOtro_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDescOtro.KeyPress
        SoloNumerosYPunto(e, txtDescOtro)
    End Sub
    Private Sub SoloNumerosYPunto(e As KeyPressEventArgs, txt As TextBox)
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso Asc(e.KeyChar) <> 8 Then
            e.Handled = True
        End If
        If e.KeyChar = "."c AndAlso txt.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    ' Sin barra de título no hay de dónde agarrar la ventana con el mouse,
    ' así que se puede mover haciendo clic y arrastrando sobre el fondo.
    Private arrastrando As Boolean = False
    Private puntoInicialCursor As Point
    Private puntoInicialForma As Point

    Private Sub Form1_MouseDown(sender As Object, e As MouseEventArgs) Handles Me.MouseDown
        arrastrando = True
        puntoInicialCursor = Cursor.Position
        puntoInicialForma = Me.Location
    End Sub

    Private Sub Form1_MouseMove(sender As Object, e As MouseEventArgs) Handles Me.MouseMove
        If arrastrando Then
            Dim dx = Cursor.Position.X - puntoInicialCursor.X
            Dim dy = Cursor.Position.Y - puntoInicialCursor.Y
            Me.Location = New Point(puntoInicialForma.X + dx, puntoInicialForma.Y + dy)
        End If
    End Sub

    Private Sub Form1_MouseUp(sender As Object, e As MouseEventArgs) Handles Me.MouseUp
        arrastrando = False
    End Sub

    ' Sin barra de título tampoco hay botón de cierre de Windows; este
    ' ejercicio no traía su propio botón "Salir", así que se agrega uno
    ' flotante arriba a la derecha.
    Private WithEvents btnSalirFlotante As New Button

    Private Sub AgregarBotonSalir(sender As Object, e As EventArgs) Handles MyBase.Load
        btnSalirFlotante.Text = "X"
        btnSalirFlotante.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnSalirFlotante.Size = New Size(28, 24)
        btnSalirFlotante.Location = New Point(Me.ClientSize.Width - 34, 6)
        btnSalirFlotante.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSalirFlotante.FlatStyle = FlatStyle.Flat
        btnSalirFlotante.BackColor = Color.FromArgb(240, 240, 240)
        btnSalirFlotante.TabStop = False
        Me.Controls.Add(btnSalirFlotante)
        btnSalirFlotante.BringToFront()
    End Sub

    Private Sub btnSalirFlotante_Click(sender As Object, e As EventArgs) Handles btnSalirFlotante.Click
        Me.Close()
    End Sub
End Class
