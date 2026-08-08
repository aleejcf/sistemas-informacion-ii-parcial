Imports System.Security.Cryptography

''' <summary>
''' Genera contraseñas temporales seguras para cuentas creadas por el Gerente.
''' Usa RandomNumberGenerator (criptográficamente seguro) en vez de la clase Random normal.
''' </summary>
Public Class GeneradorContrasena

    Private Const CARACTERES As String = "ABCDEFGHJKMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%"

    ''' <summary>Genera una contraseña temporal de 10 caracteres, segura y fácil de leer (sin 0/O/1/l/I confusos).</summary>
    Public Shared Function Generar(Optional longitud As Integer = 10) As String
        Dim resultado As New System.Text.StringBuilder(longitud)
        Dim bytesAleatorios(longitud - 1) As Byte
        Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
            rng.GetBytes(bytesAleatorios)
        End Using
        For i As Integer = 0 To longitud - 1
            resultado.Append(CARACTERES(bytesAleatorios(i) Mod CARACTERES.Length))
        Next
        Return resultado.ToString()
    End Function

End Class
