<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Formtambahbuku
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Formtambahbuku))
        pnlContent = New Panel()
        pnlDaftarBuku = New Panel()
        lblDaftarBuku = New Label()
        dgvDaftarBuku = New DataGridView()
        KodeBuku = New DataGridViewTextBoxColumn()
        Judulbuku = New DataGridViewTextBoxColumn()
        Penulis = New DataGridViewTextBoxColumn()
        Penerbit = New DataGridViewTextBoxColumn()
        TahunTerbit = New DataGridViewTextBoxColumn()
        Kategori = New DataGridViewTextBoxColumn()
        Stok = New DataGridViewTextBoxColumn()
        Rak = New DataGridViewTextBoxColumn()
        pnlTambahBuku = New Panel()
        lblStok = New Label()
        lblKategori = New Label()
        lblTahunTerbit = New Label()
        NumericUpDown2 = New NumericUpDown()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        lblTambahBuku = New Label()
        txtKodeBuku = New TextBox()
        txtJudulBuku = New TextBox()
        txtPenulis = New TextBox()
        txtPenerbit = New TextBox()
        btnKembali = New Button()
        ComboBox1 = New ComboBox()
        btnReset = New Button()
        numTahunTerbit = New NumericUpDown()
        btnSimpan = New Button()
        pnlSidebar = New Panel()
        PictureBox1 = New PictureBox()
        btnLogout = New Button()
        btnPengaturan = New Button()
        btnLaporan = New Button()
        btnPeminjaman = New Button()
        btnDataAnggota = New Button()
        btnDataBuku = New Button()
        btnTambahBuku = New Button()
        btnDashboard = New Button()
        lblSlogan = New Label()
        lblNamaPerpus = New Label()
        pnlHeader = New Panel()
        lblHeader = New Label()
        pnlContent.SuspendLayout()
        pnlDaftarBuku.SuspendLayout()
        CType(dgvDaftarBuku, ComponentModel.ISupportInitialize).BeginInit()
        pnlTambahBuku.SuspendLayout()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).BeginInit()
        CType(numTahunTerbit, ComponentModel.ISupportInitialize).BeginInit()
        pnlSidebar.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlContent
        ' 
        pnlContent.AutoScroll = True
        pnlContent.AutoSize = True
        pnlContent.BackColor = Color.White
        pnlContent.BackgroundImageLayout = ImageLayout.Zoom
        pnlContent.Controls.Add(pnlDaftarBuku)
        pnlContent.Controls.Add(pnlTambahBuku)
        pnlContent.Location = New Point(187, 94)
        pnlContent.Margin = New Padding(0)
        pnlContent.Name = "pnlContent"
        pnlContent.Padding = New Padding(15)
        pnlContent.Size = New Size(1449, 604)
        pnlContent.TabIndex = 23
        ' 
        ' pnlDaftarBuku
        ' 
        pnlDaftarBuku.BackColor = Color.White
        pnlDaftarBuku.BorderStyle = BorderStyle.FixedSingle
        pnlDaftarBuku.Controls.Add(lblDaftarBuku)
        pnlDaftarBuku.Controls.Add(dgvDaftarBuku)
        pnlDaftarBuku.Dock = DockStyle.Left
        pnlDaftarBuku.Location = New Point(354, 15)
        pnlDaftarBuku.Name = "pnlDaftarBuku"
        pnlDaftarBuku.Size = New Size(1080, 574)
        pnlDaftarBuku.TabIndex = 28
        ' 
        ' lblDaftarBuku
        ' 
        lblDaftarBuku.AutoSize = True
        lblDaftarBuku.BackColor = Color.White
        lblDaftarBuku.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDaftarBuku.ForeColor = SystemColors.WindowText
        lblDaftarBuku.Location = New Point(17, 7)
        lblDaftarBuku.Name = "lblDaftarBuku"
        lblDaftarBuku.Size = New Size(94, 20)
        lblDaftarBuku.TabIndex = 21
        lblDaftarBuku.Text = "Daftar Buku"
        ' 
        ' dgvDaftarBuku
        ' 
        dgvDaftarBuku.AllowUserToAddRows = False
        dgvDaftarBuku.AllowUserToResizeRows = False
        dgvDaftarBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDaftarBuku.BackgroundColor = Color.White
        dgvDaftarBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDaftarBuku.Columns.AddRange(New DataGridViewColumn() {KodeBuku, Judulbuku, Penulis, Penerbit, TahunTerbit, Kategori, Stok, Rak})
        dgvDaftarBuku.Location = New Point(17, 41)
        dgvDaftarBuku.Margin = New Padding(0)
        dgvDaftarBuku.Name = "dgvDaftarBuku"
        dgvDaftarBuku.ReadOnly = True
        dgvDaftarBuku.RowHeadersVisible = False
        dgvDaftarBuku.RowHeadersWidth = 51
        dgvDaftarBuku.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvDaftarBuku.Size = New Size(1062, 512)
        dgvDaftarBuku.TabIndex = 13
        ' 
        ' KodeBuku
        ' 
        KodeBuku.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        KodeBuku.HeaderText = "Kode Buku"
        KodeBuku.MinimumWidth = 6
        KodeBuku.Name = "KodeBuku"
        KodeBuku.ReadOnly = True
        ' 
        ' Judulbuku
        ' 
        Judulbuku.HeaderText = "Judul Buku"
        Judulbuku.MinimumWidth = 6
        Judulbuku.Name = "Judulbuku"
        Judulbuku.ReadOnly = True
        ' 
        ' Penulis
        ' 
        Penulis.HeaderText = "Penulis"
        Penulis.MinimumWidth = 6
        Penulis.Name = "Penulis"
        Penulis.ReadOnly = True
        ' 
        ' Penerbit
        ' 
        Penerbit.HeaderText = "Penerbit"
        Penerbit.MinimumWidth = 6
        Penerbit.Name = "Penerbit"
        Penerbit.ReadOnly = True
        ' 
        ' TahunTerbit
        ' 
        TahunTerbit.HeaderText = "Tahun Terbit"
        TahunTerbit.MinimumWidth = 6
        TahunTerbit.Name = "TahunTerbit"
        TahunTerbit.ReadOnly = True
        ' 
        ' Kategori
        ' 
        Kategori.HeaderText = "Kategori"
        Kategori.MinimumWidth = 6
        Kategori.Name = "Kategori"
        Kategori.ReadOnly = True
        ' 
        ' Stok
        ' 
        Stok.HeaderText = "Stok"
        Stok.MinimumWidth = 6
        Stok.Name = "Stok"
        Stok.ReadOnly = True
        ' 
        ' Rak
        ' 
        Rak.HeaderText = "Rak"
        Rak.MinimumWidth = 6
        Rak.Name = "Rak"
        Rak.ReadOnly = True
        ' 
        ' pnlTambahBuku
        ' 
        pnlTambahBuku.BackColor = Color.White
        pnlTambahBuku.BorderStyle = BorderStyle.FixedSingle
        pnlTambahBuku.Controls.Add(lblStok)
        pnlTambahBuku.Controls.Add(lblKategori)
        pnlTambahBuku.Controls.Add(lblTahunTerbit)
        pnlTambahBuku.Controls.Add(NumericUpDown2)
        pnlTambahBuku.Controls.Add(Label4)
        pnlTambahBuku.Controls.Add(Label3)
        pnlTambahBuku.Controls.Add(Label2)
        pnlTambahBuku.Controls.Add(Label1)
        pnlTambahBuku.Controls.Add(lblTambahBuku)
        pnlTambahBuku.Controls.Add(txtKodeBuku)
        pnlTambahBuku.Controls.Add(txtJudulBuku)
        pnlTambahBuku.Controls.Add(txtPenulis)
        pnlTambahBuku.Controls.Add(txtPenerbit)
        pnlTambahBuku.Controls.Add(btnKembali)
        pnlTambahBuku.Controls.Add(ComboBox1)
        pnlTambahBuku.Controls.Add(btnReset)
        pnlTambahBuku.Controls.Add(numTahunTerbit)
        pnlTambahBuku.Controls.Add(btnSimpan)
        pnlTambahBuku.Dock = DockStyle.Left
        pnlTambahBuku.Location = New Point(15, 15)
        pnlTambahBuku.Name = "pnlTambahBuku"
        pnlTambahBuku.Size = New Size(339, 574)
        pnlTambahBuku.TabIndex = 23
        ' 
        ' lblStok
        ' 
        lblStok.AutoSize = True
        lblStok.BackColor = Color.White
        lblStok.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStok.ForeColor = SystemColors.WindowText
        lblStok.Location = New Point(14, 242)
        lblStok.Name = "lblStok"
        lblStok.Size = New Size(74, 20)
        lblStok.TabIndex = 20
        lblStok.Text = "Stok Buku"
        ' 
        ' lblKategori
        ' 
        lblKategori.AutoSize = True
        lblKategori.BackColor = Color.White
        lblKategori.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblKategori.ForeColor = SystemColors.WindowText
        lblKategori.Location = New Point(14, 208)
        lblKategori.Name = "lblKategori"
        lblKategori.Size = New Size(66, 20)
        lblKategori.TabIndex = 19
        lblKategori.Text = "Kategori"
        ' 
        ' lblTahunTerbit
        ' 
        lblTahunTerbit.AutoSize = True
        lblTahunTerbit.BackColor = Color.White
        lblTahunTerbit.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTahunTerbit.ForeColor = SystemColors.WindowText
        lblTahunTerbit.Location = New Point(11, 175)
        lblTahunTerbit.Name = "lblTahunTerbit"
        lblTahunTerbit.Size = New Size(89, 20)
        lblTahunTerbit.TabIndex = 18
        lblTahunTerbit.Text = "Tahun Terbit"
        ' 
        ' NumericUpDown2
        ' 
        NumericUpDown2.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        NumericUpDown2.BorderStyle = BorderStyle.FixedSingle
        NumericUpDown2.Location = New Point(104, 240)
        NumericUpDown2.Name = "NumericUpDown2"
        NumericUpDown2.Size = New Size(228, 27)
        NumericUpDown2.TabIndex = 17
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.White
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.WindowText
        Label4.Location = New Point(11, 143)
        Label4.Name = "Label4"
        Label4.Size = New Size(63, 20)
        Label4.TabIndex = 16
        Label4.Text = "Penerbit"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.WindowText
        Label3.Location = New Point(11, 110)
        Label3.Name = "Label3"
        Label3.Size = New Size(54, 20)
        Label3.TabIndex = 15
        Label3.Text = "Penulis"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.White
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.WindowText
        Label2.Location = New Point(11, 76)
        Label2.Name = "Label2"
        Label2.Size = New Size(79, 20)
        Label2.TabIndex = 14
        Label2.Text = "Judul Buku"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.White
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.WindowText
        Label1.Location = New Point(11, 43)
        Label1.Name = "Label1"
        Label1.Size = New Size(80, 20)
        Label1.TabIndex = 13
        Label1.Text = "Kode Buku"
        ' 
        ' lblTambahBuku
        ' 
        lblTambahBuku.AutoSize = True
        lblTambahBuku.BackColor = Color.White
        lblTambahBuku.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTambahBuku.ForeColor = SystemColors.WindowText
        lblTambahBuku.Location = New Point(11, 7)
        lblTambahBuku.Name = "lblTambahBuku"
        lblTambahBuku.Size = New Size(105, 20)
        lblTambahBuku.TabIndex = 0
        lblTambahBuku.Text = "Tambah Buku"
        ' 
        ' txtKodeBuku
        ' 
        txtKodeBuku.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtKodeBuku.BackColor = Color.White
        txtKodeBuku.BorderStyle = BorderStyle.FixedSingle
        txtKodeBuku.Location = New Point(105, 41)
        txtKodeBuku.Name = "txtKodeBuku"
        txtKodeBuku.Size = New Size(227, 27)
        txtKodeBuku.TabIndex = 0
        ' 
        ' txtJudulBuku
        ' 
        txtJudulBuku.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtJudulBuku.BorderStyle = BorderStyle.FixedSingle
        txtJudulBuku.Location = New Point(105, 75)
        txtJudulBuku.Name = "txtJudulBuku"
        txtJudulBuku.Size = New Size(227, 27)
        txtJudulBuku.TabIndex = 2
        ' 
        ' txtPenulis
        ' 
        txtPenulis.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtPenulis.BorderStyle = BorderStyle.FixedSingle
        txtPenulis.Location = New Point(105, 107)
        txtPenulis.Name = "txtPenulis"
        txtPenulis.Size = New Size(227, 27)
        txtPenulis.TabIndex = 5
        ' 
        ' txtPenerbit
        ' 
        txtPenerbit.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtPenerbit.BorderStyle = BorderStyle.FixedSingle
        txtPenerbit.Location = New Point(105, 140)
        txtPenerbit.Name = "txtPenerbit"
        txtPenerbit.Size = New Size(227, 27)
        txtPenerbit.TabIndex = 6
        ' 
        ' btnKembali
        ' 
        btnKembali.BackColor = Color.Gray
        btnKembali.FlatStyle = FlatStyle.Flat
        btnKembali.ForeColor = Color.White
        btnKembali.Location = New Point(5, 315)
        btnKembali.Name = "btnKembali"
        btnKembali.Size = New Size(94, 29)
        btnKembali.TabIndex = 12
        btnKembali.Text = "Kembali"
        btnKembali.UseVisualStyleBackColor = False
        ' 
        ' ComboBox1
        ' 
        ComboBox1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(104, 205)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(228, 28)
        ComboBox1.TabIndex = 8
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = Color.Orange
        btnReset.FlatStyle = FlatStyle.Flat
        btnReset.ForeColor = Color.White
        btnReset.Location = New Point(106, 280)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(94, 29)
        btnReset.TabIndex = 11
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' numTahunTerbit
        ' 
        numTahunTerbit.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        numTahunTerbit.BorderStyle = BorderStyle.FixedSingle
        numTahunTerbit.Location = New Point(105, 173)
        numTahunTerbit.Name = "numTahunTerbit"
        numTahunTerbit.Size = New Size(227, 27)
        numTahunTerbit.TabIndex = 9
        ' 
        ' btnSimpan
        ' 
        btnSimpan.BackColor = Color.Green
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.ForeColor = Color.White
        btnSimpan.Location = New Point(5, 280)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(94, 29)
        btnSimpan.TabIndex = 10
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = False
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(13), CByte(49), CByte(95))
        pnlSidebar.Controls.Add(PictureBox1)
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(btnPengaturan)
        pnlSidebar.Controls.Add(btnLaporan)
        pnlSidebar.Controls.Add(btnPeminjaman)
        pnlSidebar.Controls.Add(btnDataAnggota)
        pnlSidebar.Controls.Add(btnDataBuku)
        pnlSidebar.Controls.Add(btnTambahBuku)
        pnlSidebar.Controls.Add(btnDashboard)
        pnlSidebar.Controls.Add(lblSlogan)
        pnlSidebar.Controls.Add(lblNamaPerpus)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(184, 683)
        pnlSidebar.TabIndex = 26
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(67, 7)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(70, 55)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 16
        PictureBox1.TabStop = False
        ' 
        ' btnLogout
        ' 
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(39, 387)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(123, 29)
        btnLogout.TabIndex = 9
        btnLogout.Text = "Log out"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnPengaturan
        ' 
        btnPengaturan.FlatStyle = FlatStyle.Flat
        btnPengaturan.ForeColor = Color.White
        btnPengaturan.Location = New Point(39, 323)
        btnPengaturan.Name = "btnPengaturan"
        btnPengaturan.Size = New Size(123, 29)
        btnPengaturan.TabIndex = 8
        btnPengaturan.Text = "Pengaturan"
        btnPengaturan.TextAlign = ContentAlignment.MiddleLeft
        btnPengaturan.UseVisualStyleBackColor = False
        ' 
        ' btnLaporan
        ' 
        btnLaporan.FlatStyle = FlatStyle.Flat
        btnLaporan.ForeColor = Color.White
        btnLaporan.Location = New Point(39, 287)
        btnLaporan.Name = "btnLaporan"
        btnLaporan.Size = New Size(123, 29)
        btnLaporan.TabIndex = 7
        btnLaporan.Text = "Laporan"
        btnLaporan.TextAlign = ContentAlignment.MiddleLeft
        btnLaporan.UseVisualStyleBackColor = False
        ' 
        ' btnPeminjaman
        ' 
        btnPeminjaman.FlatStyle = FlatStyle.Flat
        btnPeminjaman.ForeColor = Color.White
        btnPeminjaman.Location = New Point(39, 252)
        btnPeminjaman.Name = "btnPeminjaman"
        btnPeminjaman.Size = New Size(123, 29)
        btnPeminjaman.TabIndex = 6
        btnPeminjaman.Text = "Transaksi Peminjaman"
        btnPeminjaman.TextAlign = ContentAlignment.MiddleLeft
        btnPeminjaman.UseVisualStyleBackColor = False
        ' 
        ' btnDataAnggota
        ' 
        btnDataAnggota.FlatStyle = FlatStyle.Flat
        btnDataAnggota.ForeColor = Color.White
        btnDataAnggota.Location = New Point(39, 216)
        btnDataAnggota.Name = "btnDataAnggota"
        btnDataAnggota.Size = New Size(123, 29)
        btnDataAnggota.TabIndex = 5
        btnDataAnggota.Text = "Data Anggota"
        btnDataAnggota.TextAlign = ContentAlignment.MiddleLeft
        btnDataAnggota.UseVisualStyleBackColor = False
        ' 
        ' btnDataBuku
        ' 
        btnDataBuku.FlatStyle = FlatStyle.Flat
        btnDataBuku.ForeColor = Color.White
        btnDataBuku.Location = New Point(39, 181)
        btnDataBuku.Name = "btnDataBuku"
        btnDataBuku.Size = New Size(123, 29)
        btnDataBuku.TabIndex = 4
        btnDataBuku.Text = "Data Buku"
        btnDataBuku.TextAlign = ContentAlignment.MiddleLeft
        btnDataBuku.UseVisualStyleBackColor = False
        ' 
        ' btnTambahBuku
        ' 
        btnTambahBuku.FlatStyle = FlatStyle.Flat
        btnTambahBuku.ForeColor = Color.White
        btnTambahBuku.Location = New Point(39, 147)
        btnTambahBuku.Name = "btnTambahBuku"
        btnTambahBuku.Size = New Size(123, 29)
        btnTambahBuku.TabIndex = 3
        btnTambahBuku.Text = "Tambah Buku"
        btnTambahBuku.TextAlign = ContentAlignment.MiddleLeft
        btnTambahBuku.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.ForeColor = Color.White
        btnDashboard.Location = New Point(39, 109)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(123, 29)
        btnDashboard.TabIndex = 2
        btnDashboard.Text = "Dashboard"
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' lblSlogan
        ' 
        lblSlogan.AccessibleRole = AccessibleRole.TitleBar
        lblSlogan.AutoSize = True
        lblSlogan.Font = New Font("Segoe UI", 5F)
        lblSlogan.ForeColor = Color.White
        lblSlogan.Location = New Point(41, 79)
        lblSlogan.Name = "lblSlogan"
        lblSlogan.Size = New Size(131, 12)
        lblSlogan.TabIndex = 1
        lblSlogan.Text = "Satu Buku, Berjuta Pengetahuan"
        ' 
        ' lblNamaPerpus
        ' 
        lblNamaPerpus.AutoSize = True
        lblNamaPerpus.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        lblNamaPerpus.ForeColor = Color.White
        lblNamaPerpus.ImageAlign = ContentAlignment.BottomCenter
        lblNamaPerpus.Location = New Point(39, 53)
        lblNamaPerpus.Name = "lblNamaPerpus"
        lblNamaPerpus.Size = New Size(133, 25)
        lblNamaPerpus.TabIndex = 1
        lblNamaPerpus.Text = "Perpustakaan"
        lblNamaPerpus.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(13), CByte(49), CByte(95))
        pnlHeader.Controls.Add(lblHeader)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(184, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1485, 91)
        pnlHeader.TabIndex = 27
        ' 
        ' lblHeader
        ' 
        lblHeader.AutoSize = True
        lblHeader.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        lblHeader.ForeColor = Color.White
        lblHeader.ImageAlign = ContentAlignment.BottomCenter
        lblHeader.Location = New Point(33, 19)
        lblHeader.Name = "lblHeader"
        lblHeader.Size = New Size(286, 25)
        lblHeader.TabIndex = 1
        lblHeader.Text = "Sistem Informasi Perpustakaan"
        lblHeader.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Formtambahbuku
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1669, 683)
        Controls.Add(pnlHeader)
        Controls.Add(pnlContent)
        Controls.Add(pnlSidebar)
        Name = "Formtambahbuku"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Formtambahbuku"
        pnlContent.ResumeLayout(False)
        pnlDaftarBuku.ResumeLayout(False)
        pnlDaftarBuku.PerformLayout()
        CType(dgvDaftarBuku, ComponentModel.ISupportInitialize).EndInit()
        pnlTambahBuku.ResumeLayout(False)
        pnlTambahBuku.PerformLayout()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).EndInit()
        CType(numTahunTerbit, ComponentModel.ISupportInitialize).EndInit()
        pnlSidebar.ResumeLayout(False)
        pnlSidebar.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents pnlContent As Panel
    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnPengaturan As Button
    Friend WithEvents btnLaporan As Button
    Friend WithEvents btnPeminjaman As Button
    Friend WithEvents btnDataAnggota As Button
    Friend WithEvents btnDataBuku As Button
    Friend WithEvents btnTambahBuku As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents lblSlogan As Label
    Friend WithEvents lblNamaPerpus As Label
    Friend WithEvents pnlTambahBuku As Panel
    Friend WithEvents lblStok As Label
    Friend WithEvents lblKategori As Label
    Friend WithEvents lblTahunTerbit As Label
    Friend WithEvents NumericUpDown2 As NumericUpDown
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblTambahBuku As Label
    Friend WithEvents txtKodeBuku As TextBox
    Friend WithEvents txtJudulBuku As TextBox
    Friend WithEvents txtPenulis As TextBox
    Friend WithEvents txtPenerbit As TextBox
    Friend WithEvents btnKembali As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents btnReset As Button
    Friend WithEvents numTahunTerbit As NumericUpDown
    Friend WithEvents btnSimpan As Button
    Friend WithEvents pnlDaftarBuku As Panel
    Friend WithEvents lblDaftarBuku As Label
    Friend WithEvents dgvDaftarBuku As DataGridView
    Friend WithEvents KodeBuku As DataGridViewTextBoxColumn
    Friend WithEvents Judulbuku As DataGridViewTextBoxColumn
    Friend WithEvents Penulis As DataGridViewTextBoxColumn
    Friend WithEvents Penerbit As DataGridViewTextBoxColumn
    Friend WithEvents TahunTerbit As DataGridViewTextBoxColumn
    Friend WithEvents Kategori As DataGridViewTextBoxColumn
    Friend WithEvents Stok As DataGridViewTextBoxColumn
    Friend WithEvents Rak As DataGridViewTextBoxColumn
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeader As Label
End Class
