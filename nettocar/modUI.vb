Imports System
Imports System.Drawing
Imports System.Windows.Forms

Module modUI

    Private Const PLACEHOLDER As String = "Tapez pour rechercher..."

    Public Sub StyleGrid(ByVal dgv As DataGridView)
        dgv.BackgroundColor = Drawing.Color.White
        dgv.BorderStyle = BorderStyle.None
        dgv.RowHeadersVisible = False
        dgv.AllowUserToAddRows = False
        dgv.ReadOnly = True
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.Font = New Drawing.Font("Segoe UI", 9)
        dgv.GridColor = Drawing.Color.FromArgb(220, 220, 220)
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Drawing.Color.FromArgb(31, 73, 125)
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Drawing.Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Bold)
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersHeight = 36
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Drawing.Color.FromArgb(235, 242, 255)
        dgv.RowsDefaultCellStyle.BackColor = Drawing.Color.White
        dgv.RowsDefaultCellStyle.SelectionBackColor = Drawing.Color.FromArgb(173, 207, 255)
        dgv.RowsDefaultCellStyle.SelectionForeColor = Drawing.Color.Black
        dgv.RowTemplate.Height = 28
    End Sub

    Public Sub StyleToolBtn(ByVal btn As Button, ByVal clr As Drawing.Color)
        btn.BackColor = clr
        btn.ForeColor = Drawing.Color.White
        btn.Font = New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Bold)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Height = 32
        btn.Cursor = Cursors.Hand
    End Sub

    Public Sub SetupSearchBox(ByVal txt As TextBox)
        txt.Text = PLACEHOLDER
        txt.ForeColor = Drawing.Color.Gray
    End Sub

    Public Function GetSearchText(ByVal txt As TextBox) As String
        If txt.Text = PLACEHOLDER OrElse txt.Text = "" Then
            Return ""
        End If
        Return txt.Text.Trim()
    End Function

    Public Function NotEmpty(ByVal s As String) As Boolean
        Return s IsNot Nothing AndAlso s.Trim().Length > 0
    End Function

End Module
