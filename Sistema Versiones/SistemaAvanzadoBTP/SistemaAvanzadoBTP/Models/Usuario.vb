Imports System

Namespace SistemaAvanzadoBTP.Models
    Public Class Usuario
        Public Property UsuarioID As Integer
        Public Property NombreCompleto As String
        Public Property Email As String
        Public Property NombreUsuario As String
        Public Property ContrasenaHash As String
        Public Property PreguntaSeguridad As String
        Public Property RespuestaSeguridad As String
        Public Property FechaRegistro As DateTime
        Public Property EstaActivo As Boolean
        Public Property CodigoRecuperacion As String
        Public Property FechaExpiracionCodigoRecuperacion As DateTime?
    End Class
End Namespace