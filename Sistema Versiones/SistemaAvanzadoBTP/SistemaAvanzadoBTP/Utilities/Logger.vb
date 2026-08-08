Imports System.IO

Public Module Logger

    Private ReadOnly _lock As New Object()

    Public Enum Nivel
        INFO
        WARNING
        [ERROR]
    End Enum

    Public Sub Info(mensaje As String)
        Escribir(Nivel.INFO, mensaje, Nothing)
    End Sub

    Public Sub Warning(mensaje As String)
        Escribir(Nivel.WARNING, mensaje, Nothing)
    End Sub

    Public Sub [Error](mensaje As String, Optional ex As Exception = Nothing)
        Escribir(Nivel.ERROR, mensaje, ex)
    End Sub

    Private Sub Escribir(nivel As Nivel, mensaje As String, ex As Exception)
        Dim linea As String = FormatearLinea(nivel, mensaje, ex)
        System.Diagnostics.Debug.WriteLine(linea)
        If AppSettings.LogModo = "archivo" Then
            EscribirAArchivo(linea, ex)
        End If
    End Sub

    Private Function FormatearLinea(nivel As Nivel, mensaje As String, ex As Exception) As String
        Dim ts As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        Dim tag As String = $"[{nivel.ToString().PadRight(7)}]"
        Dim linea As String = $"{ts} {tag} {mensaje}"
        If ex IsNot Nothing Then linea &= $" | {ex.Message}"
        Return linea
    End Function

    Private Sub EscribirAArchivo(linea As String, ex As Exception)
        Try
            SyncLock _lock
                Dim archivo As String = AppSettings.LogArchivo
                Dim carpeta As String = Path.GetDirectoryName(archivo)
                If Not Directory.Exists(carpeta) Then Directory.CreateDirectory(carpeta)
                Using sw As New StreamWriter(archivo, append:=True, encoding:=System.Text.Encoding.UTF8)
                    sw.WriteLine(linea)
                    If ex IsNot Nothing AndAlso ex.StackTrace IsNot Nothing Then
                        sw.WriteLine($"             Stack: {ex.StackTrace.Trim()}")
                        If ex.InnerException IsNot Nothing Then
                            sw.WriteLine($"             Inner: {ex.InnerException.Message}")
                        End If
                    End If
                End Using
            End SyncLock
        Catch
        End Try
    End Sub

End Module
