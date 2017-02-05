Imports System.Data.SqlClient
Imports System.Configuration

''' <summary>
''' Database helper class for managing SQL Server connections and transactions.
''' </summary>
Public Class DatabaseHelper
    Private Shared ReadOnly ConnectionString As String = ConfigurationManager.ConnectionStrings("LibraryDB").ConnectionString

    ''' <summary>
    ''' Gets a new SQL connection.
    ''' </summary>
    ''' <returns>SqlConnection object.</returns>
    Public Shared Function GetConnection() As SqlConnection
        Return New SqlConnection(ConnectionString)
    End Function

    ''' <summary>
    ''' Executes a non-query SQL command (INSERT, UPDATE, DELETE).
    ''' </summary>
    ''' <param name="query">SQL query string.</param>
    ''' <param name="parameters">Command parameters.</param>
    ''' <returns>Number of rows affected.</returns>
    Public Shared Function ExecuteNonQuery(query As String, ParamArray parameters As SqlParameter()) As Integer
        Using conn As SqlConnection = GetConnection()
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters)
                End If

                conn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Executes a query and returns a single scalar value.
    ''' </summary>
    ''' <param name="query">SQL query string.</param>
    ''' <param name="parameters">Command parameters.</param>
    ''' <returns>Scalar result value.</returns>
    Public Shared Function ExecuteScalar(query As String, ParamArray parameters As SqlParameter()) As Object
        Using conn As SqlConnection = GetConnection()
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters)
                End If

                conn.Open()
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Executes a query and returns a DataReader.
    ''' </summary>
    ''' <param name="query">SQL query string.</param>
    ''' <param name="parameters">Command parameters.</param>
    ''' <returns>SqlDataReader with results.</returns>
    Public Shared Function ExecuteReader(query As String, ParamArray parameters As SqlParameter()) As SqlDataReader
        Dim conn As SqlConnection = GetConnection()
        Dim cmd As New SqlCommand(query, conn)

        If parameters IsNot Nothing Then
            cmd.Parameters.AddRange(parameters)
        End If

        conn.Open()
        ' CommandBehavior.CloseConnection ensures connection is closed when reader is closed
        Return cmd.ExecuteReader(CommandBehavior.CloseConnection)
    End Function

    ''' <summary>
    ''' Executes a query and returns a DataTable.
    ''' </summary>
    ''' <param name="query">SQL query string.</param>
    ''' <param name="parameters">Command parameters.</param>
    ''' <returns>DataTable with results.</returns>
    Public Shared Function ExecuteQuery(query As String, ParamArray parameters As SqlParameter()) As DataTable
        Using conn As SqlConnection = GetConnection()
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters)
                End If

                Using adapter As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    Return dt
                End Using
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Tests the database connection.
    ''' </summary>
    ''' <returns>True if connection is successful.</returns>
    Public Shared Function TestConnection() As Boolean
        Try
            Using conn As SqlConnection = GetConnection()
                conn.Open()
                Return conn.State = ConnectionState.Open
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Creates a SQL parameter.
    ''' </summary>
    ''' <param name="name">Parameter name.</param>
    ''' <param name="value">Parameter value.</param>
    ''' <returns>SqlParameter object.</returns>
    Public Shared Function CreateParameter(name As String, value As Object) As SqlParameter
        Return New SqlParameter(name, If(value, DBNull.Value))
    End Function

    ''' <summary>
    ''' Begins a new database transaction.
    ''' </summary>
    ''' <returns>SqlTransaction object.</returns>
    Public Shared Function BeginTransaction() As SqlTransaction
        Dim conn As SqlConnection = GetConnection()
        conn.Open()
        Return conn.BeginTransaction()
    End Function
End Class
