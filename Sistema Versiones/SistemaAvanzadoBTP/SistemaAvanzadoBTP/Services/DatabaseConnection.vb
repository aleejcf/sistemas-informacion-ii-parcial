Imports System.Data
Imports System.Data.SQLite

Public Class DatabaseConnection

    Public Shared Function GetConnection() As SQLiteConnection
        Dim conn As New SQLiteConnection(AppSettings.ConnectionString)
        Return conn
    End Function

    Public Shared Function ExecuteQuery(query As String,
                                        ParamArray parametros() As SQLiteParameter) As DataTable
        Try
            Using conn As SQLiteConnection = GetConnection()
                conn.Open()
                Using cmd As New SQLiteCommand(query, conn)
                    If parametros IsNot Nothing Then cmd.Parameters.AddRange(parametros)
                    Dim adapter As New SQLiteDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    Return dt
                End Using
            End Using
        Catch ex As Exception
            Logger.Error($"ExecuteQuery falló | Query: {query}", ex)
            Throw
        End Try
    End Function

    Public Shared Function ExecuteNonQuery(query As String,
                                           ParamArray parametros() As SQLiteParameter) As Integer
        Try
            Using conn As SQLiteConnection = GetConnection()
                conn.Open()
                Using cmd As New SQLiteCommand(query, conn)
                    If parametros IsNot Nothing Then cmd.Parameters.AddRange(parametros)
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Logger.Error($"ExecuteNonQuery falló | Query: {query}", ex)
            Throw
        End Try
    End Function

    Public Shared Function ExecuteScalar(query As String,
                                         ParamArray parametros() As SQLiteParameter) As Object
        Try
            Using conn As SQLiteConnection = GetConnection()
                conn.Open()
                Using cmd As New SQLiteCommand(query, conn)
                    If parametros IsNot Nothing Then cmd.Parameters.AddRange(parametros)
                    Return cmd.ExecuteScalar()
                End Using
            End Using
        Catch ex As Exception
            Logger.Error($"ExecuteScalar falló | Query: {query}", ex)
            Throw
        End Try
    End Function

    Public Shared Function PuedeConectar() As Boolean
        Try
            If Not System.IO.File.Exists(AppSettings.DbArchivo) Then
                SQLiteConnection.CreateFile(AppSettings.DbArchivo)
            End If

            ' Siempre asegura que la tabla exista (CREATE TABLE IF NOT EXISTS es seguro de repetir)
            CrearTablas()

            Using conn As SQLiteConnection = GetConnection()
                conn.Open()
                Return True
            End Using
        Catch ex As Exception
            Logger.Error("No se pudo conectar a la base de datos", ex)
            Return False
        End Try
    End Function

    Public Shared Sub CrearTablas()
        Dim sql As String =
            "CREATE TABLE IF NOT EXISTS Usuarios (
                UsuarioID INTEGER PRIMARY KEY AUTOINCREMENT,
                NombreCompleto TEXT NOT NULL,
                Email TEXT NOT NULL,
                Usuario TEXT NOT NULL,
                ContrasenaHash TEXT NOT NULL,
                PreguntaSeguridad TEXT,
                RespuestaSeguridad TEXT,
                FechaRegistro DATETIME DEFAULT CURRENT_TIMESTAMP,
                EstaActivo INTEGER DEFAULT 1,
                CodigoRecuperacion TEXT,
                FechaExpiracionCodigoRecuperacion DATETIME
            );"
        ExecuteNonQuery(sql)
    End Sub

End Class