Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data.OleDb

Public Class frmFournisseurs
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
        pnlHeader.BackColor = Drawing.Color.FromArgb(27, 94, 32)
        pnlHeader.Dock = DockStyle.Top : pnlHeader.Height = 65

        Dim lblTitle As New Label()
        lblTitle.Text = "GESTION DES FOURNISSEURS"
        lblTitle.Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold)
        lblTitle.ForeColor = Drawing.Color.White : lblTitle.AutoSize = True : lblTitle.Location = New Point(270, 8)

        lblCount = New Label()
        lblCount.Text = "Nombre de fournisseurs : 0"
        lblCount.Font = New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Italic)
        lblCount.ForeColor = Drawing.Color.FromArgb(200, 240, 200) : lblCount.AutoSize = True : lblCount.Location = New Point(340, 44)

        pnlHeader.Controls.Add(lblTitle) : pnlHeader.Controls.Add(lblCount)

        dgv = New DataGridView()
        StyleGrid(dgv) : dgv.Dock = DockStyle.Fill

        Me.Text = "NETTOCAR 1.0 - Fournisseurs" : Me.ClientSize = New Size(1100, 600)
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
        Dim sql As String = "SELECT id_fournisseur, nom, prenom, telephone, email, ville FROM fournisseur"
        If filter.Length > 0 Then
            Dim f As String = filter.Replace("'", "''")
            sql &= " WHERE nom LIKE '%" & f & "%' OR prenom LIKE '%" & f & "%' OR ville LIKE '%" & f & "%'"
        End If
        sql &= " ORDER BY id_fournisseur"
        Dim dt As DataTable = GetDataTable(sql)
        dgv.DataSource = dt
        lblCount.Text = "Nombre de fournisseurs : " & dt.Rows.Count.ToString()
        If dgv.Columns.Count >= 6 Then
            dgv.Columns(0).HeaderText = "ID"
            dgv.Columns(1).HeaderText = "Nom"
            dgv.Columns(2).HeaderText = "Prenom"
            dgv.Columns(3).HeaderText = "Telephone"
            dgv.Columns(4).HeaderText = "Email"
            dgv.Columns(5).HeaderText = "Ville"
            dgv.Columns(0).Width = 45
        End If
    End Sub

    Private Sub txtSearch_Changed(ByVal sender As Object, ByVal e As EventArgs)
        LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnAjouter_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim dlg As New frmFournisseurDetail(0)
        If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnModifier_Click(ByVal sender As Object, ByVal e As EventArgs)
        If selectedID < 1 Then MessageBox.Show("Selectionnez un fournisseur.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information) : Return
        Dim dlg As New frmFournisseurDetail(selectedID)
        If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnSupprimer_Click(ByVal sender As Object, ByVal e As EventArgs)
        If selectedID < 1 Then MessageBox.Show("Selectionnez un fournisseur.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information) : Return
        If MessageBox.Show("Supprimer ce fournisseur ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            ExecuteNonQuery("DELETE FROM fournisseur WHERE id_fournisseur=" & selectedID)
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
            Dim dlg As New frmFournisseurDetail(selectedID)
            If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
        End If
    End Sub
End Class

Public Class frmFournisseurDetail
    Inherits Form
    Private _id As Integer
    Private txtNom As TextBox, txtPrenom As TextBox, txtTel As TextBox
    Private txtEmail As TextBox, txtAdresse As TextBox, txtVille As TextBox
    Private txtRaison As TextBox, txtPays As TextBox
    Private txtInterlocuteur As TextBox, txtTelInter As TextBox
    Private btnSave As Button, btnCancel As Button

    Public Sub New(ByVal id As Integer)
        _id = id : InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.BackColor = Drawing.Color.White : Me.ClientSize = New Size(460, 530)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog : Me.MaximizeBox = False
        Me.MinimizeBox = False : Me.StartPosition = FormStartPosition.CenterParent

        txtNom = New TextBox() : txtPrenom = New TextBox() : txtTel = New TextBox()
        txtEmail = New TextBox() : txtAdresse = New TextBox() : txtVille = New TextBox()
        txtRaison = New TextBox() : txtPays = New TextBox()
        txtInterlocuteur = New TextBox() : txtTelInter = New TextBox()
        btnSave = New Button() : btnCancel = New Button()

        Dim lf As New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Bold)
        Dim tf As New Drawing.Font("Segoe UI", 10)

        Dim lbl1 As New Label() : lbl1.Text = "NOM" : lbl1.Font = lf : lbl1.AutoSize = True : lbl1.Location = New Point(20, 26)
        txtNom.Font = tf : txtNom.Location = New Point(155, 20) : txtNom.Size = New Size(270, 28)
        Dim lbl2 As New Label() : lbl2.Text = "PRENOM" : lbl2.Font = lf : lbl2.AutoSize = True : lbl2.Location = New Point(20, 68)
        txtPrenom.Font = tf : txtPrenom.Location = New Point(155, 62) : txtPrenom.Size = New Size(270, 28)
        Dim lbl3 As New Label() : lbl3.Text = "TELEPHONE" : lbl3.Font = lf : lbl3.AutoSize = True : lbl3.Location = New Point(20, 110)
        txtTel.Font = tf : txtTel.Location = New Point(155, 104) : txtTel.Size = New Size(270, 28)
        Dim lbl4 As New Label() : lbl4.Text = "EMAIL" : lbl4.Font = lf : lbl4.AutoSize = True : lbl4.Location = New Point(20, 152)
        txtEmail.Font = tf : txtEmail.Location = New Point(155, 146) : txtEmail.Size = New Size(270, 28)
        Dim lbl5 As New Label() : lbl5.Text = "ADRESSE" : lbl5.Font = lf : lbl5.AutoSize = True : lbl5.Location = New Point(20, 194)
        txtAdresse.Font = tf : txtAdresse.Location = New Point(155, 188) : txtAdresse.Size = New Size(270, 28)
        Dim lbl6 As New Label() : lbl6.Text = "VILLE" : lbl6.Font = lf : lbl6.AutoSize = True : lbl6.Location = New Point(20, 236)
        txtVille.Font = tf : txtVille.Location = New Point(155, 230) : txtVille.Size = New Size(270, 28)
        Dim lbl7 As New Label() : lbl7.Text = "RAISON SOCIALE" : lbl7.Font = lf : lbl7.AutoSize = True : lbl7.Location = New Point(20, 278)
        txtRaison.Font = tf : txtRaison.Location = New Point(155, 272) : txtRaison.Size = New Size(270, 28)
        Dim lbl8 As New Label() : lbl8.Text = "PAYS" : lbl8.Font = lf : lbl8.AutoSize = True : lbl8.Location = New Point(20, 320)
        txtPays.Font = tf : txtPays.Location = New Point(155, 314) : txtPays.Size = New Size(270, 28)
        Dim lbl9 As New Label() : lbl9.Text = "INTERLOCUTEUR" : lbl9.Font = lf : lbl9.AutoSize = True : lbl9.Location = New Point(20, 362)
        txtInterlocuteur.Font = tf : txtInterlocuteur.Location = New Point(155, 356) : txtInterlocuteur.Size = New Size(270, 28)
        Dim lbl10 As New Label() : lbl10.Text = "TEL INTERLOCUTEUR" : lbl10.Font = lf : lbl10.AutoSize = True : lbl10.Location = New Point(20, 404)
        txtTelInter.Font = tf : txtTelInter.Location = New Point(155, 398) : txtTelInter.Size = New Size(270, 28)

        StyleToolBtn(btnSave, Drawing.Color.FromArgb(183, 28, 28))
        btnSave.Text = "Enregistrer" : btnSave.Location = New Point(225, 455) : btnSave.Size = New Size(120, 35)
        StyleToolBtn(btnCancel, Drawing.Color.FromArgb(69, 90, 100))
        btnCancel.Text = "Annuler" : btnCancel.Location = New Point(70, 455) : btnCancel.Size = New Size(110, 35)

        Me.Controls.Add(lbl1) : Me.Controls.Add(txtNom)
        Me.Controls.Add(lbl2) : Me.Controls.Add(txtPrenom)
        Me.Controls.Add(lbl3) : Me.Controls.Add(txtTel)
        Me.Controls.Add(lbl4) : Me.Controls.Add(txtEmail)
        Me.Controls.Add(lbl5) : Me.Controls.Add(txtAdresse)
        Me.Controls.Add(lbl6) : Me.Controls.Add(txtVille)
        Me.Controls.Add(lbl7) : Me.Controls.Add(txtRaison)
        Me.Controls.Add(lbl8) : Me.Controls.Add(txtPays)
        Me.Controls.Add(lbl9) : Me.Controls.Add(txtInterlocuteur)
        Me.Controls.Add(lbl10) : Me.Controls.Add(txtTelInter)
        Me.Controls.Add(btnSave) : Me.Controls.Add(btnCancel)

        AddHandler Me.Load, AddressOf frmLoad
        AddHandler btnSave.Click, AddressOf btnSave_Click
        AddHandler btnCancel.Click, AddressOf btnCancel_Click
    End Sub

    Private Sub frmLoad(ByVal sender As Object, ByVal e As EventArgs)
        If _id > 0 Then
            Me.Text = "Modifier Fournisseur" : btnSave.Text = "Modifier"
            Dim dt As DataTable = GetDataTable("SELECT * FROM fournisseur WHERE id_fournisseur=" & _id)
            If dt.Rows.Count > 0 Then
                Dim r As DataRow = dt.Rows(0)
                txtNom.Text = SafeStr(r("nom"))
                txtPrenom.Text = SafeStr(r("prenom"))
                txtTel.Text = SafeStr(r("telephone"))
                txtEmail.Text = SafeStr(r("email"))
                txtAdresse.Text = SafeStr(r("adresse"))
                txtVille.Text = SafeStr(r("ville"))
                txtRaison.Text = SafeStr(r("raison_sociale"))
                txtPays.Text = SafeStr(r("pays"))
                txtInterlocuteur.Text = SafeStr(r("interlocuteur"))
                txtTelInter.Text = SafeStr(r("tel_interlocuteur"))
            End If
        Else
            Me.Text = "Nouveau Fournisseur"
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs)
        If Not NotEmpty(txtNom.Text) Then
            MessageBox.Show("Nom obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return
        End If
        If _id > 0 Then
            ExecuteNonQuery("UPDATE fournisseur SET nom=@n,prenom=@p,telephone=@t,email=@e,adresse=@a,ville=@v,raison_sociale=@r,pays=@pa,interlocuteur=@i,tel_interlocuteur=@ti WHERE id_fournisseur=@id", _
                New OleDbParameter("@n", txtNom.Text), New OleDbParameter("@p", txtPrenom.Text), _
                New OleDbParameter("@t", txtTel.Text), New OleDbParameter("@e", txtEmail.Text), _
                New OleDbParameter("@a", txtAdresse.Text), New OleDbParameter("@v", txtVille.Text), _
                New OleDbParameter("@r", txtRaison.Text), New OleDbParameter("@pa", txtPays.Text), _
                New OleDbParameter("@i", txtInterlocuteur.Text), New OleDbParameter("@ti", txtTelInter.Text), _
                New OleDbParameter("@id", _id))
        Else
            ExecuteNonQuery("INSERT INTO fournisseur (nom,prenom,telephone,email,adresse,ville,raison_sociale,pays,interlocuteur,tel_interlocuteur) VALUES (@n,@p,@t,@e,@a,@v,@r,@pa,@i,@ti)", _
                New OleDbParameter("@n", txtNom.Text), New OleDbParameter("@p", txtPrenom.Text), _
                New OleDbParameter("@t", txtTel.Text), New OleDbParameter("@e", txtEmail.Text), _
                New OleDbParameter("@a", txtAdresse.Text), New OleDbParameter("@v", txtVille.Text), _
                New OleDbParameter("@r", txtRaison.Text), New OleDbParameter("@pa", txtPays.Text), _
                New OleDbParameter("@i", txtInterlocuteur.Text), New OleDbParameter("@ti", txtTelInter.Text))
        End If
        MessageBox.Show("Operation reussie !", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.DialogResult = DialogResult.OK : Me.Close()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.DialogResult = DialogResult.Cancel : Me.Close()
    End Sub
End Class
