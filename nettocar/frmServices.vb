Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data.OleDb

Public Class frmServices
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
        pnlHeader.BackColor = Drawing.Color.FromArgb(230, 81, 0)
        pnlHeader.Dock = DockStyle.Top : pnlHeader.Height = 65

        Dim lblTitle As New Label()
        lblTitle.Text = "GESTION DES SERVICES"
        lblTitle.Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold)
        lblTitle.ForeColor = Drawing.Color.White : lblTitle.AutoSize = True : lblTitle.Location = New Point(320, 8)

        lblCount = New Label()
        lblCount.Text = "Nombre de services : 0"
        lblCount.Font = New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Italic)
        lblCount.ForeColor = Drawing.Color.FromArgb(255, 220, 190) : lblCount.AutoSize = True : lblCount.Location = New Point(360, 44)

        pnlHeader.Controls.Add(lblTitle) : pnlHeader.Controls.Add(lblCount)

        dgv = New DataGridView()
        StyleGrid(dgv) : dgv.Dock = DockStyle.Fill

        Me.Text = "NETTOCAR 1.0 - Services" : Me.ClientSize = New Size(1000, 600)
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
        Dim sql As String = "SELECT idservice, nomservice, description, prix, dureeestimee FROM service"
        If filter.Length > 0 Then
            Dim f As String = filter.Replace("'", "''")
            sql &= " WHERE nomservice LIKE '%" & f & "%' OR description LIKE '%" & f & "%'"
        End If
        sql &= " ORDER BY idservice"
        Dim dt As DataTable = GetDataTable(sql)
        dgv.DataSource = dt
        lblCount.Text = "Nombre de services : " & dt.Rows.Count.ToString()
        If dgv.Columns.Count >= 5 Then
            dgv.Columns(0).HeaderText = "ID" : dgv.Columns(1).HeaderText = "Nom service"
            dgv.Columns(2).HeaderText = "Description"
            dgv.Columns(3).HeaderText = "Prix (DH)"
            dgv.Columns(4).HeaderText = "Duree" : dgv.Columns(0).Width = 45
        End If
    End Sub

    Private Sub txtSearch_Changed(ByVal sender As Object, ByVal e As EventArgs)
        LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnAjouter_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim dlg As New frmServiceDetail("")
        If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnModifier_Click(ByVal sender As Object, ByVal e As EventArgs)
        If selectedID = "" Then MessageBox.Show("Selectionnez un service.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information) : Return
        Dim dlg As New frmServiceDetail(selectedID)
        If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnSupprimer_Click(ByVal sender As Object, ByVal e As EventArgs)
        If selectedID = "" Then MessageBox.Show("Selectionnez un service.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information) : Return
        If MessageBox.Show("Supprimer ce service ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            ExecuteNonQuery("DELETE FROM service WHERE idservice='" & selectedID & "'")
            selectedID = "" : LoadData(GetSearchText(txtSearch))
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
                selectedID = SafeStr(v)
            End If
        End If
    End Sub

    Private Sub dgv_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If selectedID <> "" Then
            Dim dlg As New frmServiceDetail(selectedID)
            If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
        End If
    End Sub
End Class

Public Class frmServiceDetail
    Inherits Form
    Private _id As String
    Private txtNom As TextBox, txtDesc As TextBox, txtPrix As TextBox, txtDuree As TextBox
    Private btnSave As Button, btnCancel As Button

    Public Sub New(ByVal id As String)
        _id = id : InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.BackColor = Drawing.Color.White : Me.ClientSize = New Size(430, 270)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog : Me.MaximizeBox = False
        Me.MinimizeBox = False : Me.StartPosition = FormStartPosition.CenterParent

        txtNom = New TextBox() : txtDesc = New TextBox()
        txtPrix = New TextBox() : txtDuree = New TextBox()
        btnSave = New Button() : btnCancel = New Button()

        Dim lf As New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Bold)
        Dim tf As New Drawing.Font("Segoe UI", 10)

        Dim lbl1 As New Label() : lbl1.Text = "NOM SERVICE" : lbl1.Font = lf : lbl1.AutoSize = True : lbl1.Location = New Point(20, 26)
        txtNom.Font = tf : txtNom.Location = New Point(140, 20) : txtNom.Size = New Size(260, 28)
        Dim lbl2 As New Label() : lbl2.Text = "DESCRIPTION" : lbl2.Font = lf : lbl2.AutoSize = True : lbl2.Location = New Point(20, 70)
        txtDesc.Font = tf : txtDesc.Location = New Point(140, 64) : txtDesc.Size = New Size(260, 28)
        Dim lbl3 As New Label() : lbl3.Text = "PRIX (DH)" : lbl3.Font = lf : lbl3.AutoSize = True : lbl3.Location = New Point(20, 114)
        txtPrix.Font = tf : txtPrix.Location = New Point(140, 108) : txtPrix.Size = New Size(260, 28)
        Dim lbl4 As New Label() : lbl4.Text = "DUREE" : lbl4.Font = lf : lbl4.AutoSize = True : lbl4.Location = New Point(20, 158)
        txtDuree.Font = tf : txtDuree.Location = New Point(140, 152) : txtDuree.Size = New Size(260, 28)

        StyleToolBtn(btnSave, Drawing.Color.FromArgb(183, 28, 28))
        btnSave.Text = "Enregistrer" : btnSave.Location = New Point(205, 218) : btnSave.Size = New Size(120, 35)
        StyleToolBtn(btnCancel, Drawing.Color.FromArgb(69, 90, 100))
        btnCancel.Text = "Annuler" : btnCancel.Location = New Point(55, 218) : btnCancel.Size = New Size(110, 35)

        Me.Controls.Add(lbl1) : Me.Controls.Add(txtNom)
        Me.Controls.Add(lbl2) : Me.Controls.Add(txtDesc)
        Me.Controls.Add(lbl3) : Me.Controls.Add(txtPrix)
        Me.Controls.Add(lbl4) : Me.Controls.Add(txtDuree)
        Me.Controls.Add(btnSave) : Me.Controls.Add(btnCancel)

        AddHandler Me.Load, AddressOf frmLoad
        AddHandler btnSave.Click, AddressOf btnSave_Click
        AddHandler btnCancel.Click, AddressOf btnCancel_Click
    End Sub

    Private Sub frmLoad(ByVal sender As Object, ByVal e As EventArgs)
        If _id <> "" Then
            Me.Text = "Modifier Service" : btnSave.Text = "Modifier"
            Dim dt As DataTable = GetDataTable("SELECT * FROM service WHERE idservice='" & _id & "'")
            If dt.Rows.Count > 0 Then
                Dim r As DataRow = dt.Rows(0)
                txtNom.Text = SafeStr(r("nomservice"))
                txtDesc.Text = SafeStr(r("description"))
                txtPrix.Text = SafeStr(r("prix"))
                txtDuree.Text = SafeStr(r("dureeestimee"))
            End If
        Else
            Me.Text = "Nouveau Service"
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs)
        If Not NotEmpty(txtNom.Text) Then
            MessageBox.Show("Nom obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return
        End If
        Dim prix As Decimal = 0D
        Decimal.TryParse(txtPrix.Text, prix)
        If _id <> "" Then
            ExecuteNonQuery("UPDATE service SET nomservice=@n,description=@d,prix=@p,dureeestimee=@du WHERE idservice=@id", _
                New OleDbParameter("@n", txtNom.Text), New OleDbParameter("@d", txtDesc.Text), _
                New OleDbParameter("@p", prix), New OleDbParameter("@du", txtDuree.Text), _
                New OleDbParameter("@id", _id))
        Else
            ExecuteNonQuery("INSERT INTO service (nomservice,description,prix,dureeestimee) VALUES (@n,@d,@p,@du)", _
                New OleDbParameter("@n", txtNom.Text), New OleDbParameter("@d", txtDesc.Text), _
                New OleDbParameter("@p", prix), New OleDbParameter("@du", txtDuree.Text))
        End If
        MessageBox.Show("Operation reussie !", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.DialogResult = DialogResult.OK : Me.Close()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.DialogResult = DialogResult.Cancel : Me.Close()
    End Sub
End Class
