<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormBuatAnggota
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
        Label1 = New Label()
        PanelDataPribadi = New Panel()
        tbInstansi = New TextBox()
        Label7 = New Label()
        cbJenisAnggota = New ComboBox()
        Label6 = New Label()
        GroupBox1 = New GroupBox()
        rbPerempuan = New RadioButton()
        rbLaki = New RadioButton()
        dateTanggalLahir = New DateTimePicker()
        Label5 = New Label()
        tbNoIdentitas = New TextBox()
        Label4 = New Label()
        tbNamaLengkap = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Panel1 = New Panel()
        tbAlamat = New TextBox()
        Label11 = New Label()
        tbEmail = New TextBox()
        Label10 = New Label()
        tbTelepon = New TextBox()
        Label8 = New Label()
        Label9 = New Label()
        Panel2 = New Panel()
        dateBerlakuSampai = New DateTimePicker()
        Label16 = New Label()
        cbStatus = New ComboBox()
        Label15 = New Label()
        dateTanggalDaftar = New DateTimePicker()
        Label14 = New Label()
        tbNoAnggota = New TextBox()
        Label13 = New Label()
        Label12 = New Label()
        Panel3 = New Panel()
        DataGridView1 = New DataGridView()
        colIdAnggota = New DataGridViewTextBoxColumn()
        colNoAnggota = New DataGridViewTextBoxColumn()
        colNamaAnggota = New DataGridViewTextBoxColumn()
        colJenis = New DataGridViewTextBoxColumn()
        colNoTelepon = New DataGridViewTextBoxColumn()
        colTanggalDaftar = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        tbCari = New TextBox()
        Label18 = New Label()
        Label17 = New Label()
        btnSimpan = New Button()
        btnUbah = New Button()
        btnBersihkan = New Button()
        PanelDataPribadi.SuspendLayout()
        GroupBox1.SuspendLayout()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(12, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(369, 38)
        Label1.TabIndex = 0
        Label1.Text = "Pendaftaran Anggota Baru"
        ' 
        ' PanelDataPribadi
        ' 
        PanelDataPribadi.BackColor = Color.White
        PanelDataPribadi.BorderStyle = BorderStyle.Fixed3D
        PanelDataPribadi.Controls.Add(tbInstansi)
        PanelDataPribadi.Controls.Add(Label7)
        PanelDataPribadi.Controls.Add(cbJenisAnggota)
        PanelDataPribadi.Controls.Add(Label6)
        PanelDataPribadi.Controls.Add(GroupBox1)
        PanelDataPribadi.Controls.Add(dateTanggalLahir)
        PanelDataPribadi.Controls.Add(Label5)
        PanelDataPribadi.Controls.Add(tbNoIdentitas)
        PanelDataPribadi.Controls.Add(Label4)
        PanelDataPribadi.Controls.Add(tbNamaLengkap)
        PanelDataPribadi.Controls.Add(Label3)
        PanelDataPribadi.Controls.Add(Label2)
        PanelDataPribadi.Location = New Point(12, 60)
        PanelDataPribadi.Name = "PanelDataPribadi"
        PanelDataPribadi.Size = New Size(466, 508)
        PanelDataPribadi.TabIndex = 1
        ' 
        ' tbInstansi
        ' 
        tbInstansi.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbInstansi.Location = New Point(12, 444)
        tbInstansi.Name = "tbInstansi"
        tbInstansi.Size = New Size(413, 30)
        tbInstansi.TabIndex = 11
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(12, 421)
        Label7.Name = "Label7"
        Label7.Size = New Size(205, 20)
        Label7.TabIndex = 10
        Label7.Text = "Instansi / Sekolah / Kampus"
        ' 
        ' cbJenisAnggota
        ' 
        cbJenisAnggota.DropDownStyle = ComboBoxStyle.DropDownList
        cbJenisAnggota.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbJenisAnggota.FormattingEnabled = True
        cbJenisAnggota.Items.AddRange(New Object() {"umum", "pelajar", "mahasiswa"})
        cbJenisAnggota.Location = New Point(12, 377)
        cbJenisAnggota.Name = "cbJenisAnggota"
        cbJenisAnggota.Size = New Size(413, 31)
        cbJenisAnggota.TabIndex = 9
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(12, 354)
        Label6.Name = "Label6"
        Label6.Size = New Size(109, 20)
        Label6.TabIndex = 8
        Label6.Text = "Jenis Anggota"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(rbPerempuan)
        GroupBox1.Controls.Add(rbLaki)
        GroupBox1.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(12, 250)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(413, 86)
        GroupBox1.TabIndex = 7
        GroupBox1.TabStop = False
        GroupBox1.Text = "Jenis Kelamin"
        ' 
        ' rbPerempuan
        ' 
        rbPerempuan.AutoSize = True
        rbPerempuan.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbPerempuan.Location = New Point(124, 35)
        rbPerempuan.Name = "rbPerempuan"
        rbPerempuan.Size = New Size(118, 27)
        rbPerempuan.TabIndex = 1
        rbPerempuan.Text = "Perempuan"
        rbPerempuan.UseVisualStyleBackColor = True
        ' 
        ' rbLaki
        ' 
        rbLaki.AutoSize = True
        rbLaki.Checked = True
        rbLaki.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbLaki.Location = New Point(6, 35)
        rbLaki.Name = "rbLaki"
        rbLaki.Size = New Size(96, 27)
        rbLaki.TabIndex = 0
        rbLaki.TabStop = True
        rbLaki.Text = "Laki-Laki"
        rbLaki.UseVisualStyleBackColor = True
        ' 
        ' dateTanggalLahir
        ' 
        dateTanggalLahir.Location = New Point(12, 207)
        dateTanggalLahir.Name = "dateTanggalLahir"
        dateTanggalLahir.Size = New Size(259, 27)
        dateTanggalLahir.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(12, 184)
        Label5.Name = "Label5"
        Label5.Size = New Size(103, 20)
        Label5.TabIndex = 5
        Label5.Text = "Tanggal Lahir"
        ' 
        ' tbNoIdentitas
        ' 
        tbNoIdentitas.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbNoIdentitas.Location = New Point(12, 140)
        tbNoIdentitas.Name = "tbNoIdentitas"
        tbNoIdentitas.Size = New Size(413, 30)
        tbNoIdentitas.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(12, 117)
        Label4.Name = "Label4"
        Label4.Size = New Size(279, 20)
        Label4.TabIndex = 3
        Label4.Text = "No. Identitas (KTP, Kartu Pelajar, KTM)"
        ' 
        ' tbNamaLengkap
        ' 
        tbNamaLengkap.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbNamaLengkap.Location = New Point(12, 75)
        tbNamaLengkap.Name = "tbNamaLengkap"
        tbNamaLengkap.Size = New Size(413, 30)
        tbNamaLengkap.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(12, 52)
        Label3.Name = "Label3"
        Label3.Size = New Size(114, 20)
        Label3.TabIndex = 1
        Label3.Text = "Nama Lengkap"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.MidnightBlue
        Label2.Location = New Point(12, 11)
        Label2.Name = "Label2"
        Label2.Size = New Size(111, 23)
        Label2.TabIndex = 0
        Label2.Text = "Data Pribadi"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.BorderStyle = BorderStyle.Fixed3D
        Panel1.Controls.Add(tbAlamat)
        Panel1.Controls.Add(Label11)
        Panel1.Controls.Add(tbEmail)
        Panel1.Controls.Add(Label10)
        Panel1.Controls.Add(tbTelepon)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(Label9)
        Panel1.Location = New Point(504, 60)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(567, 278)
        Panel1.TabIndex = 2
        ' 
        ' tbAlamat
        ' 
        tbAlamat.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbAlamat.Location = New Point(13, 207)
        tbAlamat.Multiline = True
        tbAlamat.Name = "tbAlamat"
        tbAlamat.Size = New Size(522, 45)
        tbAlamat.TabIndex = 17
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(13, 184)
        Label11.Name = "Label11"
        Label11.Size = New Size(60, 20)
        Label11.TabIndex = 16
        Label11.Text = "Alamat"
        ' 
        ' tbEmail
        ' 
        tbEmail.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbEmail.Location = New Point(13, 140)
        tbEmail.Name = "tbEmail"
        tbEmail.Size = New Size(518, 30)
        tbEmail.TabIndex = 15
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(13, 117)
        Label10.Name = "Label10"
        Label10.Size = New Size(47, 20)
        Label10.TabIndex = 14
        Label10.Text = "Email"
        ' 
        ' tbTelepon
        ' 
        tbTelepon.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbTelepon.Location = New Point(13, 75)
        tbTelepon.Name = "tbTelepon"
        tbTelepon.Size = New Size(518, 30)
        tbTelepon.TabIndex = 13
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.MidnightBlue
        Label8.Location = New Point(13, 11)
        Label8.Name = "Label8"
        Label8.Size = New Size(67, 23)
        Label8.TabIndex = 12
        Label8.Text = "Kontak"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(13, 52)
        Label9.Name = "Label9"
        Label9.Size = New Size(93, 20)
        Label9.TabIndex = 12
        Label9.Text = "No. Telepon"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.BorderStyle = BorderStyle.Fixed3D
        Panel2.Controls.Add(dateBerlakuSampai)
        Panel2.Controls.Add(Label16)
        Panel2.Controls.Add(cbStatus)
        Panel2.Controls.Add(Label15)
        Panel2.Controls.Add(dateTanggalDaftar)
        Panel2.Controls.Add(Label14)
        Panel2.Controls.Add(tbNoAnggota)
        Panel2.Controls.Add(Label13)
        Panel2.Controls.Add(Label12)
        Panel2.Location = New Point(504, 385)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(567, 183)
        Panel2.TabIndex = 3
        ' 
        ' dateBerlakuSampai
        ' 
        dateBerlakuSampai.Location = New Point(291, 128)
        dateBerlakuSampai.Name = "dateBerlakuSampai"
        dateBerlakuSampai.Size = New Size(258, 27)
        dateBerlakuSampai.TabIndex = 22
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(291, 105)
        Label16.Name = "Label16"
        Label16.Size = New Size(117, 20)
        Label16.TabIndex = 23
        Label16.Text = "Berlaku Sampai"
        ' 
        ' cbStatus
        ' 
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cbStatus.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbStatus.FormattingEnabled = True
        cbStatus.Items.AddRange(New Object() {"aktif", "nonaktif"})
        cbStatus.Location = New Point(291, 62)
        cbStatus.Name = "cbStatus"
        cbStatus.Size = New Size(192, 31)
        cbStatus.TabIndex = 13
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(291, 39)
        Label15.Name = "Label15"
        Label15.Size = New Size(53, 20)
        Label15.TabIndex = 12
        Label15.Text = "Status"
        ' 
        ' dateTanggalDaftar
        ' 
        dateTanggalDaftar.Location = New Point(13, 128)
        dateTanggalDaftar.Name = "dateTanggalDaftar"
        dateTanggalDaftar.Size = New Size(258, 27)
        dateTanggalDaftar.TabIndex = 12
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(13, 105)
        Label14.Name = "Label14"
        Label14.Size = New Size(113, 20)
        Label14.TabIndex = 21
        Label14.Text = "Tanggal Daftar"
        ' 
        ' tbNoAnggota
        ' 
        tbNoAnggota.Enabled = False
        tbNoAnggota.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbNoAnggota.Location = New Point(13, 62)
        tbNoAnggota.Name = "tbNoAnggota"
        tbNoAnggota.Size = New Size(258, 30)
        tbNoAnggota.TabIndex = 20
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(13, 39)
        Label13.Name = "Label13"
        Label13.Size = New Size(178, 20)
        Label13.TabIndex = 19
        Label13.Text = "No. Anggota (otomatis)"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = Color.MidnightBlue
        Label12.Location = New Point(13, 10)
        Label12.Name = "Label12"
        Label12.Size = New Size(67, 23)
        Label12.TabIndex = 18
        Label12.Text = "Kontak"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.White
        Panel3.BorderStyle = BorderStyle.Fixed3D
        Panel3.Controls.Add(DataGridView1)
        Panel3.Controls.Add(tbCari)
        Panel3.Controls.Add(Label18)
        Panel3.Controls.Add(Label17)
        Panel3.Location = New Point(12, 585)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1059, 370)
        Panel3.TabIndex = 4
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AllowUserToResizeRows = False
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {colIdAnggota, colNoAnggota, colNamaAnggota, colJenis, colNoTelepon, colTanggalDaftar, colStatus})
        DataGridView1.Location = New Point(18, 51)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersVisible = False
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(1015, 285)
        DataGridView1.TabIndex = 14
        ' 
        ' colIdAnggota
        ' 
        colIdAnggota.DataPropertyName = "id_anggota"
        colIdAnggota.HeaderText = "Id Anggota"
        colIdAnggota.MinimumWidth = 6
        colIdAnggota.Name = "colIdAnggota"
        colIdAnggota.ReadOnly = True
        colIdAnggota.Visible = False
        ' 
        ' colNoAnggota
        ' 
        colNoAnggota.DataPropertyName = "no_anggota"
        colNoAnggota.HeaderText = "No. Anggota"
        colNoAnggota.MinimumWidth = 6
        colNoAnggota.Name = "colNoAnggota"
        colNoAnggota.ReadOnly = True
        ' 
        ' colNamaAnggota
        ' 
        colNamaAnggota.DataPropertyName = "nama_anggota"
        colNamaAnggota.HeaderText = "Nama Anggota"
        colNamaAnggota.MinimumWidth = 6
        colNamaAnggota.Name = "colNamaAnggota"
        colNamaAnggota.ReadOnly = True
        ' 
        ' colJenis
        ' 
        colJenis.DataPropertyName = "jenis_anggota"
        colJenis.HeaderText = "Jenis"
        colJenis.MinimumWidth = 6
        colJenis.Name = "colJenis"
        colJenis.ReadOnly = True
        ' 
        ' colNoTelepon
        ' 
        colNoTelepon.DataPropertyName = "no_telepon"
        colNoTelepon.HeaderText = "No. Telepon"
        colNoTelepon.MinimumWidth = 6
        colNoTelepon.Name = "colNoTelepon"
        colNoTelepon.ReadOnly = True
        ' 
        ' colTanggalDaftar
        ' 
        colTanggalDaftar.DataPropertyName = "tanggal_daftar"
        colTanggalDaftar.HeaderText = "Tanggal Daftar"
        colTanggalDaftar.MinimumWidth = 6
        colTanggalDaftar.Name = "colTanggalDaftar"
        colTanggalDaftar.ReadOnly = True
        ' 
        ' colStatus
        ' 
        colStatus.DataPropertyName = "status"
        colStatus.HeaderText = "Status"
        colStatus.MinimumWidth = 6
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        ' 
        ' tbCari
        ' 
        tbCari.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbCari.Location = New Point(748, 15)
        tbCari.Name = "tbCari"
        tbCari.PlaceholderText = "Nama atau No. Anggota"
        tbCari.Size = New Size(279, 30)
        tbCari.TabIndex = 12
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(702, 13)
        Label18.Name = "Label18"
        Label18.Size = New Size(49, 28)
        Label18.TabIndex = 13
        Label18.Text = "Cari"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label17.Location = New Point(12, 13)
        Label17.Name = "Label17"
        Label17.Size = New Size(160, 28)
        Label17.TabIndex = 12
        Label17.Text = "Daftar Anggota"
        ' 
        ' btnSimpan
        ' 
        btnSimpan.BackColor = Color.Blue
        btnSimpan.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSimpan.ForeColor = Color.White
        btnSimpan.Location = New Point(929, 973)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(126, 50)
        btnSimpan.TabIndex = 5
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = False
        ' 
        ' btnUbah
        ' 
        btnUbah.BackColor = Color.Yellow
        btnUbah.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnUbah.Location = New Point(788, 973)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(126, 50)
        btnUbah.TabIndex = 6
        btnUbah.Text = "Ubah"
        btnUbah.UseVisualStyleBackColor = False
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBersihkan.Location = New Point(639, 973)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(126, 50)
        btnBersihkan.TabIndex = 7
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' FormBuatAnggota
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(1097, 1055)
        Controls.Add(btnBersihkan)
        Controls.Add(btnUbah)
        Controls.Add(btnSimpan)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(PanelDataPribadi)
        Controls.Add(Label1)
        Name = "FormBuatAnggota"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormBuatAnggota"
        PanelDataPribadi.ResumeLayout(False)
        PanelDataPribadi.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents PanelDataPribadi As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents tbNamaLengkap As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rbLaki As RadioButton
    Friend WithEvents dateTanggalLahir As DateTimePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents tbNoIdentitas As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents rbPerempuan As RadioButton
    Friend WithEvents cbJenisAnggota As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents tbInstansi As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents tbAlamat As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents tbEmail As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents tbTelepon As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents dateBerlakuSampai As DateTimePicker
    Friend WithEvents Label16 As Label
    Friend WithEvents cbStatus As ComboBox
    Friend WithEvents Label15 As Label
    Friend WithEvents dateTanggalDaftar As DateTimePicker
    Friend WithEvents Label14 As Label
    Friend WithEvents tbNoAnggota As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label17 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents tbCari As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents colIdAnggota As DataGridViewTextBoxColumn
    Friend WithEvents colNoAnggota As DataGridViewTextBoxColumn
    Friend WithEvents colNamaAnggota As DataGridViewTextBoxColumn
    Friend WithEvents colJenis As DataGridViewTextBoxColumn
    Friend WithEvents colNoTelepon As DataGridViewTextBoxColumn
    Friend WithEvents colTanggalDaftar As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
End Class
