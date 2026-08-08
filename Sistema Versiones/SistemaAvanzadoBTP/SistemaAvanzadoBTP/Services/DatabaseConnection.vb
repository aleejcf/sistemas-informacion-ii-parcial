Imports System.Data
Imports System.Data.SqlClient

Namespace SistemaAvanzadoBTP.Services
    Public Class DatabaseConnection
        Private Const ConnectionString As String = "Server=ALECALDE\SQLEXPRESS;Database=SistemaAvanzadoBTP;Integrated Security=True;"

        Public Shared Function GetConnection() As SqlConnection
            Return New SqlConnection(ConnectionString)
        End Function

        Public Shared Function ExecuteQuery(query As String) As DataTable
            Using conn As SqlConnection = GetConnection()
                Dim cmd As New SqlCommand(query, conn)
                Dim adapter As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                Return dt
            End Using
        End Function

        Public Shared Sub ExecuteNonQuery(query As String)
            Using conn As SqlConnection = GetConnection()
                conn.Open()
                Dim cmd As New SqlCommand(query, conn)
                cmd.ExecuteNonQuery()
            End Using
        End Sub
    End Class
End Namespace