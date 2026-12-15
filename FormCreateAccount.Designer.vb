<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormCreateAccount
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
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        tbNama = New TextBox()
        tbNamaAkun = New TextBox()
        cbPeran = New ComboBox()
        tbKataSandi = New TextBox()
        DataGridView1 = New DataGridView()
        colId = New DataGridViewTextBoxColumn()
        namaLengkap = New DataGridViewTextBoxColumn()
        username = New DataGridViewTextBoxColumn()
        password = New DataGridViewTextBoxColumn()
        role = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        colEdit = New DataGridViewButtonColumn()
        colReset = New DataGridViewButtonColumn()
        colAksiStatus = New DataGridViewButtonColumn()
        tbCari = New TextBox()
        Label10 = New Label()
        BtnSimpan = New Button()
        Panel1 = New Panel()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        btnPerubahan = New Button()
        btnBatal = New Button()
        Panel2 = New Panel()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        FlowLayoutPanel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(27), CByte(73), CByte(101))
        Label1.Location = New Point(12, 26)
        Label1.Name = "Label1"
        Label1.Size = New Size(208, 28)
        Label1.TabIndex = 0
        Label1.Text = "MANAJEMEN AKSES"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Times New Roman", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(98), CByte(182), CByte(203))
        Label2.Location = New Point(12, 63)
        Label2.Name = "Label2"
        Label2.Size = New Size(364, 34)
        Label2.TabIndex = 1
        Label2.Text = "Buat Akun Admin / Petugas"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Location = New Point(12, 103)
        Label3.Name = "Label3"
        Label3.Size = New Size(453, 20)
        Label3.TabIndex = 2
        Label3.Text = "Tambahkan pengguna yang dapat mengakses sistem perpustakaan."
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(8, 18)
        Label4.Name = "Label4"
        Label4.Size = New Size(152, 23)
        Label4.TabIndex = 3
        Label4.Text = "Nama Lengkap"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Century Schoolbook", 12F)
        Label6.Location = New Point(8, 99)
        Label6.Name = "Label6"
        Label6.Size = New Size(115, 23)
        Label6.TabIndex = 5
        Label6.Text = "Kata Sandi"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Century Schoolbook", 12F)
        Label7.Location = New Point(232, 18)
        Label7.Name = "Label7"
        Label7.Size = New Size(122, 23)
        Label7.TabIndex = 6
        Label7.Text = "Nama Akun"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Century Schoolbook", 12F)
        Label8.Location = New Point(452, 23)
        Label8.Name = "Label8"
        Label8.Size = New Size(65, 23)
        Label8.TabIndex = 7
        Label8.Text = "Peran"
        ' 
        ' tbNama
        ' 
        tbNama.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        tbNama.Location = New Point(8, 49)
        tbNama.Name = "tbNama"
        tbNama.Size = New Size(200, 27)
        tbNama.TabIndex = 8
        ' 
        ' tbNamaAkun
        ' 
        tbNamaAkun.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        tbNamaAkun.Location = New Point(232, 49)
        tbNamaAkun.Name = "tbNamaAkun"
        tbNamaAkun.Size = New Size(200, 27)
        tbNamaAkun.TabIndex = 9
        ' 
        ' cbPeran
        ' 
        cbPeran.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        cbPeran.DropDownStyle = ComboBoxStyle.DropDownList
        cbPeran.FormattingEnabled = True
        cbPeran.Items.AddRange(New Object() {"petugas", "admin", "direktur"})
        cbPeran.Location = New Point(452, 49)
        cbPeran.Name = "cbPeran"
        cbPeran.Size = New Size(151, 28)
        cbPeran.TabIndex = 11
        ' 
        ' tbKataSandi
        ' 
        tbKataSandi.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        tbKataSandi.Location = New Point(8, 123)
        tbKataSandi.Name = "tbKataSandi"
        tbKataSandi.Size = New Size(445, 27)
        tbKataSandi.TabIndex = 12
        tbKataSandi.UseSystemPasswordChar = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AllowUserToResizeColumns = False
        DataGridView1.AllowUserToResizeRows = False
        DataGridView1.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeight = 29
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {colId, namaLengkap, username, password, role, colStatus, colEdit, colReset, colAksiStatus})
        DataGridView1.Location = New Point(0, 0)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersVisible = False
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(933, 321)
        DataGridView1.TabIndex = 15
        ' 
        ' colId
        ' 
        colId.DataPropertyName = "id_user"
        colId.HeaderText = "id"
        colId.MinimumWidth = 6
        colId.Name = "colId"
        colId.ReadOnly = True
        colId.Visible = False
        ' 
        ' namaLengkap
        ' 
        namaLengkap.DataPropertyName = "nama_lengkap"
        namaLengkap.FillWeight = 75.0254F
        namaLengkap.HeaderText = "Nama Lengkap"
        namaLengkap.MinimumWidth = 6
        namaLengkap.Name = "namaLengkap"
        namaLengkap.ReadOnly = True
        ' 
        ' username
        ' 
        username.DataPropertyName = "username"
        username.FillWeight = 75.27717F
        username.HeaderText = "Nama Akun"
        username.MinimumWidth = 6
        username.Name = "username"
        username.ReadOnly = True
        ' 
        ' password
        ' 
        password.DataPropertyName = "password_hash"
        password.FillWeight = 99.8250656F
        password.HeaderText = "Password"
        password.MinimumWidth = 6
        password.Name = "password"
        password.ReadOnly = True
        password.Visible = False
        ' 
        ' role
        ' 
        role.DataPropertyName = "role"
        role.FillWeight = 75.67879F
        role.HeaderText = "Peran"
        role.MinimumWidth = 6
        role.Name = "role"
        role.ReadOnly = True
        ' 
        ' colStatus
        ' 
        colStatus.DataPropertyName = "status"
        colStatus.FillWeight = 75.838F
        colStatus.HeaderText = "Status"
        colStatus.MinimumWidth = 6
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        ' 
        ' colEdit
        ' 
        colEdit.FillWeight = 75F
        colEdit.HeaderText = "Aksi"
        colEdit.MinimumWidth = 50
        colEdit.Name = "colEdit"
        colEdit.ReadOnly = True
        colEdit.Text = "Edit"
        colEdit.UseColumnTextForButtonValue = True
        ' 
        ' colReset
        ' 
        colReset.FillWeight = 75F
        colReset.HeaderText = "Aksi"
        colReset.MinimumWidth = 50
        colReset.Name = "colReset"
        colReset.ReadOnly = True
        colReset.Text = "Reset Sandi"
        colReset.UseColumnTextForButtonValue = True
        ' 
        ' colAksiStatus
        ' 
        colAksiStatus.HeaderText = "Aksi"
        colAksiStatus.MinimumWidth = 6
        colAksiStatus.Name = "colAksiStatus"
        colAksiStatus.ReadOnly = True
        colAksiStatus.Resizable = DataGridViewTriState.True
        colAksiStatus.SortMode = DataGridViewColumnSortMode.Automatic
        colAksiStatus.Text = "Nonaktifkan"
        ' 
        ' tbCari
        ' 
        tbCari.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        tbCari.Location = New Point(12, 435)
        tbCari.Name = "tbCari"
        tbCari.Size = New Size(445, 27)
        tbCari.TabIndex = 17
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("Century Schoolbook", 12F)
        Label10.Location = New Point(12, 411)
        Label10.Name = "Label10"
        Label10.Size = New Size(50, 23)
        Label10.TabIndex = 16
        Label10.Text = "Cari"
        ' 
        ' BtnSimpan
        ' 
        BtnSimpan.BackColor = Color.Blue
        BtnSimpan.Cursor = Cursors.Hand
        BtnSimpan.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnSimpan.ForeColor = SystemColors.ButtonHighlight
        BtnSimpan.Location = New Point(3, 3)
        BtnSimpan.Name = "BtnSimpan"
        BtnSimpan.Size = New Size(184, 53)
        BtnSimpan.TabIndex = 18
        BtnSimpan.Text = "Tambah Petugas"
        BtnSimpan.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Panel1.Controls.Add(tbKataSandi)
        Panel1.Controls.Add(cbPeran)
        Panel1.Controls.Add(tbNamaAkun)
        Panel1.Controls.Add(tbNama)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(Label4)
        Panel1.Location = New Point(12, 138)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(791, 174)
        Panel1.TabIndex = 19
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.Controls.Add(BtnSimpan)
        FlowLayoutPanel1.Controls.Add(btnPerubahan)
        FlowLayoutPanel1.Controls.Add(btnBatal)
        FlowLayoutPanel1.Location = New Point(12, 318)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(791, 58)
        FlowLayoutPanel1.TabIndex = 20
        ' 
        ' btnPerubahan
        ' 
        btnPerubahan.BackColor = Color.Blue
        btnPerubahan.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPerubahan.ForeColor = SystemColors.ButtonHighlight
        btnPerubahan.Location = New Point(193, 3)
        btnPerubahan.Name = "btnPerubahan"
        btnPerubahan.Size = New Size(235, 53)
        btnPerubahan.TabIndex = 19
        btnPerubahan.Text = "Simpan Perubahan"
        btnPerubahan.UseVisualStyleBackColor = False
        btnPerubahan.Visible = False
        ' 
        ' btnBatal
        ' 
        btnBatal.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBatal.Location = New Point(434, 3)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(145, 53)
        btnBatal.TabIndex = 20
        btnBatal.Text = "Batal"
        btnBatal.UseVisualStyleBackColor = True
        btnBatal.Visible = False
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(DataGridView1)
        Panel2.Location = New Point(12, 468)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(933, 321)
        Panel2.TabIndex = 21
        ' 
        ' FormCreateAccount
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.Perpustakaan_Pusat_Ilmu_Presentasi__2_
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1326, 827)
        Controls.Add(Panel2)
        Controls.Add(FlowLayoutPanel1)
        Controls.Add(Panel1)
        Controls.Add(tbCari)
        Controls.Add(Label10)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        MinimumSize = New Size(815, 436)
        Name = "FormCreateAccount"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        WindowState = FormWindowState.Maximized
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        FlowLayoutPanel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents tbNama As TextBox
    Friend WithEvents tbNamaAkun As TextBox
    Friend WithEvents cbPeran As ComboBox
    Friend WithEvents tbKataSandi As TextBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents tbCari As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents BtnSimpan As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnPerubahan As Button
    Friend WithEvents btnBatal As Button
    Friend WithEvents colId As DataGridViewTextBoxColumn
    Friend WithEvents namaLengkap As DataGridViewTextBoxColumn
    Friend WithEvents username As DataGridViewTextBoxColumn
    Friend WithEvents password As DataGridViewTextBoxColumn
    Friend WithEvents role As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents colEdit As DataGridViewButtonColumn
    Friend WithEvents colReset As DataGridViewButtonColumn
    Friend WithEvents colAksiStatus As DataGridViewButtonColumn
End Class
