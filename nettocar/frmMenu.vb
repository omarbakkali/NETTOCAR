Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class frmMenu
    Inherits Form

    Private pnlHeader As Panel
    Private lblTitle As Label
    Private lblSubtitle As Label
    Private lblDateTime As Label
    Private pnlBody As Panel
    Private btnAgences As Button
    Private btnClients As Button
    Private btnEmployes As Button
    Private btnServices As Button
    Private btnProduits As Button
    Private btnFournisseurs As Button
    Private btnStatistiques As Button
    Private btnQuitter As Button
    Private btnSorties As Button
    Private tmr As Timer

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.pnlHeader = New Panel()
        Me.lblTitle = New Label()
        Me.lblSubtitle = New Label()
        Me.lblDateTime = New Label()
        Me.pnlBody = New Panel()
        Me.btnAgences = New Button()
        Me.btnClients = New Button()
        Me.btnEmployes = New Button()
        Me.btnServices = New Button()
        Me.btnProduits = New Button()
        Me.btnFournisseurs = New Button()
        Me.btnStatistiques = New Button()
        Me.btnQuitter = New Button()
        Me.btnSorties = New Button()
        Me.tmr = New Timer()

        ' ── Header ───────────────────────────────────────────────────
        Me.pnlHeader.BackColor = Drawing.Color.FromArgb(31, 73, 125)
        Me.pnlHeader.Dock = DockStyle.Top
        Me.pnlHeader.Height = 90

        Me.lblTitle.Text = "NETTOCAR 1.0"
        Me.lblTitle.Font = New Drawing.Font("Segoe UI", 22, Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = Drawing.Color.White
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Location = New Point(290, 8)

        Me.lblSubtitle.Text = "Systeme de Gestion d'Agences de Lavage Auto"
        Me.lblSubtitle.Font = New Drawing.Font("Segoe UI", 9, Drawing.FontStyle.Italic)
        Me.lblSubtitle.ForeColor = Drawing.Color.FromArgb(200, 220, 255)
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.Location = New Point(295, 55)

        Me.lblDateTime.Text = ""
        Me.lblDateTime.Font = New Drawing.Font("Segoe UI", 9)
        Me.lblDateTime.ForeColor = Drawing.Color.White
        Me.lblDateTime.AutoSize = True
        Me.lblDateTime.Location = New Point(295, 72)

        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Controls.Add(Me.lblSubtitle)
        Me.pnlHeader.Controls.Add(Me.lblDateTime)

        ' ── Body ─────────────────────────────────────────────────────
        Me.pnlBody.BackColor = Drawing.Color.WhiteSmoke
        Me.pnlBody.Dock = DockStyle.Fill

        ' ── Button: Agences ──────────────────────────────────────────
        Me.btnAgences.Text = "Agences"
        Me.btnAgences.Location = New Point(60, 60)
        Me.btnAgences.Size = New Size(160, 65)
        Me.btnAgences.BackColor = Drawing.Color.FromArgb(31, 73, 125)
        Me.btnAgences.ForeColor = Drawing.Color.White
        Me.btnAgences.Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold)
        Me.btnAgences.FlatStyle = FlatStyle.Flat
        Me.btnAgences.FlatAppearance.BorderSize = 0
        Me.btnAgences.Cursor = Cursors.Hand

        ' ── Button: Clients ──────────────────────────────────────────
        Me.btnClients.Text = "Clients"
        Me.btnClients.Location = New Point(240, 60)
        Me.btnClients.Size = New Size(160, 65)
        Me.btnClients.BackColor = Drawing.Color.FromArgb(0, 150, 136)
        Me.btnClients.ForeColor = Drawing.Color.White
        Me.btnClients.Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold)
        Me.btnClients.FlatStyle = FlatStyle.Flat
        Me.btnClients.FlatAppearance.BorderSize = 0
        Me.btnClients.Cursor = Cursors.Hand

        ' ── Button: Employes ─────────────────────────────────────────
        Me.btnEmployes.Text = "Employes"
        Me.btnEmployes.Location = New Point(420, 60)
        Me.btnEmployes.Size = New Size(160, 65)
        Me.btnEmployes.BackColor = Drawing.Color.FromArgb(103, 58, 183)
        Me.btnEmployes.ForeColor = Drawing.Color.White
        Me.btnEmployes.Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold)
        Me.btnEmployes.FlatStyle = FlatStyle.Flat
        Me.btnEmployes.FlatAppearance.BorderSize = 0
        Me.btnEmployes.Cursor = Cursors.Hand

        ' ── Button: Services ─────────────────────────────────────────
        Me.btnServices.Text = "Services"
        Me.btnServices.Location = New Point(600, 60)
        Me.btnServices.Size = New Size(160, 65)
        Me.btnServices.BackColor = Drawing.Color.FromArgb(230, 81, 0)
        Me.btnServices.ForeColor = Drawing.Color.White
        Me.btnServices.Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold)
        Me.btnServices.FlatStyle = FlatStyle.Flat
        Me.btnServices.FlatAppearance.BorderSize = 0
        Me.btnServices.Cursor = Cursors.Hand

        ' ── Button: Produits ─────────────────────────────────────────
        Me.btnProduits.Text = "Produits"
        Me.btnProduits.Location = New Point(60, 145)
        Me.btnProduits.Size = New Size(160, 65)
        Me.btnProduits.BackColor = Drawing.Color.FromArgb(13, 71, 161)
        Me.btnProduits.ForeColor = Drawing.Color.White
        Me.btnProduits.Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold)
        Me.btnProduits.FlatStyle = FlatStyle.Flat
        Me.btnProduits.FlatAppearance.BorderSize = 0
        Me.btnProduits.Cursor = Cursors.Hand

        ' ── Button: Fournisseurs ──────────────────────────────────────
        Me.btnFournisseurs.Text = "Fournisseurs"
        Me.btnFournisseurs.Location = New Point(240, 145)
        Me.btnFournisseurs.Size = New Size(160, 65)
        Me.btnFournisseurs.BackColor = Drawing.Color.FromArgb(27, 94, 32)
        Me.btnFournisseurs.ForeColor = Drawing.Color.White
        Me.btnFournisseurs.Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold)
        Me.btnFournisseurs.FlatStyle = FlatStyle.Flat
        Me.btnFournisseurs.FlatAppearance.BorderSize = 0
        Me.btnFournisseurs.Cursor = Cursors.Hand

        ' ── Button: Statistiques ──────────────────────────────────────
        Me.btnStatistiques.Text = "Statistiques"
        Me.btnStatistiques.Location = New Point(420, 145)
        Me.btnStatistiques.Size = New Size(160, 65)
        Me.btnStatistiques.BackColor = Drawing.Color.FromArgb(136, 14, 79)
        Me.btnStatistiques.ForeColor = Drawing.Color.White
        Me.btnStatistiques.Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold)
        Me.btnStatistiques.FlatStyle = FlatStyle.Flat
        Me.btnStatistiques.FlatAppearance.BorderSize = 0
        Me.btnStatistiques.Cursor = Cursors.Hand

        ' ── Button: Quitter ───────────────────────────────────────────
        Me.btnQuitter.Text = "Quitter"
        Me.btnQuitter.Location = New Point(600, 145)
        Me.btnQuitter.Size = New Size(160, 65)
        Me.btnQuitter.BackColor = Drawing.Color.FromArgb(183, 28, 28)
        Me.btnQuitter.ForeColor = Drawing.Color.White
        Me.btnQuitter.Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold)
        Me.btnQuitter.FlatStyle = FlatStyle.Flat
        Me.btnQuitter.FlatAppearance.BorderSize = 0
        Me.btnQuitter.Cursor = Cursors.Hand

        ' ── Button: Sorties en Stock ──────────────────────────────────
        Me.btnSorties.Text = "Sorties Stock"
        Me.btnSorties.Location = New Point(600, 230)
        Me.btnSorties.Size = New Size(160, 65)
        Me.btnSorties.BackColor = Drawing.Color.FromArgb(74, 20, 140)
        Me.btnSorties.ForeColor = Drawing.Color.White
        Me.btnSorties.Font = New Drawing.Font("Segoe UI", 11, Drawing.FontStyle.Bold)
        Me.btnSorties.FlatStyle = FlatStyle.Flat
        Me.btnSorties.FlatAppearance.BorderSize = 0
        Me.btnSorties.Cursor = Cursors.Hand

        Me.pnlBody.Controls.Add(Me.btnAgences)
        Me.pnlBody.Controls.Add(Me.btnClients)
        Me.pnlBody.Controls.Add(Me.btnEmployes)
        Me.pnlBody.Controls.Add(Me.btnServices)
        Me.pnlBody.Controls.Add(Me.btnProduits)
        Me.pnlBody.Controls.Add(Me.btnFournisseurs)
        Me.pnlBody.Controls.Add(Me.btnStatistiques)
        Me.pnlBody.Controls.Add(Me.btnQuitter)
        Me.pnlBody.Controls.Add(Me.btnSorties)

        ' ── Timer ─────────────────────────────────────────────────────
        Me.tmr.Interval = 1000
        Me.tmr.Enabled = True

        ' ── Form ──────────────────────────────────────────────────────
        Me.Text = "NETTOCAR 1.0"
        Me.ClientSize = New Size(900, 580)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Controls.Add(Me.pnlBody)
        Me.Controls.Add(Me.pnlHeader)

        AddHandler Me.Load, AddressOf frmMenu_Load
        AddHandler Me.tmr.Tick, AddressOf tmr_Tick
        AddHandler Me.btnAgences.Click, AddressOf btnAgences_Click
        AddHandler Me.btnClients.Click, AddressOf btnClients_Click
        AddHandler Me.btnEmployes.Click, AddressOf btnEmployes_Click
        AddHandler Me.btnServices.Click, AddressOf btnServices_Click
        AddHandler Me.btnProduits.Click, AddressOf btnProduits_Click
        AddHandler Me.btnFournisseurs.Click, AddressOf btnFournisseurs_Click
        AddHandler Me.btnStatistiques.Click, AddressOf btnStatistiques_Click
        AddHandler Me.btnQuitter.Click, AddressOf btnQuitter_Click
        AddHandler Me.btnSorties.Click, AddressOf btnSorties_Click
    End Sub

    Private Sub UpdateClock()
        Dim n As DateTime = DateTime.Now
        lblDateTime.Text = "Le " & n.ToString("dd/MM/yyyy") & "   " & n.ToString("HH:mm:ss")
    End Sub

    Private Sub frmMenu_Load(ByVal sender As Object, ByVal e As EventArgs)
        UpdateClock()
    End Sub

    Private Sub tmr_Tick(ByVal sender As Object, ByVal e As EventArgs)
        UpdateClock()
    End Sub

    Private Sub btnAgences_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmAgences() : f.Show() : Me.Hide()
    End Sub

    Private Sub btnClients_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmClients() : f.Show() : Me.Hide()
    End Sub

    Private Sub btnEmployes_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmEmployes() : f.Show() : Me.Hide()
    End Sub

    Private Sub btnServices_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmServices() : f.Show() : Me.Hide()
    End Sub

    Private Sub btnProduits_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmProduits() : f.Show() : Me.Hide()
    End Sub

    Private Sub btnFournisseurs_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmFournisseurs() : f.Show() : Me.Hide()
    End Sub

    Private Sub btnStatistiques_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmStatistiques() : f.Show() : Me.Hide()
    End Sub

    Private Sub btnSorties_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim f As New frmSorties() : f.Show() : Me.Hide()
    End Sub

    Private Sub btnQuitter_Click(ByVal sender As Object, ByVal e As EventArgs)
        If MessageBox.Show("Voulez-vous vraiment quitter NETTOCAR 1.0 ?", "Confirmation", _
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

End Class
