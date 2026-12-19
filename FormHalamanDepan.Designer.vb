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
        DataGridView1 = New DataGridView()
        PanelPintasanGridView = New Panel()
        Button2 = New Button()
        txtPintasanGridView = New TextBox()
        Label12 = New Label()
        Label7 = New Label()
        tlpInformasiStatistik = New TableLayoutPanel()
        PanelInformasiAnggota = New Panel()
        PictureBox7 = New PictureBox()
        PictureBox6 = New PictureBox()
        PictureBox1 = New PictureBox()
        Label5 = New Label()
        PanelInformasiBukuDipinjam = New Panel()
        iconBukuDipinjam = New PictureBox()
        Label4 = New Label()
        PanelInformasiTotalBuku = New Panel()
        PictureBox3 = New PictureBox()
        Label3 = New Label()
        TimerJam = New Timer(components)
        PanelBody = New Panel()
        dropdownUser = New ContextMenuStrip(components)
        TambahUserToolStripMenuItem = New ToolStripMenuItem()
        LogoutToolStripMenuItem = New ToolStripMenuItem()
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
        PanelKonten.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        PanelPintasanGridView.SuspendLayout()
        tlpInformasiStatistik.SuspendLayout()
        PanelInformasiAnggota.SuspendLayout()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        PanelInformasiBukuDipinjam.SuspendLayout()
        CType(iconBukuDipinjam, ComponentModel.ISupportInitialize).BeginInit()
        PanelInformasiTotalBuku.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        PanelBody.SuspendLayout()
        dropdownUser.SuspendLayout()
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
        PanelSidebar.Controls.Add(PanelLblKatalogBuku)
        PanelSidebar.Controls.Add(PanelLblSiklusBuku)
        PanelSidebar.Controls.Add(PanelLblDaftarKunjungan)
        PanelSidebar.Controls.Add(PanelLblKeanggotaan)
        PanelSidebar.Controls.Add(PanelLblBeranda)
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
        PanelLblKatalogBuku.Location = New Point(0, 234)
        PanelLblKatalogBuku.Name = "PanelLblKatalogBuku"
        PanelLblKatalogBuku.Size = New Size(247, 54)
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
        lblKatalogBuku.Dock = DockStyle.Fill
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
        PanelLblSiklusBuku.Location = New Point(0, 180)
        PanelLblSiklusBuku.Name = "PanelLblSiklusBuku"
        PanelLblSiklusBuku.Size = New Size(247, 54)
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
        lblSiklusBuku.Dock = DockStyle.Fill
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
        PanelLblDaftarKunjungan.Location = New Point(0, 120)
        PanelLblDaftarKunjungan.Name = "PanelLblDaftarKunjungan"
        PanelLblDaftarKunjungan.Size = New Size(247, 60)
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
        lblDaftarKunjungan.Dock = DockStyle.Fill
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
        PanelLblKeanggotaan.Location = New Point(0, 60)
        PanelLblKeanggotaan.Name = "PanelLblKeanggotaan"
        PanelLblKeanggotaan.Size = New Size(247, 60)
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
        lblKeanggotaan.Dock = DockStyle.Fill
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
        PanelLblBeranda.Location = New Point(0, 0)
        PanelLblBeranda.Name = "PanelLblBeranda"
        PanelLblBeranda.Size = New Size(247, 60)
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
        lblBeranda.Dock = DockStyle.Fill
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
        PanelKonten.Controls.Add(DataGridView1)
        PanelKonten.Controls.Add(PanelPintasanGridView)
        PanelKonten.Controls.Add(tlpInformasiStatistik)
        PanelKonten.Dock = DockStyle.Fill
        PanelKonten.Location = New Point(247, 0)
        PanelKonten.Name = "PanelKonten"
        PanelKonten.Size = New Size(815, 436)
        PanelKonten.TabIndex = 2
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(0, 254)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(815, 182)
        DataGridView1.TabIndex = 10
        ' 
        ' PanelPintasanGridView
        ' 
        PanelPintasanGridView.BackColor = SystemColors.Control
        PanelPintasanGridView.Controls.Add(Button2)
        PanelPintasanGridView.Controls.Add(txtPintasanGridView)
        PanelPintasanGridView.Controls.Add(Label12)
        PanelPintasanGridView.Controls.Add(Label7)
        PanelPintasanGridView.Dock = DockStyle.Top
        PanelPintasanGridView.Location = New Point(0, 195)
        PanelPintasanGridView.Name = "PanelPintasanGridView"
        PanelPintasanGridView.Size = New Size(815, 59)
        PanelPintasanGridView.TabIndex = 6
        ' 
        ' Button2
        ' 
        Button2.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Button2.Cursor = Cursors.Hand
        Button2.Location = New Point(680, 20)
        Button2.Name = "Button2"
        Button2.Size = New Size(99, 27)
        Button2.TabIndex = 7
        Button2.Text = "Cari"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' txtPintasanGridView
        ' 
        txtPintasanGridView.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        txtPintasanGridView.ForeColor = SystemColors.ScrollBar
        txtPintasanGridView.Location = New Point(280, 18)
        txtPintasanGridView.Name = "txtPintasanGridView"
        txtPintasanGridView.Size = New Size(385, 27)
        txtPintasanGridView.TabIndex = 6
        txtPintasanGridView.Text = "Cari"
        ' 
        ' Label12
        ' 
        Label12.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Label12.AutoSize = True
        Label12.Cursor = Cursors.Hand
        Label12.Location = New Point(150, 21)
        Label12.Name = "Label12"
        Label12.Size = New Size(118, 20)
        Label12.TabIndex = 5
        Label12.Text = "Histori Pinjaman"
        ' 
        ' Label7
        ' 
        Label7.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Label7.AutoSize = True
        Label7.Cursor = Cursors.Hand
        Label7.Location = New Point(10, 21)
        Label7.Name = "Label7"
        Label7.RightToLeft = RightToLeft.No
        Label7.Size = New Size(135, 20)
        Label7.TabIndex = 5
        Label7.Text = "Kunjungan Terakhir"
        ' 
        ' tlpInformasiStatistik
        ' 
        tlpInformasiStatistik.ColumnCount = 3
        tlpInformasiStatistik.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        tlpInformasiStatistik.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        tlpInformasiStatistik.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        tlpInformasiStatistik.Controls.Add(PanelInformasiAnggota, 0, 0)
        tlpInformasiStatistik.Controls.Add(PanelInformasiBukuDipinjam, 2, 0)
        tlpInformasiStatistik.Controls.Add(PanelInformasiTotalBuku, 1, 0)
        tlpInformasiStatistik.Dock = DockStyle.Top
        tlpInformasiStatistik.Location = New Point(0, 0)
        tlpInformasiStatistik.Name = "tlpInformasiStatistik"
        tlpInformasiStatistik.RowCount = 1
        tlpInformasiStatistik.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpInformasiStatistik.Size = New Size(815, 195)
        tlpInformasiStatistik.TabIndex = 9
        ' 
        ' PanelInformasiAnggota
        ' 
        PanelInformasiAnggota.BackColor = Color.DarkGray
        PanelInformasiAnggota.Controls.Add(PictureBox7)
        PanelInformasiAnggota.Controls.Add(PictureBox6)
        PanelInformasiAnggota.Controls.Add(PictureBox1)
        PanelInformasiAnggota.Controls.Add(Label5)
        PanelInformasiAnggota.Dock = DockStyle.Fill
        PanelInformasiAnggota.ForeColor = Color.Black
        PanelInformasiAnggota.Location = New Point(3, 3)
        PanelInformasiAnggota.Name = "PanelInformasiAnggota"
        PanelInformasiAnggota.Size = New Size(265, 189)
        PanelInformasiAnggota.TabIndex = 4
        ' 
        ' PictureBox7
        ' 
        PictureBox7.Image = My.Resources.Resources.groupIcon
        PictureBox7.Location = New Point(-1806, 213)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(40, 40)
        PictureBox7.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox7.TabIndex = 1
        PictureBox7.TabStop = False
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = My.Resources.Resources.groupIcon
        PictureBox6.Location = New Point(-1046, 243)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(40, 40)
        PictureBox6.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox6.TabIndex = 1
        PictureBox6.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.warnaTeamworkIcon
        PictureBox1.Location = New Point(33, 46)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(100, 100)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(33, 11)
        Label5.Name = "Label5"
        Label5.Size = New Size(104, 20)
        Label5.TabIndex = 0
        Label5.Text = "Total Anggota"
        ' 
        ' PanelInformasiBukuDipinjam
        ' 
        PanelInformasiBukuDipinjam.BackColor = Color.DarkGray
        PanelInformasiBukuDipinjam.Controls.Add(iconBukuDipinjam)
        PanelInformasiBukuDipinjam.Controls.Add(Label4)
        PanelInformasiBukuDipinjam.Dock = DockStyle.Fill
        PanelInformasiBukuDipinjam.Location = New Point(545, 3)
        PanelInformasiBukuDipinjam.Name = "PanelInformasiBukuDipinjam"
        PanelInformasiBukuDipinjam.Size = New Size(267, 189)
        PanelInformasiBukuDipinjam.TabIndex = 3
        ' 
        ' iconBukuDipinjam
        ' 
        iconBukuDipinjam.Image = My.Resources.Resources.warnaBorrow
        iconBukuDipinjam.Location = New Point(35, 46)
        iconBukuDipinjam.Name = "iconBukuDipinjam"
        iconBukuDipinjam.Size = New Size(100, 100)
        iconBukuDipinjam.SizeMode = PictureBoxSizeMode.Zoom
        iconBukuDipinjam.TabIndex = 1
        iconBukuDipinjam.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(35, 11)
        Label4.Name = "Label4"
        Label4.Size = New Size(106, 20)
        Label4.TabIndex = 0
        Label4.Text = "Buku Dipinjam"
        ' 
        ' PanelInformasiTotalBuku
        ' 
        PanelInformasiTotalBuku.BackColor = Color.DarkGray
        PanelInformasiTotalBuku.Controls.Add(PictureBox3)
        PanelInformasiTotalBuku.Controls.Add(Label3)
        PanelInformasiTotalBuku.Dock = DockStyle.Fill
        PanelInformasiTotalBuku.Location = New Point(274, 3)
        PanelInformasiTotalBuku.Name = "PanelInformasiTotalBuku"
        PanelInformasiTotalBuku.Size = New Size(265, 189)
        PanelInformasiTotalBuku.TabIndex = 2
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = My.Resources.Resources.warnaBookStack
        PictureBox3.Location = New Point(17, 46)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(100, 100)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 1
        PictureBox3.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(36, 11)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 20)
        Label3.TabIndex = 0
        Label3.Text = "Total Buku"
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
        PanelKonten.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        PanelPintasanGridView.ResumeLayout(False)
        PanelPintasanGridView.PerformLayout()
        tlpInformasiStatistik.ResumeLayout(False)
        PanelInformasiAnggota.ResumeLayout(False)
        PanelInformasiAnggota.PerformLayout()
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        PanelInformasiBukuDipinjam.ResumeLayout(False)
        PanelInformasiBukuDipinjam.PerformLayout()
        CType(iconBukuDipinjam, ComponentModel.ISupportInitialize).EndInit()
        PanelInformasiTotalBuku.ResumeLayout(False)
        PanelInformasiTotalBuku.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        PanelBody.ResumeLayout(False)
        dropdownUser.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents PanelHeader As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PanelKonten As Panel
    Friend WithEvents LabelNamaDanRole As Label
    Friend WithEvents PanelInformasiTotalBuku As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents PanelInformasiAnggota As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents PanelInformasiBukuDipinjam As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents PanelPintasanGridView As Panel
    Friend WithEvents lblBeranda As Label
    Friend WithEvents lblDaftarKunjungan As Label
    Friend WithEvents lblKeanggotaan As Label
    Friend WithEvents LabelNamaLengkap As Label
    Friend WithEvents PictureBoxRole As PictureBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents LabelTanggalDanWaktu As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents txtPintasanGridView As TextBox
    Friend WithEvents txtNamaPengguna As TextBox
    Friend WithEvents txtKataSandi As TextBox
    Friend WithEvents TimerJam As Timer
    Friend WithEvents PanelBody As Panel
    Friend WithEvents tlpInformasiStatistik As TableLayoutPanel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents iconBukuDipinjam As PictureBox
    Friend WithEvents pbKeanggotaan As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents pbDaftarKunjungan As PictureBox
    Friend WithEvents PanelLblBeranda As Panel
    Friend WithEvents pbBeranda As PictureBox
    Friend WithEvents PanelLblDaftarKunjungan As Panel
    Friend WithEvents PanelLblKeanggotaan As Panel
    Friend WithEvents dropdownUser As ContextMenuStrip
    Friend WithEvents TambahUserToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents PanelLblKatalogBuku As Panel
    Friend WithEvents pbKatalogBuku As PictureBox
    Friend WithEvents PanelLblSiklusBuku As Panel
    Friend WithEvents pbSiklusBuku As PictureBox
    Friend WithEvents lblKatalogBuku As Label
    Friend WithEvents lblSiklusBuku As Label
End Class
