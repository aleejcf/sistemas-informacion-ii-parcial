Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class DatabaseConnection

    Public Shared Function GetConnection() As SqlConnection
        Return New SqlConnection(AppSettings.ConnectionString)
    End Function

    Public Shared Function ExecuteQuery(query As String,
                                        ParamArray parametros() As SqlParameter) As DataTable
        Try
            Using conn As SqlConnection = GetConnection()
                conn.Open()
                Using cmd As New SqlCommand(query, conn)
                    If parametros IsNot Nothing Then cmd.Parameters.AddRange(parametros)
                    Dim adapter As New SqlDataAdapter(cmd)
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
                                           ParamArray parametros() As SqlParameter) As Integer
        Try
            Using conn As SqlConnection = GetConnection()
                conn.Open()
                Using cmd As New SqlCommand(query, conn)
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
                                         ParamArray parametros() As SqlParameter) As Object
        Try
            Using conn As SqlConnection = GetConnection()
                conn.Open()
                Using cmd As New SqlCommand(query, conn)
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
            Using conn As SqlConnection = GetConnection()
                conn.Open()
                Return True
            End Using
        Catch ex As Exception
            Logger.Error("No se pudo conectar a la base de datos", ex)
            Return False
        End Try
    End Function

End Class
