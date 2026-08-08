Imports System.Text.RegularExpressions

Public Module Validator

    Public Function EsEmailValido(email As String) As Boolean
        If String.IsNullOrWhiteSpace(email) Then Return False
        Try
            Dim addr As New System.Net.Mail.MailAddress(email)
            Return addr.Address = email.Trim()
        Catch
            Return False
        End Try
    End Function

    Public Class ResultadoContrasena
        Public Property EsValida As Boolean
        Public Property Mensaje As String
        Public Property Fortaleza As FortalezaContrasena
    End Class

    Public Enum FortalezaContrasena
        Debil
        Media
        Fuerte
    End Enum

    Public Function ValidarContrasena(contrasena As String) As ResultadoContrasena
        Dim r As New ResultadoContrasena()
        Dim min As Integer = AppSettings.LongitudMinContrasena
        If String.IsNullOrWhiteSpace(contrasena) Then
            r.EsValida = False
            r.Mensaje = "La contraseña no puede estar vacía"
            r.Fortaleza = FortalezaContrasena.Debil
            Return r
        End If
        If contrasena.Length < min Then
            r.EsValida = False
            r.Mensaje = $"La contraseña debe tener al menos {min} caracteres"
            r.Fortaleza = FortalezaContrasena.Debil
            Return r
        End If
        Dim puntos As Integer = 0
        If contrasena.Length >= 8 Then puntos += 1
        If Regex.IsMatch(contrasena, "[A-Z]") Then puntos += 1
        If Regex.IsMatch(contrasena, "[0-9]") Then puntos += 1
        If Regex.IsMatch(contrasena, "[^a-zA-Z0-9]") Then puntos += 1
        r.EsValida = True
        Select Case puntos
            Case 0, 1
                r.Fortaleza = FortalezaContrasena.Debil
                r.Mensaje = "Contraseña débil — agrega números o símbolos"
            Case 2
                r.Fortaleza = FortalezaContrasena.Media
                r.Mensaje = "Contraseña aceptable"
            Case Else
                r.Fortaleza = FortalezaContrasena.Fuerte
                r.Mensaje = "Contraseña fuerte ✓"
        End Select
        Return r
    End Function

    Public Function EsRequerido(valor As String, Optional nombreCampo As String = "Campo") As Boolean
        Return Not String.IsNullOrWhiteSpace(valor)
    End Function

    Public Function EsNombreUsuarioValido(usuario As String) As Boolean
        If String.IsNullOrWhiteSpace(usuario) Then Return False
        If usuario.Length < 3 OrElse usuario.Length > 30 Then Return False
        Return Regex.IsMatch(usuario, "^[a-zA-Z0-9_.]+$")
    End Function

    Public Function ContrasenasCoinciden(contrasena As String, confirmacion As String) As Boolean
        Return contrasena = confirmacion
    End Function

End Module
