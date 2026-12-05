Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.IO

Public Class frmEmployes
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
        pnlHeader.BackColor = Drawing.Color.FromArgb(103, 58, 183)
        pnlHeader.Dock = DockStyle.Top : pnlHeader.Height = 65

        Dim lblTitle As New Label()
        lblTitle.Text = "GESTION DES EMPLOYES"
        lblTitle.Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold)
        lblTitle.ForeColor = Drawing.Color.White : lblTitle.AutoSize = True : lblTitle.Location = New Point(310, 8)

        lblCount = New Label()
        lblCount.Text = "Nombre d'employes : 0"
        lblCount.Font = New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Italic)
        lblCount.ForeColor = Drawing.Color.FromArgb(220, 210, 255) : lblCount.AutoSize = True : lblCount.Location = New Point(360, 44)

        pnlHeader.Controls.Add(lblTitle) : pnlHeader.Controls.Add(lblCount)

        dgv = New DataGridView()
        StyleGrid(dgv) : dgv.Dock = DockStyle.Fill

        Me.Text = "NETTOCAR 1.0 - Employes" : Me.ClientSize = New Size(1000, 600)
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
        Dim sql As String = "SELECT idEmploye, nom, prenom, poste, telephone, dateEmbauche, salaire FROM employe"
        If filter.Length > 0 Then
            Dim f As String = filter.Replace("'", "''")
            sql &= " WHERE nom LIKE '%" & f & "%' OR prenom LIKE '%" & f & "%' OR poste LIKE '%" & f & "%'"
        End If
        sql &= " ORDER BY idEmploye"
        Dim dt As DataTable = GetDataTable(sql)
        dgv.DataSource = dt
        lblCount.Text = "Nombre d'employes : " & dt.Rows.Count.ToString()
        If dgv.Columns.Count >= 7 Then
            dgv.Columns(0).HeaderText = "ID"
            dgv.Columns(1).HeaderText = "Nom"
            dgv.Columns(2).HeaderText = "Prenom"
            dgv.Columns(3).HeaderText = "Poste"
            dgv.Columns(4).HeaderText = "Telephone"
            dgv.Columns(5).HeaderText = "Date embauche"
            dgv.Columns(6).HeaderText = "Salaire"
            dgv.Columns(0).Width = 45
        End If
    End Sub

    Private Sub txtSearch_Changed(ByVal sender As Object, ByVal e As EventArgs)
        LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnAjouter_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim dlg As New frmEmployeDetail("")
        If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnModifier_Click(ByVal sender As Object, ByVal e As EventArgs)
        If selectedID = "" Then MessageBox.Show("Selectionnez un employe.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information) : Return
        Dim dlg As New frmEmployeDetail(selectedID)
        If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
    End Sub

    Private Sub btnSupprimer_Click(ByVal sender As Object, ByVal e As EventArgs)
        If selectedID = "" Then MessageBox.Show("Selectionnez un employe.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information) : Return
        If MessageBox.Show("Supprimer cet employe ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            ExecuteNonQuery("DELETE FROM employe WHERE idEmploye=" & selectedID)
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
            Dim dlg As New frmEmployeDetail(selectedID)
            If dlg.ShowDialog() = DialogResult.OK Then LoadData(GetSearchText(txtSearch))
        End If
    End Sub
End Class

Public Class frmEmployeDetail
    Inherits Form
    Private _id As String
    Private _photoPath As String = ""
    Private txtNom As TextBox, txtPrenom As TextBox
    Private txtPoste As TextBox, txtTel As TextBox, txtAdresse As TextBox, txtSalaire As TextBox
    Private dtpNaissance As DateTimePicker, dtpEmbauche As DateTimePicker
    Private picPhoto As PictureBox
    Private btnChoosePhoto As Button, btnSave As Button, btnCancel As Button

    Public Sub New(ByVal id As String)
        _id = id : InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.BackColor = Drawing.Color.White : Me.ClientSize = New Size(560, 470)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog : Me.MaximizeBox = False
        Me.MinimizeBox = False : Me.StartPosition = FormStartPosition.CenterParent

        txtNom = New TextBox() : txtPrenom = New TextBox()
        txtPoste = New TextBox() : txtTel = New TextBox() : txtAdresse = New TextBox() : txtSalaire = New TextBox()
        dtpNaissance = New DateTimePicker() : dtpEmbauche = New DateTimePicker()
        picPhoto = New PictureBox()
        btnChoosePhoto = New Button() : btnSave = New Button() : btnCancel = New Button()

        Dim lf As New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Bold)
        Dim tf As New Drawing.Font("Segoe UI", 10)

        Dim lbl1 As New Label() : lbl1.Text = "NOM" : lbl1.Font = lf : lbl1.AutoSize = True : lbl1.Location = New Point(20, 26)
        txtNom.Font = tf : txtNom.Location = New Point(120, 20) : txtNom.Size = New Size(220, 28)
        Dim lbl2 As New Label() : lbl2.Text = "PRENOM" : lbl2.Font = lf : lbl2.AutoSize = True : lbl2.Location = New Point(20, 68)
        txtPrenom.Font = tf : txtPrenom.Location = New Point(120, 62) : txtPrenom.Size = New Size(220, 28)
        Dim lbl3 As New Label() : lbl3.Text = "POSTE" : lbl3.Font = lf : lbl3.AutoSize = True : lbl3.Location = New Point(20, 110)
        txtPoste.Font = tf : txtPoste.Location = New Point(120, 104) : txtPoste.Size = New Size(220, 28)
        Dim lbl4 As New Label() : lbl4.Text = "TELEPHONE" : lbl4.Font = lf : lbl4.AutoSize = True : lbl4.Location = New Point(20, 152)
        txtTel.Font = tf : txtTel.Location = New Point(120, 146) : txtTel.Size = New Size(220, 28)
        Dim lbl5 As New Label() : lbl5.Text = "ADRESSE" : lbl5.Font = lf : lbl5.AutoSize = True : lbl5.Location = New Point(20, 194)
        txtAdresse.Font = tf : txtAdresse.Location = New Point(120, 188) : txtAdresse.Size = New Size(220, 28)
        Dim lbl6 As New Label() : lbl6.Text = "DATE NAISS." : lbl6.Font = lf : lbl6.AutoSize = True : lbl6.Location = New Point(20, 236)
        dtpNaissance.Location = New Point(120, 230) : dtpNaissance.Size = New Size(220, 28)
        dtpNaissance.Format = DateTimePickerFormat.Short
        Dim lbl7 As New Label() : lbl7.Text = "DATE EMBAUCHE" : lbl7.Font = lf : lbl7.AutoSize = True : lbl7.Location = New Point(20, 278)
        dtpEmbauche.Location = New Point(140, 272) : dtpEmbauche.Size = New Size(200, 28)
        dtpEmbauche.Format = DateTimePickerFormat.Short
        Dim lbl8 As New Label() : lbl8.Text = "SALAIRE" : lbl8.Font = lf : lbl8.AutoSize = True : lbl8.Location = New Point(20, 320)
        txtSalaire.Font = tf : txtSalaire.Location = New Point(120, 314) : txtSalaire.Size = New Size(220, 28)

        picPhoto.Location = New Point(385, 20) : picPhoto.Size = New Size(140, 140)
        picPhoto.BorderStyle = BorderStyle.FixedSingle
        picPhoto.SizeMode = PictureBoxSizeMode.Zoom
        picPhoto.BackColor = Drawing.Color.LightGray
        Me.Controls.Add(picPhoto)

        StyleToolBtn(btnChoosePhoto, Drawing.Color.FromArgb(31, 73, 125))
        btnChoosePhoto.Text = "Choisir photo" : btnChoosePhoto.Location = New Point(380, 170) : btnChoosePhoto.Size = New Size(145, 30)
        Me.Controls.Add(btnChoosePhoto)

        StyleToolBtn(btnSave, Drawing.Color.FromArgb(183, 28, 28))
        btnSave.Text = "Enregistrer" : btnSave.Location = New Point(220, 415) : btnSave.Size = New Size(130, 36)
        StyleToolBtn(btnCancel, Drawing.Color.FromArgb(69, 90, 100))
        btnCancel.Text = "Annuler" : btnCancel.Location = New Point(50, 415) : btnCancel.Size = New Size(120, 36)

        Me.Controls.Add(lbl1) : Me.Controls.Add(txtNom)
        Me.Controls.Add(lbl2) : Me.Controls.Add(txtPrenom)
        Me.Controls.Add(lbl3) : Me.Controls.Add(txtPoste)
        Me.Controls.Add(lbl4) : Me.Controls.Add(txtTel)
        Me.Controls.Add(lbl5) : Me.Controls.Add(txtAdresse)
        Me.Controls.Add(lbl6) : Me.Controls.Add(dtpNaissance)
        Me.Controls.Add(lbl7) : Me.Controls.Add(dtpEmbauche)
        Me.Controls.Add(lbl8) : Me.Controls.Add(txtSalaire)
        Me.Controls.Add(btnSave) : Me.Controls.Add(btnCancel)

        AddHandler Me.Load, AddressOf frmLoad
        AddHandler btnChoosePhoto.Click, AddressOf btnChoosePhoto_Click
        AddHandler btnSave.Click, AddressOf btnSave_Click
        AddHandler btnCancel.Click, AddressOf btnCancel_Click
    End Sub

    Private Sub frmLoad(ByVal sender As Object, ByVal e As EventArgs)
        If _id <> "" Then
            Me.Text = "Modifier Employe" : btnSave.Text = "Modifier"
            Dim dt As DataTable = GetDataTable("SELECT * FROM employe WHERE idEmploye=" & _id)
            If dt.Rows.Count > 0 Then
                Dim r As DataRow = dt.Rows(0)
                txtNom.Text = SafeStr(r("nom"))
                txtPrenom.Text = SafeStr(r("prenom"))
                txtPoste.Text = SafeStr(r("poste"))
                txtTel.Text = SafeStr(r("telephone"))
                txtAdresse.Text = SafeStr(r("adresse"))
                If Not System.Convert.IsDBNull(r("dateNaissance")) Then
                    dtpNaissance.Value = System.Convert.ToDateTime(r("dateNaissance"))
                End If
                If Not System.Convert.IsDBNull(r("dateEmbauche")) Then
                    dtpEmbauche.Value = System.Convert.ToDateTime(r("dateEmbauche"))
                End If
                txtSalaire.Text = SafeStr(r("salaire"))
                _photoPath = SafeStr(r("photo"))
                If _photoPath.Length > 0 Then
                    Dim fullPath As String = Application.StartupPath & "\photos\" & _photoPath
                    If File.Exists(fullPath) Then
                        picPhoto.Image = Drawing.Image.FromFile(fullPath)
                    End If
                End If
            End If
        Else
            Me.Text = "Nouvel Employe"
            dtpNaissance.Value = DateTime.Now
            dtpEmbauche.Value = DateTime.Now
        End If
    End Sub

    Private Sub btnChoosePhoto_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim ofd As New OpenFileDialog()
        ofd.Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp"
        If ofd.ShowDialog() = DialogResult.OK Then
            _photoPath = Path.GetFileName(ofd.FileName)
            Dim dest As String = Application.StartupPath & "\photos\"
            Directory.CreateDirectory(dest)
            File.Copy(ofd.FileName, dest & _photoPath, True)
            picPhoto.Image = Drawing.Image.FromFile(ofd.FileName)
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs)
        If Not NotEmpty(txtNom.Text) OrElse Not NotEmpty(txtPrenom.Text) Then
            MessageBox.Show("Nom et Prenom obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return
        End If

        Dim salaire As Object = DBNull.Value
        If txtSalaire.Text.Trim().Length > 0 Then
            Dim sal As Decimal = 0
            If Not Decimal.TryParse(txtSalaire.Text, sal) Then
                MessageBox.Show("Salaire invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return
            End If
            salaire = sal
        End If

        If _id <> "" Then
            ExecuteNonQuery("UPDATE employe SET nom=@n,prenom=@p,poste=@po,telephone=@t,adresse=@a,dateNaissance=@dn,dateEmbauche=@de,salaire=@s,photo=@ph WHERE idEmploye=@id", _
                New OleDbParameter("@n", txtNom.Text), New OleDbParameter("@p", txtPrenom.Text), _
                New OleDbParameter("@po", txtPoste.Text), New OleDbParameter("@t", txtTel.Text), _
                New OleDbParameter("@a", txtAdresse.Text), New OleDbParameter("@dn", dtpNaissance.Value), _
                New OleDbParameter("@de", dtpEmbauche.Value), New OleDbParameter("@s", salaire), _
                New OleDbParameter("@ph", _photoPath), _
                New OleDbParameter("@id", _id))
        Else
            Dim pId As New OleDbParameter("@id", OleDbType.Integer)
            pId.Value = GetNextId("employe", "idEmploye")
            ExecuteNonQuery("INSERT INTO employe (idEmploye,nom,prenom,poste,telephone,adresse,dateNaissance,dateEmbauche,salaire,photo) VALUES (@id,@n,@p,@po,@t,@a,@dn,@de,@s,@ph)", _
                pId, _
                New OleDbParameter("@n", txtNom.Text), New OleDbParameter("@p", txtPrenom.Text), _
                New OleDbParameter("@po", txtPoste.Text), New OleDbParameter("@t", txtTel.Text), _
                New OleDbParameter("@a", txtAdresse.Text), New OleDbParameter("@dn", dtpNaissance.Value), _
                New OleDbParameter("@de", dtpEmbauche.Value), New OleDbParameter("@s", salaire), _
                New OleDbParameter("@ph", _photoPath))
        End If
        MessageBox.Show("Operation reussie !", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.DialogResult = DialogResult.OK : Me.Close()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.DialogResult = DialogResult.Cancel : Me.Close()
    End Sub
End Class
