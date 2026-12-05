Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data.OleDb

Public Class frmAgenceDetail
    Inherits Form

    Private _id As String
    Private txtNom As TextBox
    Private txtAdresse As TextBox
    Private txtTel As TextBox
    Private txtResponsable As TextBox
    Private btnSave As Button
    Private btnCancel As Button

    Public Sub New(ByVal id As String)
        _id = id
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.BackColor = Drawing.Color.White
        Me.ClientSize = New Size(430, 285)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent

        txtNom = New TextBox()
        txtAdresse = New TextBox()
        txtTel = New TextBox()
        txtResponsable = New TextBox()
        btnSave = New Button()
        btnCancel = New Button()

        Dim lf As New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Bold)
        Dim tf As New Drawing.Font("Segoe UI", 10)

        Dim lbl1 As New Label()
        lbl1.Text = "NOM" : lbl1.Font = lf : lbl1.AutoSize = True : lbl1.Location = New Point(20, 26)
        txtNom.Font = tf : txtNom.Location = New Point(140, 20) : txtNom.Size = New Size(260, 28)

        Dim lbl2 As New Label()
        lbl2.Text = "ADRESSE" : lbl2.Font = lf : lbl2.AutoSize = True : lbl2.Location = New Point(20, 70)
        txtAdresse.Font = tf : txtAdresse.Location = New Point(140, 64) : txtAdresse.Size = New Size(260, 28)

        Dim lbl3 As New Label()
        lbl3.Text = "TELEPHONE" : lbl3.Font = lf : lbl3.AutoSize = True : lbl3.Location = New Point(20, 114)
        txtTel.Font = tf : txtTel.Location = New Point(140, 108) : txtTel.Size = New Size(260, 28)

        Dim lbl4 As New Label()
        lbl4.Text = "RESPONSABLE" : lbl4.Font = lf : lbl4.AutoSize = True : lbl4.Location = New Point(20, 158)
        txtResponsable.Font = tf : txtResponsable.Location = New Point(140, 152) : txtResponsable.Size = New Size(260, 28)

        StyleToolBtn(btnSave, Drawing.Color.FromArgb(183, 28, 28))
        btnSave.Text = "Enregistrer" : btnSave.Location = New Point(205, 230) : btnSave.Size = New Size(120, 35)

        StyleToolBtn(btnCancel, Drawing.Color.FromArgb(69, 90, 100))
        btnCancel.Text = "Annuler" : btnCancel.Location = New Point(55, 230) : btnCancel.Size = New Size(110, 35)

        Me.Controls.Add(lbl1) : Me.Controls.Add(txtNom)
        Me.Controls.Add(lbl2) : Me.Controls.Add(txtAdresse)
        Me.Controls.Add(lbl3) : Me.Controls.Add(txtTel)
        Me.Controls.Add(lbl4) : Me.Controls.Add(txtResponsable)
        Me.Controls.Add(btnSave) : Me.Controls.Add(btnCancel)

        AddHandler Me.Load, AddressOf frmLoad
        AddHandler btnSave.Click, AddressOf btnSave_Click
        AddHandler btnCancel.Click, AddressOf btnCancel_Click
    End Sub

    Private Sub frmLoad(ByVal sender As Object, ByVal e As EventArgs)
        If _id <> "" Then
            Me.Text = "NETTOCAR - Modifier Agence"
            btnSave.Text = "Modifier"
            Dim dt As DataTable = GetDataTable("SELECT * FROM agence WHERE idagence='" & _id & "'")
            If dt.Rows.Count > 0 Then
                Dim r As DataRow = dt.Rows(0)
                txtNom.Text = SafeStr(r("nomagence"))
                txtAdresse.Text = SafeStr(r("adresse"))
                txtTel.Text = SafeStr(r("tel"))
                txtResponsable.Text = SafeStr(r("responsable"))
            End If
        Else
            Me.Text = "NETTOCAR - Nouvelle Agence"
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs)
        If Not NotEmpty(txtNom.Text) OrElse Not NotEmpty(txtTel.Text) Then
            MessageBox.Show("Nom et Telephone obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If _id <> "" Then
            ExecuteNonQuery("UPDATE agence SET nomagence=@n, adresse=@a, tel=@t, responsable=@r WHERE idagence=@id", _
                New OleDbParameter("@n", txtNom.Text), _
                New OleDbParameter("@a", txtAdresse.Text), _
                New OleDbParameter("@t", txtTel.Text), _
                New OleDbParameter("@r", txtResponsable.Text), _
                New OleDbParameter("@id", _id))
        Else
            ExecuteNonQuery("INSERT INTO agence (nomagence, adresse, tel, responsable) VALUES (@n, @a, @t, @r)", _
                New OleDbParameter("@n", txtNom.Text), _
                New OleDbParameter("@a", txtAdresse.Text), _
                New OleDbParameter("@t", txtTel.Text), _
                New OleDbParameter("@r", txtResponsable.Text))
        End If
        MessageBox.Show("Operation reussie !", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
