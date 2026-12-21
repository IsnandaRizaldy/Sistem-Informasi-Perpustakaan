<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormBeranda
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
        PanelBody = New Panel()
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
        lblAngkaTotalAnggota = New Label()
        Label5 = New Label()
        PanelInformasiBukuDipinjam = New Panel()
        iconBukuDipinjam = New PictureBox()
        lblAngkaTotalDipinjam = New Label()
        Label4 = New Label()
        PanelInformasiTotalBuku = New Panel()
        PictureBox3 = New PictureBox()
        lblAngkaTotalBuku = New Label()
        Label3 = New Label()
        PanelBody.SuspendLayout()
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
        SuspendLayout()
        ' 
        ' PanelBody
        ' 
        PanelBody.Controls.Add(PanelKonten)
        PanelBody.Dock = DockStyle.Fill
        PanelBody.Location = New Point(0, 0)
        PanelBody.Name = "PanelBody"
        PanelBody.Size = New Size(797, 389)
        PanelBody.TabIndex = 9
        ' 
        ' PanelKonten
        ' 
        PanelKonten.BackColor = SystemColors.Control
        PanelKonten.Controls.Add(DataGridView1)
        PanelKonten.Controls.Add(PanelPintasanGridView)
        PanelKonten.Controls.Add(tlpInformasiStatistik)
        PanelKonten.Dock = DockStyle.Fill
        PanelKonten.Location = New Point(0, 0)
        PanelKonten.Name = "PanelKonten"
        PanelKonten.Size = New Size(797, 389)
        PanelKonten.TabIndex = 2
        ' 
        ' DataGridView1
        ' 
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(0, 254)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(797, 135)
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
        PanelPintasanGridView.Size = New Size(797, 59)
        PanelPintasanGridView.TabIndex = 6
        ' 
        ' Button2
        ' 
        Button2.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Button2.Cursor = Cursors.Hand
        Button2.Location = New Point(684, 17)
        Button2.Name = "Button2"
        Button2.Size = New Size(99, 27)
        Button2.TabIndex = 11
        Button2.Text = "Cari"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' txtPintasanGridView
        ' 
        txtPintasanGridView.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        txtPintasanGridView.ForeColor = SystemColors.ScrollBar
        txtPintasanGridView.Location = New Point(284, 15)
        txtPintasanGridView.Name = "txtPintasanGridView"
        txtPintasanGridView.PlaceholderText = "Cari"
        txtPintasanGridView.Size = New Size(385, 27)
        txtPintasanGridView.TabIndex = 10
        ' 
        ' Label12
        ' 
        Label12.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Label12.AutoSize = True
        Label12.Cursor = Cursors.Hand
        Label12.Location = New Point(154, 18)
        Label12.Name = "Label12"
        Label12.Size = New Size(118, 20)
        Label12.TabIndex = 8
        Label12.Text = "Histori Pinjaman"
        ' 
        ' Label7
        ' 
        Label7.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Label7.AutoSize = True
        Label7.Cursor = Cursors.Hand
        Label7.Location = New Point(14, 18)
        Label7.Name = "Label7"
        Label7.RightToLeft = RightToLeft.No
        Label7.Size = New Size(135, 20)
        Label7.TabIndex = 9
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
        tlpInformasiStatistik.Size = New Size(797, 195)
        tlpInformasiStatistik.TabIndex = 9
        ' 
        ' PanelInformasiAnggota
        ' 
        PanelInformasiAnggota.BackColor = Color.DarkGray
        PanelInformasiAnggota.Controls.Add(PictureBox7)
        PanelInformasiAnggota.Controls.Add(PictureBox6)
        PanelInformasiAnggota.Controls.Add(PictureBox1)
        PanelInformasiAnggota.Controls.Add(lblAngkaTotalAnggota)
        PanelInformasiAnggota.Controls.Add(Label5)
        PanelInformasiAnggota.Dock = DockStyle.Fill
        PanelInformasiAnggota.ForeColor = Color.Black
        PanelInformasiAnggota.Location = New Point(3, 3)
        PanelInformasiAnggota.Name = "PanelInformasiAnggota"
        PanelInformasiAnggota.Size = New Size(259, 189)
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
        PictureBox1.Dock = DockStyle.Fill
        PictureBox1.Image = My.Resources.Resources.warnaTeamworkIcon
        PictureBox1.Location = New Point(0, 40)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(259, 109)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' lblAngkaTotalAnggota
        ' 
        lblAngkaTotalAnggota.Dock = DockStyle.Bottom
        lblAngkaTotalAnggota.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        lblAngkaTotalAnggota.Location = New Point(0, 149)
        lblAngkaTotalAnggota.Name = "lblAngkaTotalAnggota"
        lblAngkaTotalAnggota.Size = New Size(259, 40)
        lblAngkaTotalAnggota.TabIndex = 0
        lblAngkaTotalAnggota.Text = "Angka"
        lblAngkaTotalAnggota.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label5
        ' 
        Label5.Dock = DockStyle.Top
        Label5.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label5.Location = New Point(0, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(259, 40)
        Label5.TabIndex = 0
        Label5.Text = "Total Anggota"
        Label5.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PanelInformasiBukuDipinjam
        ' 
        PanelInformasiBukuDipinjam.BackColor = Color.DarkGray
        PanelInformasiBukuDipinjam.Controls.Add(iconBukuDipinjam)
        PanelInformasiBukuDipinjam.Controls.Add(lblAngkaTotalDipinjam)
        PanelInformasiBukuDipinjam.Controls.Add(Label4)
        PanelInformasiBukuDipinjam.Dock = DockStyle.Fill
        PanelInformasiBukuDipinjam.Location = New Point(533, 3)
        PanelInformasiBukuDipinjam.Name = "PanelInformasiBukuDipinjam"
        PanelInformasiBukuDipinjam.Size = New Size(261, 189)
        PanelInformasiBukuDipinjam.TabIndex = 3
        ' 
        ' iconBukuDipinjam
        ' 
        iconBukuDipinjam.Dock = DockStyle.Fill
        iconBukuDipinjam.Image = My.Resources.Resources.warnaBorrow
        iconBukuDipinjam.Location = New Point(0, 40)
        iconBukuDipinjam.Name = "iconBukuDipinjam"
        iconBukuDipinjam.Size = New Size(261, 109)
        iconBukuDipinjam.SizeMode = PictureBoxSizeMode.Zoom
        iconBukuDipinjam.TabIndex = 1
        iconBukuDipinjam.TabStop = False
        ' 
        ' lblAngkaTotalDipinjam
        ' 
        lblAngkaTotalDipinjam.Dock = DockStyle.Bottom
        lblAngkaTotalDipinjam.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        lblAngkaTotalDipinjam.Location = New Point(0, 149)
        lblAngkaTotalDipinjam.Name = "lblAngkaTotalDipinjam"
        lblAngkaTotalDipinjam.Size = New Size(261, 40)
        lblAngkaTotalDipinjam.TabIndex = 0
        lblAngkaTotalDipinjam.Text = "Angka"
        lblAngkaTotalDipinjam.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label4
        ' 
        Label4.Dock = DockStyle.Top
        Label4.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label4.Location = New Point(0, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(261, 40)
        Label4.TabIndex = 0
        Label4.Text = "Buku Dipinjam"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PanelInformasiTotalBuku
        ' 
        PanelInformasiTotalBuku.BackColor = Color.DarkGray
        PanelInformasiTotalBuku.Controls.Add(PictureBox3)
        PanelInformasiTotalBuku.Controls.Add(lblAngkaTotalBuku)
        PanelInformasiTotalBuku.Controls.Add(Label3)
        PanelInformasiTotalBuku.Dock = DockStyle.Fill
        PanelInformasiTotalBuku.Location = New Point(268, 3)
        PanelInformasiTotalBuku.Name = "PanelInformasiTotalBuku"
        PanelInformasiTotalBuku.Size = New Size(259, 189)
        PanelInformasiTotalBuku.TabIndex = 2
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Dock = DockStyle.Fill
        PictureBox3.Image = My.Resources.Resources.warnaBookStack
        PictureBox3.Location = New Point(0, 40)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(259, 109)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 1
        PictureBox3.TabStop = False
        ' 
        ' lblAngkaTotalBuku
        ' 
        lblAngkaTotalBuku.Dock = DockStyle.Bottom
        lblAngkaTotalBuku.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        lblAngkaTotalBuku.Location = New Point(0, 149)
        lblAngkaTotalBuku.Name = "lblAngkaTotalBuku"
        lblAngkaTotalBuku.Size = New Size(259, 40)
        lblAngkaTotalBuku.TabIndex = 0
        lblAngkaTotalBuku.Text = "Angka"
        lblAngkaTotalBuku.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label3
        ' 
        Label3.Dock = DockStyle.Top
        Label3.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label3.Location = New Point(0, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(259, 40)
        Label3.TabIndex = 0
        Label3.Text = "Total Buku"
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' FormBeranda
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(797, 389)
        Controls.Add(PanelBody)
        MinimumSize = New Size(815, 436)
        Name = "FormBeranda"
        Text = "FormBeranda"
        PanelBody.ResumeLayout(False)
        PanelKonten.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        PanelPintasanGridView.ResumeLayout(False)
        PanelPintasanGridView.PerformLayout()
        tlpInformasiStatistik.ResumeLayout(False)
        PanelInformasiAnggota.ResumeLayout(False)
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        PanelInformasiBukuDipinjam.ResumeLayout(False)
        CType(iconBukuDipinjam, ComponentModel.ISupportInitialize).EndInit()
        PanelInformasiTotalBuku.ResumeLayout(False)
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelBody As Panel
    Friend WithEvents PanelKonten As Panel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents PanelPintasanGridView As Panel
    Friend WithEvents tlpInformasiStatistik As TableLayoutPanel
    Friend WithEvents PanelInformasiAnggota As Panel
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label5 As Label
    Friend WithEvents PanelInformasiBukuDipinjam As Panel
    Friend WithEvents iconBukuDipinjam As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents PanelInformasiTotalBuku As Panel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents txtPintasanGridView As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblAngkaTotalAnggota As Label
    Friend WithEvents lblAngkaTotalBuku As Label
    Friend WithEvents lblAngkaTotalDipinjam As Label
End Class
