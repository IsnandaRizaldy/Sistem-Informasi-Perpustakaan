<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormKunjungan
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
        Button2 = New Button()
        Button1 = New Button()
        TextBox4 = New TextBox()
        Label6 = New Label()
        GroupBox2 = New GroupBox()
        rbLainnya = New RadioButton()
        rbMengembalikan = New RadioButton()
        rbMeminjam = New RadioButton()
        rbMembaca = New RadioButton()
        PanelAnggota = New Panel()
        Panel3 = New Panel()
        Label4 = New Label()
        Label3 = New Label()
        TextBox1 = New TextBox()
        Label2 = New Label()
        GroupBox1 = New GroupBox()
        rbAnggota = New RadioButton()
        rbBukanAnggota = New RadioButton()
        Label1 = New Label()
        PanelNonAnggota = New Panel()
        TextBox3 = New TextBox()
        Label5 = New Label()
        TextBox2 = New TextBox()
        Label7 = New Label()
        Panel2 = New Panel()
        DataGridView1 = New DataGridView()
        colJam = New DataGridViewTextBoxColumn()
        colNama = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        colTujuan = New DataGridViewTextBoxColumn()
        Label9 = New Label()
        Label8 = New Label()
        Panel1.SuspendLayout()
        GroupBox2.SuspendLayout()
        PanelAnggota.SuspendLayout()
        Panel3.SuspendLayout()
        GroupBox1.SuspendLayout()
        PanelNonAnggota.SuspendLayout()
        Panel2.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(Button2)
        Panel1.Controls.Add(Button1)
        Panel1.Controls.Add(TextBox4)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(GroupBox2)
        Panel1.Controls.Add(PanelAnggota)
        Panel1.Controls.Add(GroupBox1)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(399, 656)
        Panel1.TabIndex = 0
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Blue
        Button2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = SystemColors.ButtonHighlight
        Button2.Location = New Point(268, 584)
        Button2.Name = "Button2"
        Button2.Size = New Size(119, 56)
        Button2.TabIndex = 8
        Button2.Text = "Simpan"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(134, 584)
        Button1.Name = "Button1"
        Button1.Size = New Size(119, 56)
        Button1.TabIndex = 7
        Button1.Text = "Bersihkan"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' TextBox4
        ' 
        TextBox4.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox4.Location = New Point(6, 516)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(357, 34)
        TextBox4.TabIndex = 5
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(6, 485)
        Label6.Name = "Label6"
        Label6.Size = New Size(112, 28)
        Label6.TabIndex = 6
        Label6.Text = "Keterangan"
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
        rbLainnya.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbLainnya.Location = New Point(188, 75)
        rbLainnya.Name = "rbLainnya"
        rbLainnya.Size = New Size(99, 32)
        rbLainnya.TabIndex = 3
        rbLainnya.TabStop = True
        rbLainnya.Text = "Lainnya"
        rbLainnya.UseVisualStyleBackColor = True
        ' 
        ' rbMengembalikan
        ' 
        rbMengembalikan.AutoSize = True
        rbMengembalikan.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbMengembalikan.Location = New Point(11, 75)
        rbMengembalikan.Name = "rbMengembalikan"
        rbMengembalikan.Size = New Size(174, 32)
        rbMengembalikan.TabIndex = 2
        rbMengembalikan.TabStop = True
        rbMengembalikan.Text = "Mengembalikan"
        rbMengembalikan.UseVisualStyleBackColor = True
        ' 
        ' rbMeminjam
        ' 
        rbMeminjam.AutoSize = True
        rbMeminjam.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbMeminjam.Location = New Point(188, 26)
        rbMeminjam.Name = "rbMeminjam"
        rbMeminjam.Size = New Size(126, 32)
        rbMeminjam.TabIndex = 1
        rbMeminjam.TabStop = True
        rbMeminjam.Text = "Meminjam"
        rbMeminjam.UseVisualStyleBackColor = True
        ' 
        ' rbMembaca
        ' 
        rbMembaca.AutoSize = True
        rbMembaca.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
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
        PanelAnggota.Controls.Add(Panel3)
        PanelAnggota.Controls.Add(TextBox1)
        PanelAnggota.Controls.Add(Label2)
        PanelAnggota.Location = New Point(3, 164)
        PanelAnggota.Name = "PanelAnggota"
        PanelAnggota.Size = New Size(396, 163)
        PanelAnggota.TabIndex = 4
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = SystemColors.GradientInactiveCaption
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(Label3)
        Panel3.Location = New Point(10, 90)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(350, 63)
        Panel3.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(12, 33)
        Label4.Name = "Label4"
        Label4.Size = New Size(125, 20)
        Label4.TabIndex = 1
        Label4.Text = "Jenis - status aktif"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(11, 7)
        Label3.Name = "Label3"
        Label3.Size = New Size(132, 23)
        Label3.TabIndex = 0
        Label3.Text = "Nama Anggota"
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(3, 34)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(357, 34)
        TextBox1.TabIndex = 1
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
        rbAnggota.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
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
        rbBukanAnggota.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rbBukanAnggota.Location = New Point(154, 28)
        rbBukanAnggota.Name = "rbBukanAnggota"
        rbBukanAnggota.Size = New Size(168, 32)
        rbBukanAnggota.TabIndex = 2
        rbBukanAnggota.TabStop = True
        rbBukanAnggota.Text = "Bukan Anggota"
        rbBukanAnggota.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(13, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(252, 41)
        Label1.TabIndex = 0
        Label1.Text = "Form Kunjungan"
        ' 
        ' PanelNonAnggota
        ' 
        PanelNonAnggota.Controls.Add(TextBox3)
        PanelNonAnggota.Controls.Add(Label5)
        PanelNonAnggota.Controls.Add(TextBox2)
        PanelNonAnggota.Controls.Add(Label7)
        PanelNonAnggota.Location = New Point(351, 674)
        PanelNonAnggota.Name = "PanelNonAnggota"
        PanelNonAnggota.Size = New Size(396, 163)
        PanelNonAnggota.TabIndex = 5
        ' 
        ' TextBox3
        ' 
        TextBox3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox3.Location = New Point(3, 100)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(357, 34)
        TextBox3.TabIndex = 4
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
        ' TextBox2
        ' 
        TextBox2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox2.Location = New Point(3, 34)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(357, 34)
        TextBox2.TabIndex = 1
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
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(DataGridView1)
        Panel2.Controls.Add(Label9)
        Panel2.Controls.Add(Label8)
        Panel2.Location = New Point(442, 12)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(630, 656)
        Panel2.TabIndex = 6
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {colJam, colNama, colStatus, colTujuan})
        DataGridView1.Location = New Point(16, 71)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersVisible = False
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(592, 569)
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
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(492, 22)
        Label9.Name = "Label9"
        Label9.Size = New Size(116, 23)
        Label9.TabIndex = 1
        Label9.Text = "0 Pengunjung"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(16, 15)
        Label8.Name = "Label8"
        Label8.Size = New Size(218, 31)
        Label8.TabIndex = 0
        Label8.Text = "Kunjungan Hari ini"
        ' 
        ' FormKunjungan
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1084, 697)
        Controls.Add(Panel2)
        Controls.Add(PanelNonAnggota)
        Controls.Add(Panel1)
        Name = "FormKunjungan"
        Text = "FormKunjungan"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        PanelAnggota.ResumeLayout(False)
        PanelAnggota.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        PanelNonAnggota.ResumeLayout(False)
        PanelNonAnggota.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rbAnggota As RadioButton
    Friend WithEvents Label1 As Label
    Friend WithEvents rbBukanAnggota As RadioButton
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents PanelAnggota As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents PanelNonAnggota As Panel
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents rbMembaca As RadioButton
    Friend WithEvents rbLainnya As RadioButton
    Friend WithEvents rbMengembalikan As RadioButton
    Friend WithEvents rbMeminjam As RadioButton
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents colJam As DataGridViewTextBoxColumn
    Friend WithEvents colNama As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents colTujuan As DataGridViewTextBoxColumn
End Class
