Public Class Form1

    ' Botón Calcular
    Private Sub ButtonCalcular_Click(sender As Object, e As EventArgs) Handles ButtonCalcular.Click
        Dim sueldoBruto, descuento As Double
        descuento = 0
        sueldoBruto = CDbl(TextBoxSueldoBruto.Text)

        If CheckBoxAFP.Checked Then
            descuento = descuento + sueldoBruto * 0.11
        End If
        If CheckBoxCPI.Checked Then
            descuento = descuento + 15
        End If
        If CheckBoxOtros.Checked Then
            descuento = descuento + CDbl(TextBoxOtros.Text)
        End If

        TextBoxDescuento.Text = descuento
        TextBoxNeto.Text = CStr(sueldoBruto - descuento)
    End Sub

    ' Al marcar/desmarcar "otros", se habilita/deshabilita el TextBox de otros
    Private Sub CheckBoxOtros_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxOtros.CheckedChanged
        TextBoxOtros.Enabled = CheckBoxOtros.Checked
    End Sub

    ' Al cargar el formulario, deshabilitar el cuadro de "otros"
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBoxOtros.Enabled = False
        ' Asegurar que el sueldo bruto se pueda escribir
        TextBoxSueldoBruto.Enabled = True
        TextBoxSueldoBruto.ReadOnly = False
    End Sub

    ' Opcional: limpiar el texto de "otros" cuando se deshabilita (evita valores antiguos)
    Private Sub TextBoxOtros_EnabledChanged(sender As Object, e As EventArgs) Handles TextBoxOtros.EnabledChanged
        If Not TextBoxOtros.Enabled Then
            TextBoxOtros.Clear()
        End If
    End Sub

    ' (Opcional) Para evitar errores si el usuario escribe letras, agrega esta validación simple
    ' Si quieres mantener exactamente tu código original, puedes borrar estos dos eventos.
    Private Sub TextBoxSueldoBruto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBoxSueldoBruto.KeyPress
        ' Permitir solo números, punto y retroceso
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso Asc(e.KeyChar) <> 8 Then
            e.Handled = True
        End If
        ' Evitar dos puntos
        If e.KeyChar = "."c AndAlso TextBoxSueldoBruto.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    Private Sub TextBoxOtros_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBoxOtros.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso Asc(e.KeyChar) <> 8 Then
            e.Handled = True
        End If
        If e.KeyChar = "."c AndAlso TextBoxOtros.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub
End Class