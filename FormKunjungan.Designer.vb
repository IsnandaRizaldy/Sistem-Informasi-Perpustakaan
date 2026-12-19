<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormKunjungan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        btnSimpan = New Button()
        PanelNonAnggota = New Panel()
        tbInstansi = New TextBox()
        Label5 = New Label()
        tbNamaPengunjung = New TextBox()
        Label7 = New Label()
        Button1 = New Button()
        tbKeterangan = New TextBox()
        Label6 = New Label()
        GroupBox2 = New GroupBox()
        rbLainnya = New RadioButton()
        rbMengembalikan = New RadioButton()
        rbMeminjam = New RadioButton()
        rbMembaca = New RadioButton()
        PanelAnggota = New Panel()
        Panel3 = New Panel()
        lblJenisStatus = New Label()
        lblNamaAnggota = New Label()
        tbNoAnggota = New TextBox()
        Label2 = New Label()
        GroupBox1 = New GroupBox()
        rbAnggota = New RadioButton()
        rbBukanAnggota = New RadioButton()
        Label1 = New Label()
        Panel2 = New Panel()
        DataGridView1 = New DataGridView()
        colJam = New DataGridViewTextBoxColumn()
        colNama = New DataGridViewTextBoxColumn()
        colInstansi = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        colTujuan = New DataGridViewTextBoxColumn()
        lblJumlahPengunjung = New Label()
        Label8 = New Label()
        Panel4 = New Panel()
        Panel1.SuspendLayout()
        PanelNonAnggota.SuspendLayout()
        GroupBox2.SuspendLayout()
        PanelAnggota.SuspendLayout()
        Panel3.SuspendLayout()
        GroupBox1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel4.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.AutoScroll = True
        Panel1.BackColor = Color.White
        Panel1.BorderStyle = BorderStyle.Fixed3D
        Panel1.Controls.Add(btnSimpan)
        Panel1.Controls.Add(PanelNonAnggota)
        Panel1.Controls.Add(Button1)
        Panel1.Controls.Add(tbKeterangan)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(GroupBox2)
        Panel1.Controls.Add(PanelAnggota)
        Panel1.Controls.Add(GroupBox1)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(399, 389)
        Panel1.TabIndex = 0
        ' 
        ' btnSimpan
        ' 
        btnSimpan.BackColor = Color.Blue
        btnSimpan.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSimpan.ForeColor = SystemColors.ButtonHighlight
        btnSimpan.Location = New Point(268, 584)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(119, 56)
        btnSimpan.TabIndex = 8
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = False
        ' 
        ' PanelNonAnggota
        ' 
        PanelNonAnggota.BackColor = Color.White
        PanelNonAnggota.BorderStyle = BorderStyle.Fixed3D
        PanelNonAnggota.Controls.Add(tbInstansi)
        PanelNonAnggota.Controls.Add(Label5)
        PanelNonAnggota.Controls.Add(tbNamaPengunjung)
        PanelNonAnggota.Controls.Add(Label7)
        PanelNonAnggota.Location = New Point(6, 169)
        PanelNonAnggota.Name = "PanelNonAnggota"
        PanelNonAnggota.Size = New Size(372, 163)
        PanelNonAnggota.TabIndex = 5
        ' 
        ' tbInstansi
        ' 
        tbInstansi.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbInstansi.Location = New Point(3, 100)
        tbInstansi.Name = "tbInstansi"
        tbInstansi.Size = New Size(357, 34)
        tbInstansi.TabIndex = 4
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(3, 77)
        Label5.Name = "Label5"
        Label5.Size = New Size(160, 20)
        Label5.TabIndex = 5
        Label5.Text = "Asal Instansi (optional)"
        ' 
        ' tbNamaPengunjung
        ' 
        tbNamaPengunjung.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbNamaPengunjung.Location = New Point(3, 34)
        tbNamaPengunjung.Name = "tbNamaPengunjung"
        tbNamaPengunjung.Size = New Size(357, 34)
        tbNamaPengunjung.TabIndex = 1
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(3, 11)
        Label7.Name = "Label7"
        Label7.Size = New Size(130, 20)
        Label7.TabIndex = 3
        Label7.Text = "Nama Pengunjung"
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(134, 584)
        Button1.Name = "Button1"
        Button1.Size = New Size(119, 56)
        Button1.TabIndex = 7
        Button1.Text = "Bersihkan"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' tbKeterangan
        ' 
        tbKeterangan.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbKeterangan.Location = New Point(6, 516)
        tbKeterangan.Name = "tbKeterangan"
        tbKeterangan.Size = New Size(357, 34)
        tbKeterangan.TabIndex = 5
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(6, 485)
        Label6.Name = "Label6"
        Label6.Size = New Size(305, 28)
        Label6.TabIndex = 6
        Label6.Text = "Keterangan (maks 45 karakter)"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(rbLainnya)
        GroupBox2.Controls.Add(rbMengembalikan)
        GroupBox2.Controls.Add(rbMeminjam)
        GroupBox2.Controls.Add(rbMembaca)
        GroupBox2.Location = New Point(13, 352)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(362, 125)
        GroupBox2.TabIndex = 5
        GroupBox2.TabStop = False
        GroupBox2.Text = "Tujuan Kunjungan"
        ' 
        ' rbLainnya
        ' 
        rbLainnya.AutoSize = True
        rbLainnya.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbLainnya.Location = New Point(188, 75)
        rbLainnya.Name = "rbLainnya"
        rbLainnya.Size = New Size(99, 32)
        rbLainnya.TabIndex = 3
        rbLainnya.Text = "Lainnya"
        rbLainnya.UseVisualStyleBackColor = True
        ' 
        ' rbMengembalikan
        ' 
        rbMengembalikan.AutoSize = True
        rbMengembalikan.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbMengembalikan.Location = New Point(11, 75)
        rbMengembalikan.Name = "rbMengembalikan"
        rbMengembalikan.Size = New Size(174, 32)
        rbMengembalikan.TabIndex = 2
        rbMengembalikan.Text = "Mengembalikan"
        rbMengembalikan.UseVisualStyleBackColor = True
        ' 
        ' rbMeminjam
        ' 
        rbMeminjam.AutoSize = True
        rbMeminjam.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbMeminjam.Location = New Point(188, 26)
        rbMeminjam.Name = "rbMeminjam"
        rbMeminjam.Size = New Size(126, 32)
        rbMeminjam.TabIndex = 1
        rbMeminjam.Text = "Meminjam"
        rbMeminjam.UseVisualStyleBackColor = True
        ' 
        ' rbMembaca
        ' 
        rbMembaca.AutoSize = True
        rbMembaca.Checked = True
        rbMembaca.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbMembaca.Location = New Point(12, 26)
        rbMembaca.Name = "rbMembaca"
        rbMembaca.Size = New Size(119, 32)
        rbMembaca.TabIndex = 0
        rbMembaca.TabStop = True
        rbMembaca.Text = "Membaca"
        rbMembaca.UseVisualStyleBackColor = True
        ' 
        ' PanelAnggota
        ' 
        PanelAnggota.BorderStyle = BorderStyle.Fixed3D
        PanelAnggota.Controls.Add(Panel3)
        PanelAnggota.Controls.Add(tbNoAnggota)
        PanelAnggota.Controls.Add(Label2)
        PanelAnggota.Location = New Point(6, 164)
        PanelAnggota.Name = "PanelAnggota"
        PanelAnggota.Size = New Size(372, 182)
        PanelAnggota.TabIndex = 4
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = SystemColors.GradientInactiveCaption
        Panel3.Controls.Add(lblJenisStatus)
        Panel3.Controls.Add(lblNamaAnggota)
        Panel3.Location = New Point(10, 90)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(350, 63)
        Panel3.TabIndex = 4
        ' 
        ' lblJenisStatus
        ' 
        lblJenisStatus.AutoSize = True
        lblJenisStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblJenisStatus.Location = New Point(12, 33)
        lblJenisStatus.Name = "lblJenisStatus"
        lblJenisStatus.Size = New Size(92, 20)
        lblJenisStatus.TabIndex = 1
        lblJenisStatus.Text = "Jenis - status"
        ' 
        ' lblNamaAnggota
        ' 
        lblNamaAnggota.AutoSize = True
        lblNamaAnggota.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNamaAnggota.Location = New Point(11, 7)
        lblNamaAnggota.Name = "lblNamaAnggota"
        lblNamaAnggota.Size = New Size(283, 23)
        lblNamaAnggota.TabIndex = 0
        lblNamaAnggota.Text = "Nama Anggota (tidak ditemukan)"
        ' 
        ' tbNoAnggota
        ' 
        tbNoAnggota.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbNoAnggota.Location = New Point(3, 34)
        tbNoAnggota.Name = "tbNoAnggota"
        tbNoAnggota.Size = New Size(357, 34)
        tbNoAnggota.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(3, 11)
        Label2.Name = "Label2"
        Label2.Size = New Size(94, 20)
        Label2.TabIndex = 3
        Label2.Text = "No. Anggota"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(rbAnggota)
        GroupBox1.Controls.Add(rbBukanAnggota)
        GroupBox1.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(24, 71)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(328, 68)
        GroupBox1.TabIndex = 2
        GroupBox1.TabStop = False
        GroupBox1.Text = "Jenis Pengunjung"
        ' 
        ' rbAnggota
        ' 
        rbAnggota.AutoSize = True
        rbAnggota.Checked = True
        rbAnggota.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbAnggota.Location = New Point(18, 28)
        rbAnggota.Margin = New Padding(5)
        rbAnggota.Name = "rbAnggota"
        rbAnggota.Size = New Size(110, 32)
        rbAnggota.TabIndex = 1
        rbAnggota.TabStop = True
        rbAnggota.Text = "Anggota"
        rbAnggota.UseVisualStyleBackColor = True
        ' 
        ' rbBukanAnggota
        ' 
        rbBukanAnggota.AutoSize = True
        rbBukanAnggota.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbBukanAnggota.Location = New Point(154, 28)
        rbBukanAnggota.Name = "rbBukanAnggota"
        rbBukanAnggota.Size = New Size(168, 32)
        rbBukanAnggota.TabIndex = 2
        rbBukanAnggota.Text = "Bukan Anggota"
        rbBukanAnggota.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(13, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(252, 41)
        Label1.TabIndex = 0
        Label1.Text = "Form Kunjungan"
        ' 
        ' Panel2
        ' 
        Panel2.AutoScroll = True
        Panel2.BackColor = Color.White
        Panel2.BorderStyle = BorderStyle.Fixed3D
        Panel2.Controls.Add(DataGridView1)
        Panel2.Controls.Add(Panel4)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(399, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(398, 389)
        Panel2.TabIndex = 6
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {colJam, colNama, colInstansi, colStatus, colTujuan})
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(0, 90)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersVisible = False
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(394, 295)
        DataGridView1.TabIndex = 2
        ' 
        ' colJam
        ' 
        colJam.HeaderText = "Jam"
        colJam.MinimumWidth = 6
        colJam.Name = "colJam"
        ' 
        ' colNama
        ' 
        colNama.HeaderText = "Nama"
        colNama.MinimumWidth = 6
        colNama.Name = "colNama"
        ' 
        ' colInstansi
        ' 
        colInstansi.HeaderText = "Instansi"
        colInstansi.MinimumWidth = 6
        colInstansi.Name = "colInstansi"
        ' 
        ' colStatus
        ' 
        colStatus.HeaderText = "Status"
        colStatus.MinimumWidth = 6
        colStatus.Name = "colStatus"
        ' 
        ' colTujuan
        ' 
        colTujuan.HeaderText = "Tujuan"
        colTujuan.MinimumWidth = 6
        colTujuan.Name = "colTujuan"
        ' 
        ' lblJumlahPengunjung
        ' 
        lblJumlahPengunjung.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblJumlahPengunjung.AutoSize = True
        lblJumlahPengunjung.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblJumlahPengunjung.Location = New Point(255, 27)
        lblJumlahPengunjung.Name = "lblJumlahPengunjung"
        lblJumlahPengunjung.Size = New Size(116, 23)
        lblJumlahPengunjung.TabIndex = 1
        lblJumlahPengunjung.Text = "0 Pengunjung"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(15, 22)
        Label8.Name = "Label8"
        Label8.Size = New Size(218, 31)
        Label8.TabIndex = 0
        Label8.Text = "Kunjungan Hari ini"
        ' 
        ' Panel4
        ' 
        Panel4.Controls.Add(Label8)
        Panel4.Controls.Add(lblJumlahPengunjung)
        Panel4.Dock = DockStyle.Top
        Panel4.Location = New Point(0, 0)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(394, 90)
        Panel4.TabIndex = 3
        ' 
        ' FormKunjungan
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(1084, 687)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        MinimumSize = New Size(815, 436)
        Name = "FormKunjungan"
        Text = "FormKunjungan"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        PanelNonAnggota.ResumeLayout(False)
        PanelNonAnggota.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        PanelAnggota.ResumeLayout(False)
        PanelAnggota.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        Panel2.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rbAnggota As RadioButton
    Friend WithEvents Label1 As Label
    Friend WithEvents rbBukanAnggota As RadioButton
    Friend WithEvents tbNoAnggota As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents PanelAnggota As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblNamaAnggota As Label
    Friend WithEvents PanelNonAnggota As Panel
    Friend WithEvents tbNamaPengunjung As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents lblJenisStatus As Label
    Friend WithEvents tbInstansi As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents rbMembaca As RadioButton
    Friend WithEvents rbLainnya As RadioButton
    Friend WithEvents rbMengembalikan As RadioButton
    Friend WithEvents rbMeminjam As RadioButton
    Friend WithEvents tbKeterangan As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents btnSimpan As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents lblJumlahPengunjung As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents colJam As DataGridViewTextBoxColumn
    Friend WithEvents colNama As DataGridViewTextBoxColumn
    Friend WithEvents colInstansi As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents colTujuan As DataGridViewTextBoxColumn
    Friend WithEvents Panel4 As Panel
End Class
