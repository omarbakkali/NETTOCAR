Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data.OleDb

Public Class frmAgences
    Inherits Form

    Private dgv As DataGridView
    Private txtSearch As TextBox
    Private lblCount As Label
    Private selectedID As String = ""

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Dim pnlToolbar As New Panel()
        pnlToolbar.BackColor = Drawing.Color.FromArgb(240, 240, 240)
        pnlToolbar.Dock = DockStyle.Top
        pnlToolbar.Height = 44

        Dim btnAjouter As New Button()
        Dim btnModifier As New Button()
        Dim btnSupprimer As New Button()
        Dim btnActualiser As New Button()
        Dim btnMenu As New Button()
        txtSearch = New TextBox()

        StyleToolBtn(btnAjouter, Drawing.Color.FromArgb(27, 94, 32))
        btnAjouter.Text = "Ajouter" : btnAjouter.Location = New Point(6, 6) : btnAjouter.Width = 100
        StyleToolBtn(btnModifier, Drawing.Color.FromArgb(31, 73, 125))
        btnModifier.Text = "Modifier" : btnModifier.Location = New Point(111, 6) : btnModifier.Width = 100
        StyleToolBtn(btnSupprimer, Drawing.Color.FromArgb(183, 28, 28))
        btnSupprimer.Text = "Supprimer" : btnSupprimer.Location = New Point(216, 6) : btnSupprimer.Width = 100
        StyleToolBtn(btnActualiser, Drawing.Color.FromArgb(69, 90, 100))
        btnActualiser.Text = "Actualiser" : btnActualiser.Location = New Point(321, 6) : btnActualiser.Width = 100
        StyleToolBtn(btnMenu, Drawing.Color.FromArgb(69, 90, 100))
        btnMenu.Text = "Menu" : btnMenu.Location = New Point(426, 6) : btnMenu.Width = 80

        txtSearch.Location = New Point(516, 9)
        txtSearch.Size = New Size(250, 26)
        txtSearch.Font = New Drawing.Font("Segoe UI", 10)

        pnlToolbar.Controls.Add(btnAjouter)
        pnlToolbar.Controls.Add(btnModifier)
        pnlToolbar.Controls.Add(btnSupprimer)
        pnlToolbar.Controls.Add(btnActualiser)
        pnlToolbar.Controls.Add(btnMenu)
        pnlToolbar.Controls.Add(txtSearch)

        Dim pnlHeader As New Panel()
        pnlHeader.BackColor = Drawing.Color.FromArgb(31, 73, 125)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Height = 65

        Dim lblTitle As New Label()
        lblTitle.Text = "GESTION DES AGENCES"
        lblTitle.Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold)
        lblTitle.ForeColor = Drawing.Color.White
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(310, 8)

        lblCount = New Label()
        lblCount.Text = "Nombre d'agences : 0"
        lblCount.Font = New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Italic)
        lblCount.ForeColor = Drawing.Color.FromArgb(200, 220, 255)
        lblCount.AutoSize = True
        lblCount.Location = New Point(360, 44)

        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Controls.Add(lblCount)

        dgv = New DataGridView()
        StyleGrid(dgv)
        dgv.Dock = DockStyle.Fill

        Me.Text = "NETTOCAR 1.0 - Agences"
        Me.ClientSize = New Size(1000, 600)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Controls.Add(dgv)
        Me.Controls.Add(pnlHeader)
        Me.Controls.Add(pnlToolbar)

        AddHandler Me.Load, AddressOf frmLoad
        AddHandler btnAjouter.Click, AddressOf btnAjouter_Click
        AddHandler btnModifier.Click, AddressOf btnModifier_Click
        AddHandler btnSupprimer.Click, AddressOf btnSupprimer_Click
        AddHandler btnActualiser.Click, AddressOf btnActualiser_Click
        AddHandler btnMenu.Click, AddressOf btnMenu_Click
        AddHandler txtSearch.TextChanged, AddressOf txtSearch_Changed
        AddHandler dgv.SelectionChanged, AddressOf dgv_SelectionChanged
        AddHandler dgv.CellDoubleClick, AddressOf dgv_CellDoubleClick
    End Sub

    Private Sub frmLoad(ByVal sender As Object, ByVal e As EventArgs)
        SetupSearchBox(txtSearch)
        LoadData("")
    End Sub

    Private Sub LoadData(ByVal filter As String)
        Dim sql As String = "SELECT idagence, nomagence, adresse, tel, responsable FROM agence"
        If filter.Length > 0 Then
            Dim f As String = filter.Replace("'", "''")
            sql &= " WHERE nomagence LIKE '%" & f & "%' OR adresse LIKE '%" & f & "%' OR responsable LIKE '%" & f & "%'"
        End If
        sql &= " ORDER BY idagence"
        Dim dt As DataTable = GetDataTable(sql)
        dgv.DataSource = dt
        lblCount.Text = "Nombre d'agences : " & dt.Rows.Count.ToString()
        If dgv.Columns.Count >= 5 Then
            dgv.Columns(0).HeaderText = "ID"
            dgv.Columns(1).HeaderText = "Nom agence"
            dgv.Columns(2).HeaderText = "Adresse"
            dgv.Columns(3).HeaderText = "Tel"
            dgv.Columns(4).HeaderText = "Responsable"
            dgv.Columns(0).Width = 50
        End If
    End Sub

    Private Sub txtSearch_Changed(ByVal sender As Object, ByVal e As EventArgs)
        LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnAjouter_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim dlg As New frmAgenceDetail("")
        If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnModifier_Click(ByVal sender As Object, ByVal e As EventArgs)
        If selectedID = "" Then
            MessageBox.Show("Selectionnez une agence.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim dlg As New frmAgenceDetail(selectedID)
        If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnSupprimer_Click(ByVal sender As Object, ByVal e As EventArgs)
        If selectedID = "" Then
            MessageBox.Show("Selectionnez une agence.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If MessageBox.Show("Supprimer cette agence ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            ExecuteNonQuery("DELETE FROM agence WHERE idagence='" & selectedID & "'")
            selectedID = ""
            LoadData(GetSearchText(txtSearch))
        End If
    End Sub

    Private Sub btnActualiser_Click(ByVal sender As Object, ByVal e As EventArgs)
        SetupSearchBox(txtSearch)
        LoadData("")
    End Sub

    Private Sub btnMenu_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmMenu()
        f.Show()
        Me.Close()
    End Sub

    Private Sub dgv_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs)
        If dgv.SelectedRows.Count > 0 Then
            Dim cellVal As Object = dgv.SelectedRows(0).Cells(0).Value
            If cellVal IsNot Nothing AndAlso Not System.Convert.IsDBNull(cellVal) Then
                selectedID = SafeStr(cellVal)
            End If
        End If
    End Sub

    Private Sub dgv_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If selectedID <> "" Then
            Dim dlg As New frmAgenceDetail(selectedID)
            If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
        End If
    End Sub

End Class
