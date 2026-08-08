Public Class Form1
    Private Sub btningresar_Click(sender As Object, e As EventArgs) Handles btningresar.Click
        Dim nombre As String
        nombre = InputBox("Ingrese Nombre",
                          "Registro de Datos Personales",
                          "Nombre", 100, 0)

        If nombre <> "" Then
            MessageBox.Show("Bienvenido Usuario: " & nombre,
                            "Registro de Datos Personales",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        Dim opcion As DialogResult
        opcion = MessageBox.Show("Realmente desea Salir",
                                 "Salir del Programa",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Question)
        If (opcion = DialogResult.Yes) Then
            Me.Close()
        End If
    End Sub
End Class
