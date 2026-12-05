Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data.OleDb

Public Class frmProduits
    Inherits Form
    Private dgv As DataGridView
    Private txtSearch As TextBox
    Private lblCount As Label
    Private selectedID As Integer = -1

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Dim pnlToolbar As New Panel()
        pnlToolbar.BackColor = Drawing.Color.FromArgb(240, 240, 240)
        pnlToolbar.Dock = DockStyle.Top : pnlToolbar.Height = 44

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
        txtSearch.Location = New Point(516, 9) : txtSearch.Size = New Size(250, 26)
        txtSearch.Font = New Drawing.Font("Segoe UI", 10)

        pnlToolbar.Controls.Add(btnAjouter) : pnlToolbar.Controls.Add(btnModifier)
        pnlToolbar.Controls.Add(btnSupprimer) : pnlToolbar.Controls.Add(btnActualiser)
        pnlToolbar.Controls.Add(btnMenu) : pnlToolbar.Controls.Add(txtSearch)

        Dim pnlHeader As New Panel()
        pnlHeader.BackColor = Drawing.Color.FromArgb(13, 71, 161)
        pnlHeader.Dock = DockStyle.Top : pnlHeader.Height = 65

        Dim lblTitle As New Label()
        lblTitle.Text = "GESTION DES PRODUITS"
        lblTitle.Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold)
        lblTitle.ForeColor = Drawing.Color.White : lblTitle.AutoSize = True : lblTitle.Location = New Point(310, 8)

        lblCount = New Label()
        lblCount.Text = "Nombre de produits : 0"
        lblCount.Font = New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Italic)
        lblCount.ForeColor = Drawing.Color.FromArgb(200, 220, 255) : lblCount.AutoSize = True : lblCount.Location = New Point(360, 44)

        Dim lblAlerte As New Label()
        lblAlerte.Text = "  Lignes rouges = stock < 5"
        lblAlerte.Font = New Drawing.Font("Segoe UI", 8, Drawing.FontStyle.Italic)
        lblAlerte.ForeColor = Drawing.Color.FromArgb(255, 180, 180)
        lblAlerte.AutoSize = True : lblAlerte.Location = New Point(700, 44)

        pnlHeader.Controls.Add(lblTitle) : pnlHeader.Controls.Add(lblCount) : pnlHeader.Controls.Add(lblAlerte)

        dgv = New DataGridView()
        StyleGrid(dgv) : dgv.Dock = DockStyle.Fill

        Me.Text = "NETTOCAR 1.0 - Produits" : Me.ClientSize = New Size(1000, 600)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Controls.Add(dgv) : Me.Controls.Add(pnlHeader) : Me.Controls.Add(pnlToolbar)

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
        SetupSearchBox(txtSearch) : LoadData("")
    End Sub

    Private Sub LoadData(ByVal filter As String)
        Dim sql As String = "SELECT idproduit, nomproduit, description, quantite FROM produit"
        If filter.Length > 0 Then
            Dim f As String = filter.Replace("'", "''")
            sql &= " WHERE nomproduit LIKE '%" & f & "%' OR description LIKE '%" & f & "%'"
        End If
        sql &= " ORDER BY idproduit"
        Dim dt As DataTable = GetDataTable(sql)
        dgv.DataSource = dt
        lblCount.Text = "Nombre de produits : " & dt.Rows.Count.ToString()
        If dgv.Columns.Count >= 4 Then
            dgv.Columns(0).HeaderText = "ID"
            dgv.Columns(1).HeaderText = "Nom produit"
            dgv.Columns(2).HeaderText = "Description"
            dgv.Columns(3).HeaderText = "Quantite"
            dgv.Columns(0).Width = 45
        End If
        ' Red rows for low stock
        Dim row As DataGridViewRow
        For Each row In dgv.Rows
            Dim cellVal As Object = row.Cells(3).Value
            If cellVal IsNot Nothing AndAlso Not System.Convert.IsDBNull(cellVal) Then
                If System.Convert.ToInt32(cellVal) < 5 Then
                    row.DefaultCellStyle.BackColor = Drawing.Color.FromArgb(255, 205, 210)
                    row.DefaultCellStyle.ForeColor = Drawing.Color.FromArgb(183, 28, 28)
                End If
            End If
        Next
    End Sub

    Private Sub txtSearch_Changed(ByVal sender As Object, ByVal e As EventArgs)
        LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnAjouter_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim dlg As New frmProduitDetail(0)
        If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnModifier_Click(ByVal sender As Object, ByVal e As EventArgs)
        If selectedID < 1 Then MessageBox.Show("Selectionnez un produit.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information) : Return
        Dim dlg As New frmProduitDetail(selectedID)
        If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnSupprimer_Click(ByVal sender As Object, ByVal e As EventArgs)
        If selectedID < 1 Then MessageBox.Show("Selectionnez un produit.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information) : Return
        If MessageBox.Show("Supprimer ce produit ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            ExecuteNonQuery("DELETE FROM produit WHERE idproduit=" & selectedID)
            selectedID = -1 : LoadData(GetSearchText(txtSearch))
        End If
    End Sub

    Private Sub btnActualiser_Click(ByVal sender As Object, ByVal e As EventArgs)
        SetupSearchBox(txtSearch) : LoadData("")
    End Sub

    Private Sub btnMenu_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmMenu() : f.Show() : Me.Close()
    End Sub

    Private Sub dgv_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs)
        If dgv.SelectedRows.Count > 0 Then
            Dim v As Object = dgv.SelectedRows(0).Cells(0).Value
            If v IsNot Nothing AndAlso Not System.Convert.IsDBNull(v) Then
                selectedID = System.Convert.ToInt32(v)
            End If
        End If
    End Sub

    Private Sub dgv_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If selectedID > 0 Then
            Dim dlg As New frmProduitDetail(selectedID)
            If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
        End If
    End Sub
End Class

Public Class frmProduitDetail
    Inherits Form
    Private _id As Integer
    Private txtDesig As TextBox, txtDesc As TextBox, txtQty As TextBox
    Private btnSave As Button, btnCancel As Button

    Public Sub New(ByVal id As Integer)
        _id = id : InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.BackColor = Drawing.Color.White : Me.ClientSize = New Size(430, 225)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog : Me.MaximizeBox = False
        Me.MinimizeBox = False : Me.StartPosition = FormStartPosition.CenterParent

        txtDesig = New TextBox() : txtDesc = New TextBox() : txtQty = New TextBox()
        btnSave = New Button() : btnCancel = New Button()

        Dim lf As New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Bold)
        Dim tf As New Drawing.Font("Segoe UI", 10)

        Dim lbl1 As New Label() : lbl1.Text = "NOM PRODUIT" : lbl1.Font = lf : lbl1.AutoSize = True : lbl1.Location = New Point(20, 26)
        txtDesig.Font = tf : txtDesig.Location = New Point(140, 20) : txtDesig.Size = New Size(260, 28)
        Dim lbl2 As New Label() : lbl2.Text = "DESCRIPTION" : lbl2.Font = lf : lbl2.AutoSize = True : lbl2.Location = New Point(20, 68)
        txtDesc.Font = tf : txtDesc.Location = New Point(140, 62) : txtDesc.Size = New Size(260, 28)
        Dim lbl3 As New Label() : lbl3.Text = "QUANTITE" : lbl3.Font = lf : lbl3.AutoSize = True : lbl3.Location = New Point(20, 110)
        txtQty.Font = tf : txtQty.Location = New Point(140, 104) : txtQty.Size = New Size(260, 28)

        StyleToolBtn(btnSave, Drawing.Color.FromArgb(183, 28, 28))
        btnSave.Text = "Enregistrer" : btnSave.Location = New Point(200, 170) : btnSave.Size = New Size(120, 36)
        StyleToolBtn(btnCancel, Drawing.Color.FromArgb(69, 90, 100))
        btnCancel.Text = "Annuler" : btnCancel.Location = New Point(50, 170) : btnCancel.Size = New Size(110, 36)

        Me.Controls.Add(lbl1) : Me.Controls.Add(txtDesig)
        Me.Controls.Add(lbl2) : Me.Controls.Add(txtDesc)
        Me.Controls.Add(lbl3) : Me.Controls.Add(txtQty)
        Me.Controls.Add(btnSave) : Me.Controls.Add(btnCancel)

        AddHandler Me.Load, AddressOf frmLoad
        AddHandler btnSave.Click, AddressOf btnSave_Click
        AddHandler btnCancel.Click, AddressOf btnCancel_Click
    End Sub

    Private Sub frmLoad(ByVal sender As Object, ByVal e As EventArgs)
        If _id > 0 Then
            Me.Text = "Modifier Produit" : btnSave.Text = "Modifier"
            Dim dt As DataTable = GetDataTable("SELECT * FROM produit WHERE idproduit=" & _id)
            If dt.Rows.Count > 0 Then
                Dim r As DataRow = dt.Rows(0)
                txtDesig.Text = SafeStr(r("nomproduit"))
                txtDesc.Text = SafeStr(r("description"))
                txtQty.Text = SafeStr(r("quantite"))
            End If
        Else
            Me.Text = "Nouveau Produit"
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs)
        If Not NotEmpty(txtDesig.Text) Then
            MessageBox.Show("Nom produit obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return
        End If
        Dim qty As Integer = 0
        Integer.TryParse(txtQty.Text, qty)
        If _id > 0 Then
            ExecuteNonQuery("UPDATE produit SET nomproduit=@d,description=@desc,quantite=@q WHERE idproduit=@id", _
                New OleDbParameter("@d", txtDesig.Text), _
                New OleDbParameter("@desc", txtDesc.Text), _
                New OleDbParameter("@q", qty), _
                New OleDbParameter("@id", _id))
        Else
            Dim pId As New OleDbParameter("@id", OleDbType.Integer)
            pId.Value = GetNextId("produit", "idproduit")
            ExecuteNonQuery("INSERT INTO produit (idproduit,nomproduit,description,quantite) VALUES (@id,@d,@desc,@q)", _
                pId, _
                New OleDbParameter("@d", txtDesig.Text), _
                New OleDbParameter("@desc", txtDesc.Text), _
                New OleDbParameter("@q", qty))
        End If
        MessageBox.Show("Operation reussie !", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.DialogResult = DialogResult.OK : Me.Close()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.DialogResult = DialogResult.Cancel : Me.Close()
    End Sub
End Class
