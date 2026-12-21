<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPeminjaman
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
        Panel1 = New Panel()
        DateTimePicker2 = New DateTimePicker()
        DateTimePicker1 = New DateTimePicker()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        PanelKontenPeminjaman = New Panel()
        Panel3 = New Panel()
        Label6 = New Label()
        Label5 = New Label()
        dgvKonfirmasiPeminjaman = New DataGridView()
        No = New DataGridViewTextBoxColumn()
        KodeBuku = New DataGridViewTextBoxColumn()
        judulBuku = New DataGridViewTextBoxColumn()
        aksiPeminjaman = New DataGridViewTextBoxColumn()
        dgvRiwayatPeminjaman = New DataGridView()
        namaPeminjam = New DataGridViewTextBoxColumn()
        namaBuku = New DataGridViewTextBoxColumn()
        tanggalPeminjaman = New DataGridViewTextBoxColumn()
        tanggalPengembalian = New DataGridViewTextBoxColumn()
        txtIDAnggota = New TextBox()
        txt = New TextBox()
        TextBox3 = New TextBox()
        Panel1.SuspendLayout()
        PanelKontenPeminjaman.SuspendLayout()
        Panel3.SuspendLayout()
        CType(dgvKonfirmasiPeminjaman, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvRiwayatPeminjaman, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(txtIDAnggota)
        Panel1.Controls.Add(DateTimePicker2)
        Panel1.Controls.Add(DateTimePicker1)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(502, 160)
        Panel1.TabIndex = 2
        ' 
        ' DateTimePicker2
        ' 
        DateTimePicker2.Enabled = False
        DateTimePicker2.Location = New Point(178, 60)
        DateTimePicker2.Name = "DateTimePicker2"
        DateTimePicker2.Size = New Size(250, 27)
        DateTimePicker2.TabIndex = 2
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(178, 25)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(250, 27)
        DateTimePicker1.TabIndex = 2
        DateTimePicker1.Value = New Date(2026, 12, 21, 9, 47, 56, 0)
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(13, 108)
        Label4.Name = "Label4"
        Label4.Size = New Size(86, 20)
        Label4.TabIndex = 0
        Label4.Text = "ID Anggota"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(13, 65)
        Label3.Name = "Label3"
        Label3.Size = New Size(159, 20)
        Label3.TabIndex = 0
        Label3.Text = "Tanggal Pengembalian"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(13, 30)
        Label2.Name = "Label2"
        Label2.Size = New Size(110, 20)
        Label2.TabIndex = 0
        Label2.Text = "Tanggal Pinjam"
        ' 
        ' PanelKontenPeminjaman
        ' 
        PanelKontenPeminjaman.Controls.Add(Panel3)
        PanelKontenPeminjaman.Controls.Add(Panel1)
        PanelKontenPeminjaman.Controls.Add(dgvKonfirmasiPeminjaman)
        PanelKontenPeminjaman.Dock = DockStyle.Top
        PanelKontenPeminjaman.Location = New Point(0, 0)
        PanelKontenPeminjaman.Name = "PanelKontenPeminjaman"
        PanelKontenPeminjaman.Size = New Size(797, 321)
        PanelKontenPeminjaman.TabIndex = 3
        ' 
        ' Panel3
        ' 
        Panel3.Controls.Add(TextBox3)
        Panel3.Controls.Add(txt)
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(Label5)
        Panel3.Dock = DockStyle.Fill
        Panel3.Location = New Point(0, 160)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(502, 161)
        Panel3.TabIndex = 3
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(12, 32)
        Label6.Name = "Label6"
        Label6.Size = New Size(101, 20)
        Label6.TabIndex = 0
        Label6.Text = "ID/Kode Buku"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(12, 65)
        Label5.Name = "Label5"
        Label5.Size = New Size(111, 20)
        Label5.TabIndex = 0
        Label5.Text = "Nama Anggota"
        ' 
        ' dgvKonfirmasiPeminjaman
        ' 
        dgvKonfirmasiPeminjaman.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvKonfirmasiPeminjaman.ColumnHeadersHeight = 29
        dgvKonfirmasiPeminjaman.Columns.AddRange(New DataGridViewColumn() {No, KodeBuku, judulBuku, aksiPeminjaman})
        dgvKonfirmasiPeminjaman.Dock = DockStyle.Right
        dgvKonfirmasiPeminjaman.Location = New Point(502, 0)
        dgvKonfirmasiPeminjaman.Name = "dgvKonfirmasiPeminjaman"
        dgvKonfirmasiPeminjaman.RowHeadersWidth = 51
        dgvKonfirmasiPeminjaman.Size = New Size(295, 321)
        dgvKonfirmasiPeminjaman.TabIndex = 0
        ' 
        ' No
        ' 
        No.HeaderText = "No"
        No.MinimumWidth = 6
        No.Name = "No"
        ' 
        ' KodeBuku
        ' 
        KodeBuku.HeaderText = "Kode Buku"
        KodeBuku.MinimumWidth = 6
        KodeBuku.Name = "KodeBuku"
        ' 
        ' judulBuku
        ' 
        judulBuku.HeaderText = "Judul Buku"
        judulBuku.MinimumWidth = 6
        judulBuku.Name = "judulBuku"
        ' 
        ' aksiPeminjaman
        ' 
        aksiPeminjaman.HeaderText = "Aksi"
        aksiPeminjaman.MinimumWidth = 6
        aksiPeminjaman.Name = "aksiPeminjaman"
        ' 
        ' dgvRiwayatPeminjaman
        ' 
        dgvRiwayatPeminjaman.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvRiwayatPeminjaman.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvRiwayatPeminjaman.Columns.AddRange(New DataGridViewColumn() {namaPeminjam, namaBuku, tanggalPeminjaman, tanggalPengembalian})
        dgvRiwayatPeminjaman.Dock = DockStyle.Fill
        dgvRiwayatPeminjaman.Location = New Point(0, 321)
        dgvRiwayatPeminjaman.Name = "dgvRiwayatPeminjaman"
        dgvRiwayatPeminjaman.RowHeadersWidth = 51
        dgvRiwayatPeminjaman.Size = New Size(797, 128)
        dgvRiwayatPeminjaman.TabIndex = 4
        ' 
        ' namaPeminjam
        ' 
        namaPeminjam.HeaderText = "Nama"
        namaPeminjam.MinimumWidth = 6
        namaPeminjam.Name = "namaPeminjam"
        ' 
        ' namaBuku
        ' 
        namaBuku.HeaderText = "Nama Buku"
        namaBuku.MinimumWidth = 6
        namaBuku.Name = "namaBuku"
        ' 
        ' tanggalPeminjaman
        ' 
        tanggalPeminjaman.HeaderText = "Tanggal Meminjam"
        tanggalPeminjaman.MinimumWidth = 6
        tanggalPeminjaman.Name = "tanggalPeminjaman"
        ' 
        ' tanggalPengembalian
        ' 
        tanggalPengembalian.HeaderText = "Tanggal Pengembalian"
        tanggalPengembalian.MinimumWidth = 6
        tanggalPengembalian.Name = "tanggalPengembalian"
        ' 
        ' txtIDAnggota
        ' 
        txtIDAnggota.Location = New Point(178, 105)
        txtIDAnggota.Name = "txtIDAnggota"
        txtIDAnggota.Size = New Size(250, 27)
        txtIDAnggota.TabIndex = 3
        ' 
        ' txt
        ' 
        txt.Location = New Point(178, 29)
        txt.Name = "txt"
        txt.Size = New Size(250, 27)
        txt.TabIndex = 3
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(178, 62)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(250, 27)
        TextBox3.TabIndex = 3
        ' 
        ' FormPeminjaman
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(797, 449)
        Controls.Add(dgvRiwayatPeminjaman)
        Controls.Add(PanelKontenPeminjaman)
        MinimumSize = New Size(815, 496)
        Name = "FormPeminjaman"
        Text = "Peminjaman"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        PanelKontenPeminjaman.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(dgvKonfirmasiPeminjaman, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvRiwayatPeminjaman, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PanelKontenPeminjaman As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents dgvKonfirmasiPeminjaman As DataGridView
    Friend WithEvents No As DataGridViewTextBoxColumn
    Friend WithEvents KodeBuku As DataGridViewTextBoxColumn
    Friend WithEvents judulBuku As DataGridViewTextBoxColumn
    Friend WithEvents aksiPeminjaman As DataGridViewTextBoxColumn
    Friend WithEvents DateTimePicker2 As DateTimePicker
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents dgvRiwayatPeminjaman As DataGridView
    Friend WithEvents txtIDAnggota As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents txt As TextBox
    Friend WithEvents namaPeminjam As DataGridViewTextBoxColumn
    Friend WithEvents namaBuku As DataGridViewTextBoxColumn
    Friend WithEvents tanggalPeminjaman As DataGridViewTextBoxColumn
    Friend WithEvents tanggalPengembalian As DataGridViewTextBoxColumn
End Class
