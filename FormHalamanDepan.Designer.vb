<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormHalamanDepan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        PanelHeader = New Panel()
        txtKataSandi = New TextBox()
        txtNamaPengguna = New TextBox()
        LabelNamaLengkap = New Label()
        PictureBoxRole = New PictureBox()
        btnLogin = New Button()
        LabelTanggalDanWaktu = New Label()
        LabelNamaDanRole = New Label()
        Label1 = New Label()
        PictureBox2 = New PictureBox()
        PanelSidebar = New Panel()
        PanelLblKatalogBuku = New Panel()
        pbKatalogBuku = New PictureBox()
        lblKatalogBuku = New Label()
        PanelLblSiklusBuku = New Panel()
        pbSiklusBuku = New PictureBox()
        lblSiklusBuku = New Label()
        PanelLblDaftarKunjungan = New Panel()
        pbDaftarKunjungan = New PictureBox()
        lblDaftarKunjungan = New Label()
        PanelLblKeanggotaan = New Panel()
        pbKeanggotaan = New PictureBox()
        lblKeanggotaan = New Label()
        PanelLblBeranda = New Panel()
        pbBeranda = New PictureBox()
        lblBeranda = New Label()
        PanelKonten = New Panel()
        TimerJam = New Timer(components)
        PanelBody = New Panel()
        dropdownUser = New ContextMenuStrip(components)
        TambahUserToolStripMenuItem = New ToolStripMenuItem()
        LogoutToolStripMenuItem = New ToolStripMenuItem()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        PanelSubMenuSiklusBuku = New Panel()
        lblSubMenuPengembalian = New Label()
        lblSubMenuPeminjaman = New Label()
        PanelHeader.SuspendLayout()
        CType(PictureBoxRole, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        PanelSidebar.SuspendLayout()
        PanelLblKatalogBuku.SuspendLayout()
        CType(pbKatalogBuku, ComponentModel.ISupportInitialize).BeginInit()
        PanelLblSiklusBuku.SuspendLayout()
        CType(pbSiklusBuku, ComponentModel.ISupportInitialize).BeginInit()
        PanelLblDaftarKunjungan.SuspendLayout()
        CType(pbDaftarKunjungan, ComponentModel.ISupportInitialize).BeginInit()
        PanelLblKeanggotaan.SuspendLayout()
        CType(pbKeanggotaan, ComponentModel.ISupportInitialize).BeginInit()
        PanelLblBeranda.SuspendLayout()
        CType(pbBeranda, ComponentModel.ISupportInitialize).BeginInit()
        PanelBody.SuspendLayout()
        dropdownUser.SuspendLayout()
        FlowLayoutPanel1.SuspendLayout()
        PanelSubMenuSiklusBuku.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelHeader
        ' 
        PanelHeader.BackColor = Color.FromArgb(CByte(13), CByte(49), CByte(95))
        PanelHeader.Controls.Add(txtKataSandi)
        PanelHeader.Controls.Add(txtNamaPengguna)
        PanelHeader.Controls.Add(LabelNamaLengkap)
        PanelHeader.Controls.Add(PictureBoxRole)
        PanelHeader.Controls.Add(btnLogin)
        PanelHeader.Controls.Add(LabelTanggalDanWaktu)
        PanelHeader.Controls.Add(LabelNamaDanRole)
        PanelHeader.Controls.Add(Label1)
        PanelHeader.Controls.Add(PictureBox2)
        PanelHeader.Dock = DockStyle.Top
        PanelHeader.Location = New Point(0, 0)
        PanelHeader.Name = "PanelHeader"
        PanelHeader.Size = New Size(1062, 125)
        PanelHeader.TabIndex = 0
        ' 
        ' txtKataSandi
        ' 
        txtKataSandi.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtKataSandi.ForeColor = SystemColors.ScrollBar
        txtKataSandi.Location = New Point(473, 46)
        txtKataSandi.Name = "txtKataSandi"
        txtKataSandi.Size = New Size(207, 27)
        txtKataSandi.TabIndex = 8
        txtKataSandi.Text = "Kata Sandi"
        ' 
        ' txtNamaPengguna
        ' 
        txtNamaPengguna.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtNamaPengguna.ForeColor = SystemColors.ScrollBar
        txtNamaPengguna.Location = New Point(248, 46)
        txtNamaPengguna.Name = "txtNamaPengguna"
        txtNamaPengguna.Size = New Size(207, 27)
        txtNamaPengguna.TabIndex = 8
        txtNamaPengguna.Text = "Nama Pengguna"
        ' 
        ' LabelNamaLengkap
        ' 
        LabelNamaLengkap.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        LabelNamaLengkap.AutoSize = True
        LabelNamaLengkap.Font = New Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelNamaLengkap.ForeColor = SystemColors.Window
        LabelNamaLengkap.Location = New Point(879, 46)
        LabelNamaLengkap.MinimumSize = New Size(120, 24)
        LabelNamaLengkap.Name = "LabelNamaLengkap"
        LabelNamaLengkap.Size = New Size(120, 24)
        LabelNamaLengkap.TabIndex = 7
        LabelNamaLengkap.Text = "Nama User"
        ' 
        ' PictureBoxRole
        ' 
        PictureBoxRole.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        PictureBoxRole.Cursor = Cursors.Hand
        PictureBoxRole.Location = New Point(814, 31)
        PictureBoxRole.Name = "PictureBoxRole"
        PictureBoxRole.Size = New Size(62, 62)
        PictureBoxRole.SizeMode = PictureBoxSizeMode.Zoom
        PictureBoxRole.TabIndex = 6
        PictureBoxRole.TabStop = False
        ' 
        ' btnLogin
        ' 
        btnLogin.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnLogin.Cursor = Cursors.Hand
        btnLogin.Location = New Point(696, 46)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(94, 27)
        btnLogin.TabIndex = 5
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' LabelTanggalDanWaktu
        ' 
        LabelTanggalDanWaktu.AutoSize = True
        LabelTanggalDanWaktu.Font = New Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelTanggalDanWaktu.ForeColor = SystemColors.Window
        LabelTanggalDanWaktu.Location = New Point(244, 82)
        LabelTanggalDanWaktu.Name = "LabelTanggalDanWaktu"
        LabelTanggalDanWaktu.Size = New Size(207, 24)
        LabelTanggalDanWaktu.TabIndex = 4
        LabelTanggalDanWaktu.Text = "Tanggal dan Waktu"
        ' 
        ' LabelNamaDanRole
        ' 
        LabelNamaDanRole.AutoSize = True
        LabelNamaDanRole.Font = New Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelNamaDanRole.ForeColor = SystemColors.ScrollBar
        LabelNamaDanRole.Location = New Point(251, 46)
        LabelNamaDanRole.Name = "LabelNamaDanRole"
        LabelNamaDanRole.Size = New Size(223, 21)
        LabelNamaDanRole.TabIndex = 3
        LabelNamaDanRole.Text = "Selamat Datang, (ROLE)!"
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.HighlightText
        Label1.Location = New Point(21, 78)
        Label1.Name = "Label1"
        Label1.Size = New Size(201, 25)
        Label1.TabIndex = 2
        Label1.Text = "Perpustakaan Kita"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Anchor = AnchorStyles.Left
        PictureBox2.Image = My.Resources.Resources.Logo_Perpus_Minimalis___Putih
        PictureBox2.Location = New Point(57, 0)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(115, 115)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 1
        PictureBox2.TabStop = False
        ' 
        ' PanelSidebar
        ' 
        PanelSidebar.AutoScroll = True
        PanelSidebar.BackColor = SystemColors.Control
        PanelSidebar.Controls.Add(FlowLayoutPanel1)
        PanelSidebar.Dock = DockStyle.Left
        PanelSidebar.Location = New Point(0, 0)
        PanelSidebar.Name = "PanelSidebar"
        PanelSidebar.Size = New Size(247, 436)
        PanelSidebar.TabIndex = 1
        ' 
        ' PanelLblKatalogBuku
        ' 
        PanelLblKatalogBuku.BorderStyle = BorderStyle.FixedSingle
        PanelLblKatalogBuku.Controls.Add(pbKatalogBuku)
        PanelLblKatalogBuku.Controls.Add(lblKatalogBuku)
        PanelLblKatalogBuku.Dock = DockStyle.Top
        PanelLblKatalogBuku.Location = New Point(3, 322)
        PanelLblKatalogBuku.Name = "PanelLblKatalogBuku"
        PanelLblKatalogBuku.Size = New Size(262, 54)
        PanelLblKatalogBuku.TabIndex = 7
        ' 
        ' pbKatalogBuku
        ' 
        pbKatalogBuku.BorderStyle = BorderStyle.FixedSingle
        pbKatalogBuku.Cursor = Cursors.Hand
        pbKatalogBuku.Image = My.Resources.Resources.hitamBookRibbonIcon
        pbKatalogBuku.Location = New Point(23, 8)
        pbKatalogBuku.Name = "pbKatalogBuku"
        pbKatalogBuku.Size = New Size(40, 36)
        pbKatalogBuku.SizeMode = PictureBoxSizeMode.Zoom
        pbKatalogBuku.TabIndex = 0
        pbKatalogBuku.TabStop = False
        ' 
        ' lblKatalogBuku
        ' 
        lblKatalogBuku.Cursor = Cursors.Hand
        lblKatalogBuku.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        lblKatalogBuku.ForeColor = SystemColors.ControlText
        lblKatalogBuku.Location = New Point(0, 0)
        lblKatalogBuku.Name = "lblKatalogBuku"
        lblKatalogBuku.Padding = New Padding(20, 0, 0, 0)
        lblKatalogBuku.Size = New Size(245, 52)
        lblKatalogBuku.TabIndex = 2
        lblKatalogBuku.Text = "Katalog Buku"
        lblKatalogBuku.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PanelLblSiklusBuku
        ' 
        PanelLblSiklusBuku.BorderStyle = BorderStyle.FixedSingle
        PanelLblSiklusBuku.Controls.Add(pbSiklusBuku)
        PanelLblSiklusBuku.Controls.Add(lblSiklusBuku)
        PanelLblSiklusBuku.Dock = DockStyle.Top
        PanelLblSiklusBuku.Location = New Point(3, 201)
        PanelLblSiklusBuku.Name = "PanelLblSiklusBuku"
        PanelLblSiklusBuku.Size = New Size(262, 54)
        PanelLblSiklusBuku.TabIndex = 6
        ' 
        ' pbSiklusBuku
        ' 
        pbSiklusBuku.Cursor = Cursors.Hand
        pbSiklusBuku.Image = My.Resources.Resources.hitamSiklusBukuIcon
        pbSiklusBuku.Location = New Point(23, 8)
        pbSiklusBuku.Name = "pbSiklusBuku"
        pbSiklusBuku.Size = New Size(40, 36)
        pbSiklusBuku.SizeMode = PictureBoxSizeMode.Zoom
        pbSiklusBuku.TabIndex = 0
        pbSiklusBuku.TabStop = False
        ' 
        ' lblSiklusBuku
        ' 
        lblSiklusBuku.Cursor = Cursors.Hand
        lblSiklusBuku.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSiklusBuku.Location = New Point(0, 0)
        lblSiklusBuku.Name = "lblSiklusBuku"
        lblSiklusBuku.Padding = New Padding(3, 0, 0, 0)
        lblSiklusBuku.Size = New Size(245, 52)
        lblSiklusBuku.TabIndex = 1
        lblSiklusBuku.Text = "Siklus Buku"
        lblSiklusBuku.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PanelLblDaftarKunjungan
        ' 
        PanelLblDaftarKunjungan.BorderStyle = BorderStyle.FixedSingle
        PanelLblDaftarKunjungan.Controls.Add(pbDaftarKunjungan)
        PanelLblDaftarKunjungan.Controls.Add(lblDaftarKunjungan)
        PanelLblDaftarKunjungan.Dock = DockStyle.Top
        PanelLblDaftarKunjungan.Location = New Point(3, 135)
        PanelLblDaftarKunjungan.Name = "PanelLblDaftarKunjungan"
        PanelLblDaftarKunjungan.Size = New Size(262, 60)
        PanelLblDaftarKunjungan.TabIndex = 5
        ' 
        ' pbDaftarKunjungan
        ' 
        pbDaftarKunjungan.BackColor = Color.Transparent
        pbDaftarKunjungan.Image = My.Resources.Resources.hitamAssignmentIcon
        pbDaftarKunjungan.Location = New Point(21, 12)
        pbDaftarKunjungan.Name = "pbDaftarKunjungan"
        pbDaftarKunjungan.Size = New Size(40, 36)
        pbDaftarKunjungan.SizeMode = PictureBoxSizeMode.Zoom
        pbDaftarKunjungan.TabIndex = 1
        pbDaftarKunjungan.TabStop = False
        ' 
        ' lblDaftarKunjungan
        ' 
        lblDaftarKunjungan.Cursor = Cursors.Hand
        lblDaftarKunjungan.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        lblDaftarKunjungan.ForeColor = SystemColors.ControlText
        lblDaftarKunjungan.Location = New Point(0, 0)
        lblDaftarKunjungan.Name = "lblDaftarKunjungan"
        lblDaftarKunjungan.Padding = New Padding(50, 0, 0, 0)
        lblDaftarKunjungan.Size = New Size(245, 58)
        lblDaftarKunjungan.TabIndex = 2
        lblDaftarKunjungan.Text = "Daftar Kunjungan"
        lblDaftarKunjungan.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PanelLblKeanggotaan
        ' 
        PanelLblKeanggotaan.BorderStyle = BorderStyle.FixedSingle
        PanelLblKeanggotaan.Controls.Add(pbKeanggotaan)
        PanelLblKeanggotaan.Controls.Add(lblKeanggotaan)
        PanelLblKeanggotaan.Dock = DockStyle.Top
        PanelLblKeanggotaan.Location = New Point(3, 69)
        PanelLblKeanggotaan.Name = "PanelLblKeanggotaan"
        PanelLblKeanggotaan.Size = New Size(262, 60)
        PanelLblKeanggotaan.TabIndex = 4
        ' 
        ' pbKeanggotaan
        ' 
        pbKeanggotaan.BackColor = Color.Transparent
        pbKeanggotaan.Image = My.Resources.Resources.hitamGroupsIcon
        pbKeanggotaan.Location = New Point(21, 9)
        pbKeanggotaan.Name = "pbKeanggotaan"
        pbKeanggotaan.Size = New Size(40, 40)
        pbKeanggotaan.SizeMode = PictureBoxSizeMode.Zoom
        pbKeanggotaan.TabIndex = 1
        pbKeanggotaan.TabStop = False
        ' 
        ' lblKeanggotaan
        ' 
        lblKeanggotaan.Cursor = Cursors.Hand
        lblKeanggotaan.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        lblKeanggotaan.ForeColor = SystemColors.ControlText
        lblKeanggotaan.Location = New Point(0, 0)
        lblKeanggotaan.Name = "lblKeanggotaan"
        lblKeanggotaan.Padding = New Padding(13, 0, 0, 0)
        lblKeanggotaan.Size = New Size(245, 58)
        lblKeanggotaan.TabIndex = 2
        lblKeanggotaan.Text = "Keanggotaan"
        lblKeanggotaan.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PanelLblBeranda
        ' 
        PanelLblBeranda.BackColor = SystemColors.Control
        PanelLblBeranda.BorderStyle = BorderStyle.FixedSingle
        PanelLblBeranda.Controls.Add(pbBeranda)
        PanelLblBeranda.Controls.Add(lblBeranda)
        PanelLblBeranda.Dock = DockStyle.Top
        PanelLblBeranda.Location = New Point(3, 3)
        PanelLblBeranda.Name = "PanelLblBeranda"
        PanelLblBeranda.Size = New Size(262, 60)
        PanelLblBeranda.TabIndex = 3
        ' 
        ' pbBeranda
        ' 
        pbBeranda.BackColor = Color.Transparent
        pbBeranda.Cursor = Cursors.Hand
        pbBeranda.Image = My.Resources.Resources.hitamHomeIcon
        pbBeranda.Location = New Point(21, 8)
        pbBeranda.Name = "pbBeranda"
        pbBeranda.Size = New Size(40, 40)
        pbBeranda.SizeMode = PictureBoxSizeMode.Zoom
        pbBeranda.TabIndex = 1
        pbBeranda.TabStop = False
        ' 
        ' lblBeranda
        ' 
        lblBeranda.Cursor = Cursors.Hand
        lblBeranda.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        lblBeranda.ForeColor = SystemColors.ControlText
        lblBeranda.Location = New Point(0, 0)
        lblBeranda.Name = "lblBeranda"
        lblBeranda.Padding = New Padding(0, 0, 28, 0)
        lblBeranda.Size = New Size(245, 58)
        lblBeranda.TabIndex = 2
        lblBeranda.Text = "Beranda"
        lblBeranda.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PanelKonten
        ' 
        PanelKonten.BackColor = SystemColors.Control
        PanelKonten.Dock = DockStyle.Fill
        PanelKonten.Location = New Point(247, 0)
        PanelKonten.Name = "PanelKonten"
        PanelKonten.Size = New Size(815, 436)
        PanelKonten.TabIndex = 2
        ' 
        ' TimerJam
        ' 
        ' 
        ' PanelBody
        ' 
        PanelBody.Controls.Add(PanelKonten)
        PanelBody.Controls.Add(PanelSidebar)
        PanelBody.Dock = DockStyle.Fill
        PanelBody.Location = New Point(0, 125)
        PanelBody.Name = "PanelBody"
        PanelBody.Size = New Size(1062, 436)
        PanelBody.TabIndex = 8
        ' 
        ' dropdownUser
        ' 
        dropdownUser.ImageScalingSize = New Size(20, 20)
        dropdownUser.Items.AddRange(New ToolStripItem() {TambahUserToolStripMenuItem, LogoutToolStripMenuItem})
        dropdownUser.Name = "ContextMenuStrip1"
        dropdownUser.Size = New Size(164, 52)
        ' 
        ' TambahUserToolStripMenuItem
        ' 
        TambahUserToolStripMenuItem.Name = "TambahUserToolStripMenuItem"
        TambahUserToolStripMenuItem.Size = New Size(163, 24)
        TambahUserToolStripMenuItem.Text = "Tambah User"
        ' 
        ' LogoutToolStripMenuItem
        ' 
        LogoutToolStripMenuItem.Name = "LogoutToolStripMenuItem"
        LogoutToolStripMenuItem.Size = New Size(163, 24)
        LogoutToolStripMenuItem.Text = "Logout"
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.Controls.Add(PanelLblBeranda)
        FlowLayoutPanel1.Controls.Add(PanelLblKeanggotaan)
        FlowLayoutPanel1.Controls.Add(PanelLblDaftarKunjungan)
        FlowLayoutPanel1.Controls.Add(PanelLblSiklusBuku)
        FlowLayoutPanel1.Controls.Add(PanelSubMenuSiklusBuku)
        FlowLayoutPanel1.Controls.Add(PanelLblKatalogBuku)
        FlowLayoutPanel1.Dock = DockStyle.Fill
        FlowLayoutPanel1.Location = New Point(0, 0)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(247, 436)
        FlowLayoutPanel1.TabIndex = 8
        ' 
        ' PanelSubMenuSiklusBuku
        ' 
        PanelSubMenuSiklusBuku.Controls.Add(lblSubMenuPeminjaman)
        PanelSubMenuSiklusBuku.Controls.Add(lblSubMenuPengembalian)
        PanelSubMenuSiklusBuku.Location = New Point(3, 261)
        PanelSubMenuSiklusBuku.Name = "PanelSubMenuSiklusBuku"
        PanelSubMenuSiklusBuku.RightToLeft = RightToLeft.No
        PanelSubMenuSiklusBuku.Size = New Size(250, 55)
        PanelSubMenuSiklusBuku.TabIndex = 8
        PanelSubMenuSiklusBuku.Visible = False
        ' 
        ' lblSubMenuPengembalian
        ' 
        lblSubMenuPengembalian.Dock = DockStyle.Bottom
        lblSubMenuPengembalian.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSubMenuPengembalian.Location = New Point(0, 35)
        lblSubMenuPengembalian.Name = "lblSubMenuPengembalian"
        lblSubMenuPengembalian.Padding = New Padding(90, 0, 0, 0)
        lblSubMenuPengembalian.Size = New Size(250, 20)
        lblSubMenuPengembalian.TabIndex = 0
        lblSubMenuPengembalian.Text = "Pengembalian"
        ' 
        ' lblSubMenuPeminjaman
        ' 
        lblSubMenuPeminjaman.Dock = DockStyle.Top
        lblSubMenuPeminjaman.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSubMenuPeminjaman.Location = New Point(0, 0)
        lblSubMenuPeminjaman.Name = "lblSubMenuPeminjaman"
        lblSubMenuPeminjaman.Padding = New Padding(90, 0, 0, 0)
        lblSubMenuPeminjaman.RightToLeft = RightToLeft.No
        lblSubMenuPeminjaman.Size = New Size(250, 20)
        lblSubMenuPeminjaman.TabIndex = 0
        lblSubMenuPeminjaman.Text = "Peminjaman"
        ' 
        ' FormHalamanDepan
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1062, 561)
        Controls.Add(PanelBody)
        Controls.Add(PanelHeader)
        MaximumSize = New Size(1920, 1080)
        MinimumSize = New Size(1080, 608)
        Name = "FormHalamanDepan"
        Text = "Halaman Depan"
        WindowState = FormWindowState.Maximized
        PanelHeader.ResumeLayout(False)
        PanelHeader.PerformLayout()
        CType(PictureBoxRole, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        PanelSidebar.ResumeLayout(False)
        PanelLblKatalogBuku.ResumeLayout(False)
        CType(pbKatalogBuku, ComponentModel.ISupportInitialize).EndInit()
        PanelLblSiklusBuku.ResumeLayout(False)
        CType(pbSiklusBuku, ComponentModel.ISupportInitialize).EndInit()
        PanelLblDaftarKunjungan.ResumeLayout(False)
        CType(pbDaftarKunjungan, ComponentModel.ISupportInitialize).EndInit()
        PanelLblKeanggotaan.ResumeLayout(False)
        CType(pbKeanggotaan, ComponentModel.ISupportInitialize).EndInit()
        PanelLblBeranda.ResumeLayout(False)
        CType(pbBeranda, ComponentModel.ISupportInitialize).EndInit()
        PanelBody.ResumeLayout(False)
        dropdownUser.ResumeLayout(False)
        FlowLayoutPanel1.ResumeLayout(False)
        PanelSubMenuSiklusBuku.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents PanelHeader As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PanelKonten As Panel
    Friend WithEvents LabelNamaDanRole As Label
    Friend WithEvents lblBeranda As Label
    Friend WithEvents lblDaftarKunjungan As Label
    Friend WithEvents lblKeanggotaan As Label
    Friend WithEvents LabelNamaLengkap As Label
    Friend WithEvents PictureBoxRole As PictureBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents LabelTanggalDanWaktu As Label
    Friend WithEvents txtNamaPengguna As TextBox
    Friend WithEvents txtKataSandi As TextBox
    Friend WithEvents TimerJam As Timer
    Friend WithEvents PanelBody As Panel
    Friend WithEvents pbKeanggotaan As PictureBox
    Friend WithEvents pbDaftarKunjungan As PictureBox
    Friend WithEvents PanelLblBeranda As Panel
    Friend WithEvents pbBeranda As PictureBox
    Friend WithEvents PanelLblDaftarKunjungan As Panel
    Friend WithEvents PanelLblKeanggotaan As Panel
    Friend WithEvents dropdownUser As ContextMenuStrip
    Friend WithEvents TambahUserToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PanelLblKatalogBuku As Panel
    Friend WithEvents pbKatalogBuku As PictureBox
    Friend WithEvents PanelLblSiklusBuku As Panel
    Friend WithEvents pbSiklusBuku As PictureBox
    Friend WithEvents lblKatalogBuku As Label
    Friend WithEvents lblSiklusBuku As Label
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents PanelSubMenuSiklusBuku As Panel
    Friend WithEvents lblSubMenuPeminjaman As Label
    Friend WithEvents lblSubMenuPengembalian As Label
End Class
