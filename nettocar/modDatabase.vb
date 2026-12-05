Imports System
Imports System.Data
Imports System.Data.OleDb
Imports System.Windows.Forms

Module modDatabase

    Public ConnStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & _
                               Application.StartupPath & "\nettocar.mdb;Persist Security Info=False;"

    Public Function GetDataTable(ByVal sql As String) As DataTable
        Dim dt As New DataTable()
        Dim conn As New OleDbConnection(ConnStr)
        Try
            conn.Open()
            Dim da As New OleDbDataAdapter(sql, conn)
            da.Fill(dt)
        Catch ex As Exception
            MessageBox.Show("Erreur DB: " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
        Return dt
    End Function

    Public Function ExecuteScalar(ByVal sql As String) As Object
        Dim conn As New OleDbConnection(ConnStr)
        Dim result As Object = Nothing
        Try
            conn.Open()
            Dim cmd As New OleDbCommand(sql, conn)
            result = cmd.ExecuteScalar()
        Catch ex As Exception
            MessageBox.Show("Erreur DB: " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
        Return result
    End Function

    Public Sub ExecuteNonQuery(ByVal sql As String, ByVal ParamArray parameters() As OleDbParameter)
        Dim conn As New OleDbConnection(ConnStr)
        Try
            conn.Open()
            Dim cmd As New OleDbCommand(sql, conn)
            If parameters IsNot Nothing Then
                Dim p As OleDbParameter
                For Each p In parameters
                    cmd.Parameters.Add(p)
                Next
            End If
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MessageBox.Show("Erreur DB: " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    Public Function SafeStr(ByVal obj As Object) As String
        If obj Is Nothing OrElse System.Convert.IsDBNull(obj) Then
            Return ""
        End If
        Return obj.ToString()
    End Function

    Public Function SafeInt(ByVal obj As Object) As Integer
        If obj Is Nothing OrElse System.Convert.IsDBNull(obj) Then
            Return 0
        End If
        Return System.Convert.ToInt32(obj)
    End Function

    Public Function GetNextId(ByVal tableName As String, ByVal fieldName As String) As Integer
        Dim v As Object = ExecuteScalar("SELECT MAX([" & fieldName & "]) FROM [" & tableName & "]")
        If v Is Nothing OrElse System.Convert.IsDBNull(v) Then
            Return 1
        End If
        Return System.Convert.ToInt32(v) + 1
    End Function

End Module
