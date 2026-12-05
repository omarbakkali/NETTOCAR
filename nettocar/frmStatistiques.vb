Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class frmStatistiques
    Inherits Form

    Private lblAgencesVal As Label
    Private lblClientsVal As Label
    Private lblEmployesVal As Label
    Private lblServicesVal As Label
    Private lblProduitsVal As Label
    Private lblFournisseursVal As Label
    Private lblAlerteVal As Label
    Private lblAlerteTitle As Label
    Private pnlAlerte As Panel
    Private dgvAlerte As DataGridView

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        ' Header
        Dim pnlHeader As New Panel()
        pnlHeader.BackColor = Drawing.Color.FromArgb(136, 14, 79)
        pnlHeader.Dock = DockStyle.Top : pnlHeader.Height = 65
        Dim lblTitle As New Label()
        lblTitle.Text = "TABLEAU DE BORD - STATISTIQUES"
        lblTitle.Font = New Drawing.Font("Segoe UI", 16, Drawing.FontStyle.Bold)
        lblTitle.ForeColor = Drawing.Color.White : lblTitle.AutoSize = True : lblTitle.Location = New Point(220, 18)
        pnlHeader.Controls.Add(lblTitle)

        ' Toolbar
        Dim pnlToolbar As New Panel()
        pnlToolbar.BackColor = Drawing.Color.FromArgb(240, 240, 240)
        pnlToolbar.Dock = DockStyle.Top : pnlToolbar.Height = 44
        Dim btnMenu As New Button() : Dim btnActualiser As New Button()
        StyleToolBtn(btnMenu, Drawing.Color.FromArgb(69, 90, 100))
        btnMenu.Text = "Menu" : btnMenu.Location = New Point(6, 6) : btnMenu.Width = 90
        StyleToolBtn(btnActualiser, Drawing.Color.FromArgb(31, 73, 125))
        btnActualiser.Text = "Actualiser" : btnActualiser.Location = New Point(101, 6) : btnActualiser.Width = 100
        pnlToolbar.Controls.Add(btnMenu) : pnlToolbar.Controls.Add(btnActualiser)

        ' Cards panel
        Dim pnlCards As New Panel()
        pnlCards.BackColor = Drawing.Color.FromArgb(245, 245, 250)
        pnlCards.Dock = DockStyle.Top : pnlCards.Height = 158

        ' Init value labels
        lblAgencesVal = New Label() : lblClientsVal = New Label()
        lblEmployesVal = New Label() : lblServicesVal = New Label()
        lblProduitsVal = New Label() : lblFournisseursVal = New Label()
        lblAlerteVal = New Label() : lblAlerteTitle = New Label()
        pnlAlerte = New Panel()

        Dim cW As Integer = 118 : Dim cH As Integer = 120 : Dim gap As Integer = 10 : Dim sx As Integer = 15

        ' Card 1 - Agences
        Dim p1 As New Panel()
        p1.BackColor = Drawing.Color.FromArgb(31, 73, 125) : p1.Size = New Size(cW, cH) : p1.Location = New Point(sx, 18)
        Dim t1 As New Label() : t1.Text = "AGENCES" : t1.Font = New Drawing.Font("Segoe UI", 7, Drawing.FontStyle.Bold)
        t1.ForeColor = Drawing.Color.FromArgb(210, 230, 255) : t1.AutoSize = True : t1.Location = New Point(6, 8)
        lblAgencesVal.Text = "0" : lblAgencesVal.Font = New Drawing.Font("Segoe UI", 26, Drawing.FontStyle.Bold)
        lblAgencesVal.ForeColor = Drawing.Color.White : lblAgencesVal.AutoSize = True : lblAgencesVal.Location = New Point(6, 28)
        p1.Controls.Add(t1) : p1.Controls.Add(lblAgencesVal) : pnlCards.Controls.Add(p1)

        ' Card 2 - Clients
        Dim p2 As New Panel()
        p2.BackColor = Drawing.Color.FromArgb(0, 150, 136) : p2.Size = New Size(cW, cH) : p2.Location = New Point(sx + (cW + gap), 18)
        Dim t2 As New Label() : t2.Text = "CLIENTS" : t2.Font = New Drawing.Font("Segoe UI", 7, Drawing.FontStyle.Bold)
        t2.ForeColor = Drawing.Color.FromArgb(210, 230, 255) : t2.AutoSize = True : t2.Location = New Point(6, 8)
        lblClientsVal.Text = "0" : lblClientsVal.Font = New Drawing.Font("Segoe UI", 26, Drawing.FontStyle.Bold)
        lblClientsVal.ForeColor = Drawing.Color.White : lblClientsVal.AutoSize = True : lblClientsVal.Location = New Point(6, 28)
        p2.Controls.Add(t2) : p2.Controls.Add(lblClientsVal) : pnlCards.Controls.Add(p2)

        ' Card 3 - Employes
        Dim p3 As New Panel()
        p3.BackColor = Drawing.Color.FromArgb(103, 58, 183) : p3.Size = New Size(cW, cH) : p3.Location = New Point(sx + 2 * (cW + gap), 18)
        Dim t3 As New Label() : t3.Text = "EMPLOYES" : t3.Font = New Drawing.Font("Segoe UI", 7, Drawing.FontStyle.Bold)
        t3.ForeColor = Drawing.Color.FromArgb(210, 230, 255) : t3.AutoSize = True : t3.Location = New Point(6, 8)
        lblEmployesVal.Text = "0" : lblEmployesVal.Font = New Drawing.Font("Segoe UI", 26, Drawing.FontStyle.Bold)
        lblEmployesVal.ForeColor = Drawing.Color.White : lblEmployesVal.AutoSize = True : lblEmployesVal.Location = New Point(6, 28)
        p3.Controls.Add(t3) : p3.Controls.Add(lblEmployesVal) : pnlCards.Controls.Add(p3)

        ' Card 4 - Services
        Dim p4 As New Panel()
        p4.BackColor = Drawing.Color.FromArgb(230, 81, 0) : p4.Size = New Size(cW, cH) : p4.Location = New Point(sx + 3 * (cW + gap), 18)
        Dim t4 As New Label() : t4.Text = "SERVICES" : t4.Font = New Drawing.Font("Segoe UI", 7, Drawing.FontStyle.Bold)
        t4.ForeColor = Drawing.Color.FromArgb(210, 230, 255) : t4.AutoSize = True : t4.Location = New Point(6, 8)
        lblServicesVal.Text = "0" : lblServicesVal.Font = New Drawing.Font("Segoe UI", 26, Drawing.FontStyle.Bold)
        lblServicesVal.ForeColor = Drawing.Color.White : lblServicesVal.AutoSize = True : lblServicesVal.Location = New Point(6, 28)
        p4.Controls.Add(t4) : p4.Controls.Add(lblServicesVal) : pnlCards.Controls.Add(p4)

        ' Card 5 - Produits
        Dim p5 As New Panel()
        p5.BackColor = Drawing.Color.FromArgb(13, 71, 161) : p5.Size = New Size(cW, cH) : p5.Location = New Point(sx + 4 * (cW + gap), 18)
        Dim t5 As New Label() : t5.Text = "PRODUITS" : t5.Font = New Drawing.Font("Segoe UI", 7, Drawing.FontStyle.Bold)
        t5.ForeColor = Drawing.Color.FromArgb(210, 230, 255) : t5.AutoSize = True : t5.Location = New Point(6, 8)
        lblProduitsVal.Text = "0" : lblProduitsVal.Font = New Drawing.Font("Segoe UI", 26, Drawing.FontStyle.Bold)
        lblProduitsVal.ForeColor = Drawing.Color.White : lblProduitsVal.AutoSize = True : lblProduitsVal.Location = New Point(6, 28)
        p5.Controls.Add(t5) : p5.Controls.Add(lblProduitsVal) : pnlCards.Controls.Add(p5)

        ' Card 6 - Fournisseurs
        Dim p6 As New Panel()
        p6.BackColor = Drawing.Color.FromArgb(27, 94, 32) : p6.Size = New Size(cW, cH) : p6.Location = New Point(sx + 5 * (cW + gap), 18)
        Dim t6 As New Label() : t6.Text = "FOURNISSEURS" : t6.Font = New Drawing.Font("Segoe UI", 7, Drawing.FontStyle.Bold)
        t6.ForeColor = Drawing.Color.FromArgb(210, 230, 255) : t6.AutoSize = True : t6.Location = New Point(6, 8)
        lblFournisseursVal.Text = "0" : lblFournisseursVal.Font = New Drawing.Font("Segoe UI", 26, Drawing.FontStyle.Bold)
        lblFournisseursVal.ForeColor = Drawing.Color.White : lblFournisseursVal.AutoSize = True : lblFournisseursVal.Location = New Point(6, 28)
        p6.Controls.Add(t6) : p6.Controls.Add(lblFournisseursVal) : pnlCards.Controls.Add(p6)

        ' Alert card
        pnlAlerte.BackColor = Drawing.Color.FromArgb(183, 28, 28)
        pnlAlerte.Size = New Size(cW + 10, cH) : pnlAlerte.Location = New Point(sx + 6 * (cW + gap), 18)
        lblAlerteTitle.Text = "ALERTE STOCK" : lblAlerteTitle.Font = New Drawing.Font("Segoe UI", 7, Drawing.FontStyle.Bold)
        lblAlerteTitle.ForeColor = Drawing.Color.White : lblAlerteTitle.AutoSize = True : lblAlerteTitle.Location = New Point(5, 8)
        lblAlerteVal.Text = "0" : lblAlerteVal.Font = New Drawing.Font("Segoe UI", 26, Drawing.FontStyle.Bold)
        lblAlerteVal.ForeColor = Drawing.Color.White : lblAlerteVal.AutoSize = True : lblAlerteVal.Location = New Point(6, 28)
        Dim lblSub As New Label()
        lblSub.Text = "produits < 5" : lblSub.Font = New Drawing.Font("Segoe UI", 7, Drawing.FontStyle.Italic)
        lblSub.ForeColor = Drawing.Color.FromArgb(255, 200, 200) : lblSub.AutoSize = True : lblSub.Location = New Point(6, 88)
        pnlAlerte.Controls.Add(lblAlerteTitle) : pnlAlerte.Controls.Add(lblAlerteVal) : pnlAlerte.Controls.Add(lblSub)
        pnlCards.Controls.Add(pnlAlerte)

        ' Section title
        Dim lblSection As New Label()
        lblSection.Text = "Produits en alerte de stock (quantite < 5) :"
        lblSection.Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold)
        lblSection.ForeColor = Drawing.Color.FromArgb(183, 28, 28)
        lblSection.Dock = DockStyle.Top : lblSection.Height = 30
        lblSection.Padding = New Padding(15, 5, 0, 0)

        ' Grid
        dgvAlerte = New DataGridView()
        StyleGrid(dgvAlerte) : dgvAlerte.Dock = DockStyle.Fill

        Me.Text = "NETTOCAR 1.0 - Statistiques"
        Me.ClientSize = New Size(1000, 650)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Drawing.Color.FromArgb(245, 245, 250)
        Me.Controls.Add(dgvAlerte)
        Me.Controls.Add(lblSection)
        Me.Controls.Add(pnlCards)
        Me.Controls.Add(pnlToolbar)
        Me.Controls.Add(pnlHeader)

        AddHandler Me.Load, AddressOf frmLoad
        AddHandler btnMenu.Click, AddressOf btnMenu_Click
        AddHandler btnActualiser.Click, AddressOf btnActualiser_Click
    End Sub

    Private Sub frmLoad(ByVal sender As Object, ByVal e As EventArgs)
        LoadStats()
    End Sub

    Private Sub LoadStats()
        Try
            Dim v As Object

            v = ExecuteScalar("SELECT COUNT(*) FROM agence")
            If v IsNot Nothing AndAlso Not System.Convert.IsDBNull(v) Then lblAgencesVal.Text = System.Convert.ToInt32(v).ToString()

            v = ExecuteScalar("SELECT COUNT(*) FROM client")
            If v IsNot Nothing AndAlso Not System.Convert.IsDBNull(v) Then lblClientsVal.Text = System.Convert.ToInt32(v).ToString()

            v = ExecuteScalar("SELECT COUNT(*) FROM employe")
            If v IsNot Nothing AndAlso Not System.Convert.IsDBNull(v) Then lblEmployesVal.Text = System.Convert.ToInt32(v).ToString()

            v = ExecuteScalar("SELECT COUNT(*) FROM service")
            If v IsNot Nothing AndAlso Not System.Convert.IsDBNull(v) Then lblServicesVal.Text = System.Convert.ToInt32(v).ToString()

            v = ExecuteScalar("SELECT COUNT(*) FROM produit")
            If v IsNot Nothing AndAlso Not System.Convert.IsDBNull(v) Then lblProduitsVal.Text = System.Convert.ToInt32(v).ToString()

            v = ExecuteScalar("SELECT COUNT(*) FROM fournisseur")
            If v IsNot Nothing AndAlso Not System.Convert.IsDBNull(v) Then lblFournisseursVal.Text = System.Convert.ToInt32(v).ToString()

            v = ExecuteScalar("SELECT COUNT(*) FROM produit WHERE quantite < 5")
            Dim nbAlerte As Integer = 0
            If v IsNot Nothing AndAlso Not System.Convert.IsDBNull(v) Then
                nbAlerte = System.Convert.ToInt32(v)
            End If
            lblAlerteVal.Text = nbAlerte.ToString()

            If nbAlerte > 0 Then
                pnlAlerte.BackColor = Drawing.Color.FromArgb(183, 28, 28)
                lblAlerteTitle.Text = "! ALERTE STOCK"
            Else
                pnlAlerte.BackColor = Drawing.Color.FromArgb(27, 94, 32)
                lblAlerteTitle.Text = "STOCK OK"
            End If

            Dim dt As DataTable = GetDataTable("SELECT nomproduit, quantite FROM produit WHERE quantite < 5 ORDER BY quantite")
            dgvAlerte.DataSource = dt
            If dgvAlerte.Columns.Count >= 2 Then
                dgvAlerte.Columns(0).HeaderText = "Produit"
                dgvAlerte.Columns(1).HeaderText = "Quantite"
            End If

            Dim row As DataGridViewRow
            For Each row In dgvAlerte.Rows
                Dim cellVal As Object = row.Cells(1).Value
                If cellVal IsNot Nothing AndAlso Not System.Convert.IsDBNull(cellVal) Then
                    If System.Convert.ToInt32(cellVal) = 0 Then
                        row.DefaultCellStyle.BackColor = Drawing.Color.FromArgb(255, 205, 210)
                    Else
                        row.DefaultCellStyle.BackColor = Drawing.Color.FromArgb(255, 236, 179)
                    End If
                End If
            Next

        Catch ex As Exception
            MessageBox.Show("Erreur stats: " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnMenu_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmMenu() : f.Show() : Me.Close()
    End Sub

    Private Sub btnActualiser_Click(ByVal sender As Object, ByVal e As EventArgs)
        LoadStats()
    End Sub
End Class
