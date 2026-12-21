<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form_pengembalian_buku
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
        GroupBox1 = New GroupBox()
        Label1 = New Label()
        txtCari = New TextBox()
        GroupBox2 = New GroupBox()
        Label7 = New Label()
        txtDendaPerHari = New TextBox()
        Label6 = New Label()
        txtJenisAnggota = New TextBox()
        Label5 = New Label()
        txtTanggalPinjam = New TextBox()
        Label4 = New Label()
        txtNamaAnggota = New TextBox()
        Label3 = New Label()
        txtNoAnggota = New TextBox()
        Label2 = New Label()
        txtKodePinjam = New TextBox()
        GroupBox3 = New GroupBox()
        cmbMetode = New ComboBox()
        cmbKondisi = New ComboBox()
        numJumlahKembali = New NumericUpDown()
        Label14 = New Label()
        txtCatatan = New TextBox()
        dtpTanggalKembali = New DateTimePicker()
        Label8 = New Label()
        Label9 = New Label()
        txtTotalDenda = New TextBox()
        Label10 = New Label()
        txtHariTerlambat = New TextBox()
        Label11 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        dgvBuku = New DataGridView()
        colIdDetail = New DataGridViewTextBoxColumn()
        colIdBuku = New DataGridViewTextBoxColumn()
        colKodeBuku = New DataGridViewTextBoxColumn()
        colJudul = New DataGridViewTextBoxColumn()
        colJumlah = New DataGridViewTextBoxColumn()
        colJatuhTempo = New DataGridViewTextBoxColumn()
        colSudahKembali = New DataGridViewTextBoxColumn()
        colSisa = New DataGridViewTextBoxColumn()
        colTerlambat = New DataGridViewTextBoxColumn()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        btnProses = New Button()
        btnBersihkan = New Button()
        Panel10 = New Panel()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        CType(numJumlahKembali, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvBuku, ComponentModel.ISupportInitialize).BeginInit()
        FlowLayoutPanel1.SuspendLayout()
        Panel10.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.White
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(txtCari)
        GroupBox1.Dock = DockStyle.Top
        GroupBox1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(0, 0)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(776, 114)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Cari Peminjaman"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(6, 32)
        Label1.Name = "Label1"
        Label1.Size = New Size(289, 28)
        Label1.TabIndex = 2
        Label1.Text = "Kode Peminjaman / no anggota"
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(6, 63)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(729, 34)
        txtCari.TabIndex = 0
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.White
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(txtDendaPerHari)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(txtJenisAnggota)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(txtTanggalPinjam)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(txtNamaAnggota)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Controls.Add(txtNoAnggota)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(txtKodePinjam)
        GroupBox2.Dock = DockStyle.Top
        GroupBox2.Location = New Point(0, 114)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(776, 206)
        GroupBox2.TabIndex = 1
        GroupBox2.TabStop = False
        GroupBox2.Text = "Data Anggota"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(469, 115)
        Label7.Name = "Label7"
        Label7.Size = New Size(109, 20)
        Label7.TabIndex = 11
        Label7.Text = "Denda Per Hari"
        ' 
        ' txtDendaPerHari
        ' 
        txtDendaPerHari.Enabled = False
        txtDendaPerHari.Location = New Point(469, 138)
        txtDendaPerHari.Name = "txtDendaPerHari"
        txtDendaPerHari.Size = New Size(212, 27)
        txtDendaPerHari.TabIndex = 10
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(239, 115)
        Label6.Name = "Label6"
        Label6.Size = New Size(102, 20)
        Label6.TabIndex = 9
        Label6.Text = "Jenis Anggota"
        ' 
        ' txtJenisAnggota
        ' 
        txtJenisAnggota.Enabled = False
        txtJenisAnggota.Location = New Point(239, 138)
        txtJenisAnggota.Name = "txtJenisAnggota"
        txtJenisAnggota.Size = New Size(212, 27)
        txtJenisAnggota.TabIndex = 8
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(6, 115)
        Label5.Name = "Label5"
        Label5.Size = New Size(110, 20)
        Label5.TabIndex = 7
        Label5.Text = "Tanggal Pinjam"
        ' 
        ' txtTanggalPinjam
        ' 
        txtTanggalPinjam.Enabled = False
        txtTanggalPinjam.Location = New Point(6, 138)
        txtTanggalPinjam.Name = "txtTanggalPinjam"
        txtTanggalPinjam.Size = New Size(212, 27)
        txtTanggalPinjam.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(469, 38)
        Label4.Name = "Label4"
        Label4.Size = New Size(111, 20)
        Label4.TabIndex = 5
        Label4.Text = "Nama Anggota"
        ' 
        ' txtNamaAnggota
        ' 
        txtNamaAnggota.Enabled = False
        txtNamaAnggota.Location = New Point(469, 61)
        txtNamaAnggota.Name = "txtNamaAnggota"
        txtNamaAnggota.Size = New Size(212, 27)
        txtNamaAnggota.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(239, 38)
        Label3.Name = "Label3"
        Label3.Size = New Size(91, 20)
        Label3.TabIndex = 3
        Label3.Text = "No Anggota"
        ' 
        ' txtNoAnggota
        ' 
        txtNoAnggota.Enabled = False
        txtNoAnggota.Location = New Point(239, 61)
        txtNoAnggota.Name = "txtNoAnggota"
        txtNoAnggota.Size = New Size(212, 27)
        txtNoAnggota.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(6, 38)
        Label2.Name = "Label2"
        Label2.Size = New Size(93, 20)
        Label2.TabIndex = 1
        Label2.Text = "Kode Pinjam"
        ' 
        ' txtKodePinjam
        ' 
        txtKodePinjam.Enabled = False
        txtKodePinjam.Location = New Point(6, 61)
        txtKodePinjam.Name = "txtKodePinjam"
        txtKodePinjam.Size = New Size(212, 27)
        txtKodePinjam.TabIndex = 0
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = Color.White
        GroupBox3.Controls.Add(cmbMetode)
        GroupBox3.Controls.Add(cmbKondisi)
        GroupBox3.Controls.Add(numJumlahKembali)
        GroupBox3.Controls.Add(Label14)
        GroupBox3.Controls.Add(txtCatatan)
        GroupBox3.Controls.Add(dtpTanggalKembali)
        GroupBox3.Controls.Add(Label8)
        GroupBox3.Controls.Add(Label9)
        GroupBox3.Controls.Add(txtTotalDenda)
        GroupBox3.Controls.Add(Label10)
        GroupBox3.Controls.Add(txtHariTerlambat)
        GroupBox3.Controls.Add(Label11)
        GroupBox3.Controls.Add(Label12)
        GroupBox3.Controls.Add(Label13)
        GroupBox3.Dock = DockStyle.Top
        GroupBox3.Location = New Point(0, 320)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(776, 262)
        GroupBox3.TabIndex = 12
        GroupBox3.TabStop = False
        GroupBox3.Text = "Proses Pengembalian"
        ' 
        ' cmbMetode
        ' 
        cmbMetode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMetode.FormattingEnabled = True
        cmbMetode.Items.AddRange(New Object() {"tunai", "qris", "transfer"})
        cmbMetode.Location = New Point(523, 138)
        cmbMetode.Name = "cmbMetode"
        cmbMetode.Size = New Size(171, 28)
        cmbMetode.TabIndex = 17
        ' 
        ' cmbKondisi
        ' 
        cmbKondisi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKondisi.FormattingEnabled = True
        cmbKondisi.Items.AddRange(New Object() {"baik", "rusak", "hilang"})
        cmbKondisi.Location = New Point(523, 63)
        cmbKondisi.Name = "cmbKondisi"
        cmbKondisi.Size = New Size(171, 28)
        cmbKondisi.TabIndex = 16
        ' 
        ' numJumlahKembali
        ' 
        numJumlahKembali.Location = New Point(292, 61)
        numJumlahKembali.Name = "numJumlahKembali"
        numJumlahKembali.Size = New Size(212, 27)
        numJumlahKembali.TabIndex = 15
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(6, 176)
        Label14.Name = "Label14"
        Label14.Size = New Size(60, 20)
        Label14.TabIndex = 14
        Label14.Text = "Catatan"
        ' 
        ' txtCatatan
        ' 
        txtCatatan.Location = New Point(6, 199)
        txtCatatan.Multiline = True
        txtCatatan.Name = "txtCatatan"
        txtCatatan.Size = New Size(729, 36)
        txtCatatan.TabIndex = 13
        ' 
        ' dtpTanggalKembali
        ' 
        dtpTanggalKembali.Location = New Point(6, 61)
        dtpTanggalKembali.Name = "dtpTanggalKembali"
        dtpTanggalKembali.Size = New Size(257, 27)
        dtpTanggalKembali.TabIndex = 12
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(523, 115)
        Label8.Name = "Label8"
        Label8.Size = New Size(146, 20)
        Label8.TabIndex = 11
        Label8.Text = "Metode Pembayaran"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(292, 115)
        Label9.Name = "Label9"
        Label9.Size = New Size(90, 20)
        Label9.TabIndex = 9
        Label9.Text = "Total Denda"
        ' 
        ' txtTotalDenda
        ' 
        txtTotalDenda.Enabled = False
        txtTotalDenda.Location = New Point(292, 138)
        txtTotalDenda.Name = "txtTotalDenda"
        txtTotalDenda.Size = New Size(212, 27)
        txtTotalDenda.TabIndex = 8
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(6, 115)
        Label10.Name = "Label10"
        Label10.Size = New Size(108, 20)
        Label10.TabIndex = 7
        Label10.Text = "Hari Terlambat"
        ' 
        ' txtHariTerlambat
        ' 
        txtHariTerlambat.Enabled = False
        txtHariTerlambat.Location = New Point(6, 138)
        txtHariTerlambat.Name = "txtHariTerlambat"
        txtHariTerlambat.Size = New Size(257, 27)
        txtHariTerlambat.TabIndex = 6
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(523, 40)
        Label11.Name = "Label11"
        Label11.Size = New Size(94, 20)
        Label11.TabIndex = 5
        Label11.Text = "Kondisi Buku"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(292, 38)
        Label12.Name = "Label12"
        Label12.Size = New Size(114, 20)
        Label12.TabIndex = 3
        Label12.Text = "Jumlah Kembali"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(6, 38)
        Label13.Name = "Label13"
        Label13.Size = New Size(93, 20)
        Label13.TabIndex = 1
        Label13.Text = "Kode Pinjam"
        ' 
        ' dgvBuku
        ' 
        dgvBuku.AllowUserToResizeRows = False
        dgvBuku.BackgroundColor = Color.White
        dgvBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBuku.Columns.AddRange(New DataGridViewColumn() {colIdDetail, colIdBuku, colKodeBuku, colJudul, colJumlah, colJatuhTempo, colSudahKembali, colSisa, colTerlambat})
        dgvBuku.Dock = DockStyle.Fill
        dgvBuku.Location = New Point(0, 633)
        dgvBuku.Name = "dgvBuku"
        dgvBuku.RowHeadersVisible = False
        dgvBuku.RowHeadersWidth = 51
        dgvBuku.Size = New Size(776, 100)
        dgvBuku.TabIndex = 1
        ' 
        ' colIdDetail
        ' 
        colIdDetail.DataPropertyName = "id_detail"
        colIdDetail.HeaderText = "IdDetail"
        colIdDetail.MinimumWidth = 6
        colIdDetail.Name = "colIdDetail"
        colIdDetail.Visible = False
        colIdDetail.Width = 125
        ' 
        ' colIdBuku
        ' 
        colIdBuku.DataPropertyName = "id_buku"
        colIdBuku.HeaderText = "Id Buku"
        colIdBuku.MinimumWidth = 6
        colIdBuku.Name = "colIdBuku"
        colIdBuku.Visible = False
        colIdBuku.Width = 125
        ' 
        ' colKodeBuku
        ' 
        colKodeBuku.DataPropertyName = "kode_buku"
        colKodeBuku.FillWeight = 86.73267F
        colKodeBuku.HeaderText = "Kode Buku"
        colKodeBuku.MinimumWidth = 6
        colKodeBuku.Name = "colKodeBuku"
        colKodeBuku.Width = 104
        ' 
        ' colJudul
        ' 
        colJudul.DataPropertyName = "judul"
        colJudul.FillWeight = 95.07081F
        colJudul.HeaderText = "Judul"
        colJudul.MinimumWidth = 6
        colJudul.Name = "colJudul"
        colJudul.Width = 114
        ' 
        ' colJumlah
        ' 
        colJumlah.DataPropertyName = "jumlah"
        colJumlah.FillWeight = 101.334244F
        colJumlah.HeaderText = "Jumlah"
        colJumlah.MinimumWidth = 6
        colJumlah.Name = "colJumlah"
        colJumlah.Width = 122
        ' 
        ' colJatuhTempo
        ' 
        colJatuhTempo.DataPropertyName = "tanggal_jatuh_tempo"
        colJatuhTempo.FillWeight = 105.276054F
        colJatuhTempo.HeaderText = "Jatuh Tempo"
        colJatuhTempo.MinimumWidth = 6
        colJatuhTempo.Name = "colJatuhTempo"
        colJatuhTempo.Width = 126
        ' 
        ' colSudahKembali
        ' 
        colSudahKembali.DataPropertyName = "sudah_kembali"
        colSudahKembali.FillWeight = 106.60556F
        colSudahKembali.HeaderText = "Sudah Kembali"
        colSudahKembali.MinimumWidth = 6
        colSudahKembali.Name = "colSudahKembali"
        colSudahKembali.Width = 128
        ' 
        ' colSisa
        ' 
        colSisa.DataPropertyName = "sisa"
        colSisa.FillWeight = 104.980759F
        colSisa.HeaderText = "Sisa"
        colSisa.MinimumWidth = 6
        colSisa.Name = "colSisa"
        colSisa.Width = 126
        ' 
        ' colTerlambat
        ' 
        colTerlambat.FillWeight = 100.000031F
        colTerlambat.HeaderText = "Terlambat"
        colTerlambat.MinimumWidth = 6
        colTerlambat.Name = "colTerlambat"
        colTerlambat.Width = 120
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.BackColor = Color.White
        FlowLayoutPanel1.BorderStyle = BorderStyle.Fixed3D
        FlowLayoutPanel1.Controls.Add(btnProses)
        FlowLayoutPanel1.Controls.Add(btnBersihkan)
        FlowLayoutPanel1.Dock = DockStyle.Top
        FlowLayoutPanel1.Location = New Point(0, 582)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(776, 66)
        FlowLayoutPanel1.TabIndex = 14
        ' 
        ' btnProses
        ' 
        btnProses.BackColor = Color.Blue
        btnProses.Cursor = Cursors.Hand
        btnProses.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnProses.ForeColor = Color.White
        btnProses.Location = New Point(3, 3)
        btnProses.Name = "btnProses"
        btnProses.Size = New Size(258, 47)
        btnProses.TabIndex = 0
        btnProses.Text = "Proses Pengembalian"
        btnProses.UseVisualStyleBackColor = False
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.Cursor = Cursors.Hand
        btnBersihkan.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBersihkan.Location = New Point(267, 3)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(127, 47)
        btnBersihkan.TabIndex = 1
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' Panel10
        ' 
        Panel10.Controls.Add(FlowLayoutPanel1)
        Panel10.Controls.Add(GroupBox3)
        Panel10.Controls.Add(GroupBox2)
        Panel10.Controls.Add(GroupBox1)
        Panel10.Dock = DockStyle.Top
        Panel10.Location = New Point(0, 0)
        Panel10.Name = "Panel10"
        Panel10.Size = New Size(776, 633)
        Panel10.TabIndex = 15
        ' 
        ' form_pengembalian_buku
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        AutoScrollMargin = New Size(0, 100)
        BackColor = Color.White
        ClientSize = New Size(797, 389)
        Controls.Add(dgvBuku)
        Controls.Add(Panel10)
        Name = "form_pengembalian_buku"
        Text = "form_pengembalian_buku"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        CType(numJumlahKembali, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvBuku, ComponentModel.ISupportInitialize).EndInit()
        FlowLayoutPanel1.ResumeLayout(False)
        Panel10.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtCari As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtKodePinjam As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtDendaPerHari As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtJenisAnggota As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtTanggalPinjam As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtNamaAnggota As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNoAnggota As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents dtpTanggalKembali As DateTimePicker
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtTotalDenda As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtHariTerlambat As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents numJumlahKembali As NumericUpDown
    Friend WithEvents Label14 As Label
    Friend WithEvents txtCatatan As TextBox
    Friend WithEvents cmbMetode As ComboBox
    Friend WithEvents cmbKondisi As ComboBox
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Label15 As Label
    Friend WithEvents dgvBuku As DataGridView
    Friend WithEvents colIdDetail As DataGridViewTextBoxColumn
    Friend WithEvents colIdBuku As DataGridViewTextBoxColumn
    Friend WithEvents colKodeBuku As DataGridViewTextBoxColumn
    Friend WithEvents colJudul As DataGridViewTextBoxColumn
    Friend WithEvents colJumlah As DataGridViewTextBoxColumn
    Friend WithEvents colJatuhTempo As DataGridViewTextBoxColumn
    Friend WithEvents colSudahKembali As DataGridViewTextBoxColumn
    Friend WithEvents colSisa As DataGridViewTextBoxColumn
    Friend WithEvents colTerlambat As DataGridViewTextBoxColumn
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents btnProses As Button
    Friend WithEvents btnBersihkan As Button
End Class
