Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data.OleDb

Public Class frmSorties
    Inherits Form

    Private dgv As DataGridView
    Private txtSearch As TextBox
    Private lblBadge As Label
    Private lblStatus As Label
    Private selectedID As String = ""

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        ' ── Toolbar ──────────────────────────────────────────────────
        Dim pnlToolbar As New Panel()
        pnlToolbar.BackColor = Drawing.Color.FromArgb(240, 240, 240)
        pnlToolbar.Dock = DockStyle.Top
        pnlToolbar.Height = 44

        Dim btnAjouter As New Button()
        Dim btnSupprimer As New Button()
        Dim btnImprimer As New Button()
        Dim btnRechercher As New Button()
        Dim btnActualiser As New Button()
        Dim btnProduits As New Button()
        Dim btnQuitter As New Button()
        txtSearch = New TextBox()

        StyleToolBtn(btnAjouter, Drawing.Color.FromArgb(31, 73, 125))
        btnAjouter.Text = "Ajouter" : btnAjouter.Location = New Point(6, 6) : btnAjouter.Width = 90

        StyleToolBtn(btnSupprimer, Drawing.Color.FromArgb(183, 28, 28))
        btnSupprimer.Text = "Supprimer" : btnSupprimer.Location = New Point(101, 6) : btnSupprimer.Width = 90

        StyleToolBtn(btnImprimer, Drawing.Color.FromArgb(69, 90, 100))
        btnImprimer.Text = "Imprimer" : btnImprimer.Location = New Point(196, 6) : btnImprimer.Width = 90

        StyleToolBtn(btnRechercher, Drawing.Color.FromArgb(69, 90, 100))
        btnRechercher.Text = "Rechercher" : btnRechercher.Location = New Point(291, 6) : btnRechercher.Width = 100

        StyleToolBtn(btnActualiser, Drawing.Color.FromArgb(69, 90, 100))
        btnActualiser.Text = "Actualiser" : btnActualiser.Location = New Point(396, 6) : btnActualiser.Width = 90

        StyleToolBtn(btnProduits, Drawing.Color.FromArgb(13, 71, 161))
        btnProduits.Text = "Les produits" : btnProduits.Location = New Point(491, 6) : btnProduits.Width = 100

        StyleToolBtn(btnQuitter, Drawing.Color.FromArgb(183, 28, 28))
        btnQuitter.Text = "Quitter" : btnQuitter.Location = New Point(596, 6) : btnQuitter.Width = 80

        txtSearch.Location = New Point(690, 9)
        txtSearch.Size = New Size(220, 26)
        txtSearch.Font = New Drawing.Font("Segoe UI", 10)
        txtSearch.Visible = False

        pnlToolbar.Controls.Add(btnAjouter) : pnlToolbar.Controls.Add(btnSupprimer)
        pnlToolbar.Controls.Add(btnImprimer) : pnlToolbar.Controls.Add(btnRechercher)
        pnlToolbar.Controls.Add(btnActualiser) : pnlToolbar.Controls.Add(btnProduits)
        pnlToolbar.Controls.Add(btnQuitter) : pnlToolbar.Controls.Add(txtSearch)

        ' ── Header ───────────────────────────────────────────────────
        Dim pnlHeader As New Panel()
        pnlHeader.BackColor = Drawing.Color.FromArgb(31, 73, 125)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Height = 65

        Dim lblTitle As New Label()
        lblTitle.Text = "SORTIES EN STOCK"
        lblTitle.Font = New Drawing.Font("Segoe UI", 18, Drawing.FontStyle.Bold)
        lblTitle.ForeColor = Drawing.Color.White
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(330, 18)

        ' Badge top-right
        lblBadge = New Label()
        lblBadge.Text = "• 0 sorties"
        lblBadge.Font = New Drawing.Font("Segoe UI", 10, Drawing.FontStyle.Bold)
        lblBadge.ForeColor = Drawing.Color.White
        lblBadge.BackColor = Drawing.Color.FromArgb(13, 71, 161)
        lblBadge.AutoSize = True
        lblBadge.Location = New Point(830, 22)
        lblBadge.Padding = New Padding(8, 4, 8, 4)

        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Controls.Add(lblBadge)

        ' ── Status bar ───────────────────────────────────────────────
        Dim pnlStatus As New Panel()
        pnlStatus.BackColor = Drawing.Color.FromArgb(31, 73, 125)
        pnlStatus.Dock = DockStyle.Bottom
        pnlStatus.Height = 28

        lblStatus = New Label()
        lblStatus.ForeColor = Drawing.Color.White
        lblStatus.Font = New Drawing.Font("Segoe UI", 8)
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(8, 7)
        lblStatus.Text = "Netto 1.0  |  Connecte  |  " & DateTime.Now.ToString("dd/MM/yyyy") & "  |  Version 1.0"

        pnlStatus.Controls.Add(lblStatus)

        ' ── Grid ─────────────────────────────────────────────────────
        dgv = New DataGridView()
        StyleGrid(dgv)
        dgv.Dock = DockStyle.Fill

        ' ── Form ─────────────────────────────────────────────────────
        Me.Text = "NETTO 1.0 - SORTIES EN STOCK"
        Me.ClientSize = New Size(1000, 600)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Controls.Add(dgv)
        Me.Controls.Add(pnlHeader)
        Me.Controls.Add(pnlToolbar)
        Me.Controls.Add(pnlStatus)

        AddHandler Me.Load, AddressOf frmLoad
        AddHandler btnAjouter.Click, AddressOf btnAjouter_Click
        AddHandler btnSupprimer.Click, AddressOf btnSupprimer_Click
        AddHandler btnImprimer.Click, AddressOf btnImprimer_Click
        AddHandler btnRechercher.Click, AddressOf btnRechercher_Click
        AddHandler btnActualiser.Click, AddressOf btnActualiser_Click
        AddHandler btnProduits.Click, AddressOf btnProduits_Click
        AddHandler btnQuitter.Click, AddressOf btnQuitter_Click
        AddHandler txtSearch.TextChanged, AddressOf txtSearch_Changed
        AddHandler dgv.SelectionChanged, AddressOf dgv_SelectionChanged
        AddHandler dgv.CellDoubleClick, AddressOf dgv_CellDoubleClick
    End Sub

    Private Sub frmLoad(ByVal sender As Object, ByVal e As EventArgs)
        LoadData("")
    End Sub

    Private Sub LoadData(ByVal filter As String)
        Dim sql As String = "SELECT s.idmouvement, s.idproduit, p.nomproduit AS [Produit], " & _
                            "s.typemouvement AS [Type], s.quantite AS [Quantite], " & _
                            "s.datemouvement AS [Date Mouvement] " & _
                            "FROM sortiestock s LEFT JOIN produit p ON s.idproduit = p.idproduit"
        If filter.Length > 0 Then
            Dim f As String = filter.Replace("'", "''")
            sql &= " WHERE (p.nomproduit LIKE '%" & f & "%')"
        End If
        sql &= " ORDER BY s.idmouvement DESC"

        Dim dt As DataTable = GetDataTable(sql)
        dgv.DataSource = dt
        UpdateBadge(dt.Rows.Count)

        If dgv.Columns.Count >= 6 Then
            dgv.Columns(0).HeaderText = "ID"
            dgv.Columns(1).HeaderText = "ID Produit"
            dgv.Columns(2).HeaderText = "Produit"
            dgv.Columns(3).HeaderText = "Type"
            dgv.Columns(4).HeaderText = "Quantite"
            dgv.Columns(5).HeaderText = "Date Mouvement"
            dgv.Columns(0).Width = 50
            dgv.Columns(1).Width = 80
            dgv.Columns(3).Width = 70
            dgv.Columns(4).Width = 80
        End If
    End Sub

    Private Sub UpdateBadge(ByVal count As Integer)
        lblBadge.Text = "  • " & count.ToString() & " sorties  "
    End Sub

    Private Sub txtSearch_Changed(ByVal sender As Object, ByVal e As EventArgs)
        LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnRechercher_Click(ByVal sender As Object, ByVal e As EventArgs)
        txtSearch.Visible = Not txtSearch.Visible
        If txtSearch.Visible Then
            SetupSearchBox(txtSearch)
            txtSearch.Focus()
        End If
    End Sub

    Private Sub btnAjouter_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim dlg As New frmSortieDetail("")
        If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnSupprimer_Click(ByVal sender As Object, ByVal e As EventArgs)
        If selectedID = "" Then
            MessageBox.Show("Selectionnez une sortie.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If MessageBox.Show("Supprimer cette sortie ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            If DeleteSortieAndRestoreStock(selectedID) Then
                selectedID = ""
                LoadData(GetSearchText(txtSearch))
            End If
        End If
    End Sub

    Private Function DeleteSortieAndRestoreStock(ByVal idSortie As String) As Boolean
        Dim conn As New OleDbConnection(ConnStr)
        Dim tx As OleDbTransaction = Nothing
        Try
            conn.Open()
            tx = conn.BeginTransaction()

            Dim idProd As Integer = 0
            Dim qty As Integer = 0
            Dim cmdRead As New OleDbCommand("SELECT idproduit, quantite FROM sortiestock WHERE idmouvement=?", conn, tx)
            cmdRead.Parameters.Add("@id", OleDbType.Integer).Value = System.Convert.ToInt32(idSortie)
            Dim rd As OleDbDataReader = cmdRead.ExecuteReader()
            If rd.Read() Then
                idProd = System.Convert.ToInt32(rd("idproduit"))
                qty = System.Convert.ToInt32(rd("quantite"))
            End If
            rd.Close()

            If idProd > 0 AndAlso qty > 0 Then
                Dim cmdStock As New OleDbCommand("UPDATE produit SET quantite = quantite + ? WHERE idproduit=?", conn, tx)
                cmdStock.Parameters.Add("@q", OleDbType.Integer).Value = qty
                cmdStock.Parameters.Add("@p", OleDbType.Integer).Value = idProd
                cmdStock.ExecuteNonQuery()
            End If

            Dim cmdDelete As New OleDbCommand("DELETE FROM sortiestock WHERE idmouvement=?", conn, tx)
            cmdDelete.Parameters.Add("@id", OleDbType.Integer).Value = System.Convert.ToInt32(idSortie)
            cmdDelete.ExecuteNonQuery()

            tx.Commit()
            Return True
        Catch ex As Exception
            If tx IsNot Nothing Then
                Try
                    tx.Rollback()
                Catch
                End Try
            End If
            MessageBox.Show("Erreur suppression sortie: " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            conn.Close()
        End Try
    End Function

    Private Sub btnImprimer_Click(ByVal sender As Object, ByVal e As EventArgs)
        MessageBox.Show("Impression non disponible dans cette version.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnActualiser_Click(ByVal sender As Object, ByVal e As EventArgs)
        txtSearch.Visible = False
        LoadData("")
    End Sub

    Private Sub btnProduits_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmProduits()
        f.Show()
    End Sub

    Private Sub btnQuitter_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.Close()
    End Sub

    Private Sub dgv_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs)
        If dgv.SelectedRows.Count > 0 Then
            Dim v As Object = dgv.SelectedRows(0).Cells(0).Value
            If v IsNot Nothing AndAlso Not System.Convert.IsDBNull(v) Then
                selectedID = v.ToString()
            End If
        End If
    End Sub

    Private Sub dgv_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If selectedID <> "" Then
            Dim dlg As New frmSortieDetail(selectedID)
            If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
        End If
    End Sub

End Class

' ════════════════════════════════════════════════════════════════════
'  frmSortieDetail  –  Add / Edit a sortie
' ════════════════════════════════════════════════════════════════════
Public Class frmSortieDetail
    Inherits Form

    Private _id As String
    Private cboProduit As ComboBox
    Private txtQuantite As TextBox
    Private dtpDate As DateTimePicker
    Private btnSave As Button
    Private btnCancel As Button

    Public Sub New(ByVal id As String)
        _id = id
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.BackColor = Drawing.Color.White
        Me.ClientSize = New Size(420, 240)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent

        cboProduit = New ComboBox()
        txtQuantite = New TextBox()
        dtpDate = New DateTimePicker()
        btnSave = New Button()
        btnCancel = New Button()

        Dim lf As New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Bold)
        Dim tf As New Drawing.Font("Segoe UI", 10)

        Dim lbl1 As New Label()
        lbl1.Text = "PRODUIT" : lbl1.Font = lf : lbl1.AutoSize = True : lbl1.Location = New Point(20, 26)
        cboProduit.Font = tf : cboProduit.Location = New Point(140, 20) : cboProduit.Size = New Size(255, 28)
        cboProduit.DropDownStyle = ComboBoxStyle.DropDownList

        Dim lbl2 As New Label()
        lbl2.Text = "QUANTITE" : lbl2.Font = lf : lbl2.AutoSize = True : lbl2.Location = New Point(20, 70)
        txtQuantite.Font = tf : txtQuantite.Location = New Point(140, 64) : txtQuantite.Size = New Size(255, 28)

        Dim lbl3 As New Label()
        lbl3.Text = "DATE" : lbl3.Font = lf : lbl3.AutoSize = True : lbl3.Location = New Point(20, 114)
        dtpDate.Font = tf : dtpDate.Location = New Point(140, 108) : dtpDate.Size = New Size(255, 28)
        dtpDate.Format = DateTimePickerFormat.Short

        StyleToolBtn(btnSave, Drawing.Color.FromArgb(31, 73, 125))
        btnSave.Text = "Enregistrer" : btnSave.Location = New Point(205, 180) : btnSave.Size = New Size(120, 35)

        StyleToolBtn(btnCancel, Drawing.Color.FromArgb(69, 90, 100))
        btnCancel.Text = "Annuler" : btnCancel.Location = New Point(55, 180) : btnCancel.Size = New Size(110, 35)

        Me.Controls.Add(lbl1) : Me.Controls.Add(cboProduit)
        Me.Controls.Add(lbl2) : Me.Controls.Add(txtQuantite)
        Me.Controls.Add(lbl3) : Me.Controls.Add(dtpDate)
        Me.Controls.Add(btnSave) : Me.Controls.Add(btnCancel)

        AddHandler Me.Load, AddressOf frmLoad
        AddHandler btnSave.Click, AddressOf btnSave_Click
        AddHandler btnCancel.Click, AddressOf btnCancel_Click
    End Sub

    Private Sub frmLoad(ByVal sender As Object, ByVal e As EventArgs)
        ' Load products into combo
        Dim dtP As DataTable = GetDataTable("SELECT idproduit, nomproduit FROM produit ORDER BY nomproduit")
        cboProduit.DisplayMember = "nomproduit"
        cboProduit.ValueMember = "idproduit"
        cboProduit.DataSource = dtP
        cboProduit.SelectedIndex = -1

        If _id <> "" Then
            Me.Text = "Modifier Sortie" : btnSave.Text = "Modifier"
            Dim dt As DataTable = GetDataTable("SELECT * FROM sortiestock WHERE idmouvement=" & _id)
            If dt.Rows.Count > 0 Then
                Dim r As DataRow = dt.Rows(0)
                cboProduit.SelectedValue = SafeStr(r("idproduit"))
                txtQuantite.Text = SafeStr(r("quantite"))
                If Not System.Convert.IsDBNull(r("datemouvement")) Then
                    dtpDate.Value = System.Convert.ToDateTime(r("datemouvement"))
                End If
            End If
        Else
            Me.Text = "Nouvelle Sortie"
            dtpDate.Value = DateTime.Now
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs)
        If cboProduit.SelectedValue Is Nothing Then
            MessageBox.Show("Selectionnez un produit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim qty As Integer = 0
        If Not Integer.TryParse(txtQuantite.Text, qty) OrElse qty <= 0 Then
            MessageBox.Show("Quantite invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim idProd As Integer = System.Convert.ToInt32(cboProduit.SelectedValue)
        If Not SaveSortieAndUpdateStock(idProd, qty) Then Return

        MessageBox.Show("Operation reussie !", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Function SaveSortieAndUpdateStock(ByVal idProd As Integer, ByVal qty As Integer) As Boolean
        Dim conn As New OleDbConnection(ConnStr)
        Dim tx As OleDbTransaction = Nothing
        Try
            conn.Open()
            tx = conn.BeginTransaction()

            Dim oldProd As Integer = 0
            Dim oldQty As Integer = 0
            If _id <> "" Then
                Dim cmdOld As New OleDbCommand("SELECT idproduit, quantite FROM sortiestock WHERE idmouvement=?", conn, tx)
                cmdOld.Parameters.Add("@id", OleDbType.Integer).Value = System.Convert.ToInt32(_id)
                Dim rd As OleDbDataReader = cmdOld.ExecuteReader()
                If rd.Read() Then
                    oldProd = System.Convert.ToInt32(rd("idproduit"))
                    oldQty = System.Convert.ToInt32(rd("quantite"))
                End If
                rd.Close()
            End If

            Dim cmdStockRead As New OleDbCommand("SELECT quantite FROM produit WHERE idproduit=?", conn, tx)
            cmdStockRead.Parameters.Add("@p", OleDbType.Integer).Value = idProd
            Dim stockValue As Object = cmdStockRead.ExecuteScalar()
            If stockValue Is Nothing OrElse System.Convert.IsDBNull(stockValue) Then
                Throw New Exception("Produit introuvable.")
            End If

            Dim available As Integer = System.Convert.ToInt32(stockValue)
            If _id <> "" AndAlso oldProd = idProd Then available += oldQty
            If available < qty Then
                Throw New Exception("Stock insuffisant. Quantite disponible : " & available.ToString())
            End If

            If _id <> "" AndAlso oldProd > 0 AndAlso oldQty > 0 Then
                Dim cmdRestore As New OleDbCommand("UPDATE produit SET quantite = quantite + ? WHERE idproduit=?", conn, tx)
                cmdRestore.Parameters.Add("@q", OleDbType.Integer).Value = oldQty
                cmdRestore.Parameters.Add("@p", OleDbType.Integer).Value = oldProd
                cmdRestore.ExecuteNonQuery()
            End If

            Dim cmdRemove As New OleDbCommand("UPDATE produit SET quantite = quantite - ? WHERE idproduit=?", conn, tx)
            cmdRemove.Parameters.Add("@q", OleDbType.Integer).Value = qty
            cmdRemove.Parameters.Add("@p", OleDbType.Integer).Value = idProd
            cmdRemove.ExecuteNonQuery()

            If _id <> "" Then
                Dim cmdUpdate As New OleDbCommand("UPDATE sortiestock SET idproduit=?, typemouvement='sortie', quantite=?, datemouvement=? WHERE idmouvement=?", conn, tx)
                cmdUpdate.Parameters.Add("@p", OleDbType.Integer).Value = idProd
                cmdUpdate.Parameters.Add("@q", OleDbType.Integer).Value = qty
                cmdUpdate.Parameters.Add("@d", OleDbType.Date).Value = dtpDate.Value
                cmdUpdate.Parameters.Add("@id", OleDbType.Integer).Value = System.Convert.ToInt32(_id)
                cmdUpdate.ExecuteNonQuery()
            Else
                Dim cmdNext As New OleDbCommand("SELECT MAX(idmouvement) FROM sortiestock", conn, tx)
                Dim nextValue As Object = cmdNext.ExecuteScalar()
                Dim nextId As Integer = 1
                If nextValue IsNot Nothing AndAlso Not System.Convert.IsDBNull(nextValue) Then
                    nextId = System.Convert.ToInt32(nextValue) + 1
                End If

                Dim cmdInsert As New OleDbCommand("INSERT INTO sortiestock (idmouvement, idproduit, typemouvement, quantite, datemouvement) VALUES (?, ?, 'sortie', ?, ?)", conn, tx)
                cmdInsert.Parameters.Add("@id", OleDbType.Integer).Value = nextId
                cmdInsert.Parameters.Add("@p", OleDbType.Integer).Value = idProd
                cmdInsert.Parameters.Add("@q", OleDbType.Integer).Value = qty
                cmdInsert.Parameters.Add("@d", OleDbType.Date).Value = dtpDate.Value
                cmdInsert.ExecuteNonQuery()
            End If

            tx.Commit()
            Return True
        Catch ex As Exception
            If tx IsNot Nothing Then
                Try
                    tx.Rollback()
                Catch
                End Try
            End If
            MessageBox.Show("Erreur sortie stock: " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            conn.Close()
        End Try
    End Function

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
