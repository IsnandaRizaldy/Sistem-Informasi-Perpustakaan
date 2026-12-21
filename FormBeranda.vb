Imports MySql.Data.MySqlClient
Imports System.Data

Public Class FormBeranda

    ' Variabel untuk menyimpan mode tampilan aktif ("kunjungan" atau "pinjaman")
    Private modeTampilan As String = "kunjungan"

    Private Sub FormBeranda_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 1. Hitung statistik untuk kartu beranda
        Using conn As MySqlConnection = GetConnection()
            conn.Open()

            Dim hitungAnggota As String = "SELECT COUNT(id_anggota) FROM anggota;"
            Dim hitungBuku As String = "SELECT COUNT(id_buku) FROM buku;"
            Dim hitungDipinjam As String = "SELECT COUNT(id_peminjaman) FROM peminjaman WHERE status = 'dipinjam';"

            Dim totalAnggota As Integer = 0
            Dim totalBuku As Integer = 0
            Dim totalDipinjam As Integer = 0

            Using cmd As MySqlCommand = New MySqlCommand(hitungAnggota, conn)
                totalAnggota = Convert.ToInt32(cmd.ExecuteScalar())
            End Using

            Using cmd As MySqlCommand = New MySqlCommand(hitungBuku, conn)
                totalBuku = Convert.ToInt32(cmd.ExecuteScalar())
            End Using

            Using cmd As MySqlCommand = New MySqlCommand(hitungDipinjam, conn)
                totalDipinjam = Convert.ToInt32(cmd.ExecuteScalar())
            End Using

            lblAngkaTotalAnggota.Text = totalAnggota.ToString()
            lblAngkaTotalBuku.Text = totalBuku.ToString()
            lblAngkaTotalDipinjam.Text = totalDipinjam.ToString()
        End Using

        ' 2. Pengaturan awal DataGridView
        DataGridView1.RowHeadersVisible = False
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.ReadOnly = True
        DataGridView1.AllowUserToAddRows = False

        ' 3. Tampilkan data default: Kunjungan Terakhir
        modeTampilan = "kunjungan"
        TampilkanKunjungan()
    End Sub

    ' =========================================================================
    ' FUNGSI UNTUK MENAMPILKAN KUNJUNGAN TERAKHIR
    ' =========================================================================
    Private Sub TampilkanKunjungan(Optional keyword As String = "")
        Dim query As String =
            "SELECT " &
            "  k.id_kunjungan AS 'ID', " &
            "  k.waktu_masuk AS 'Waktu Masuk', " &
            "  COALESCE(a.no_anggota, '-') AS 'No. Anggota', " &
            "  COALESCE(a.nama_anggota, k.nama_pengunjung, 'Tanpa Nama') AS 'Nama Pengunjung', " &
            "  COALESCE(a.instansi, k.asal_instansi, '-') AS 'Instansi/Asal', " &
            "  k.tujuan AS 'Tujuan', " &
            "  COALESCE(k.keterangan, '-') AS 'Keterangan', " &
            "  COALESCE(u.nama_lengkap, '-') AS 'Petugas' " &
            "FROM kunjungan k " &
            "LEFT JOIN anggota a ON k.id_anggota = a.id_anggota " &
            "LEFT JOIN users u ON k.id_user = u.id_user "

        If Not String.IsNullOrWhiteSpace(keyword) Then
            query &= "WHERE a.nama_anggota LIKE @keyword " &
                     "OR k.nama_pengunjung LIKE @keyword " &
                     "OR a.no_anggota LIKE @keyword " &
                     "OR k.asal_instansi LIKE @keyword " &
                     "OR k.tujuan LIKE @keyword "
        End If

        query &= "ORDER BY k.waktu_masuk DESC;"

        MuatDataKeGrid(query, keyword)
    End Sub

    ' =========================================================================
    ' FUNGSI UNTUK MENAMPILKAN HISTORI PEMINJAMAN (Menggunakan VIEW)
    ' =========================================================================
    Private Sub TampilkanHistoriPinjaman(Optional keyword As String = "")
        Dim query As String =
            "SELECT " &
            "  kode_peminjaman AS 'Kode Pinjam', " &
            "  no_anggota AS 'No. Anggota', " &
            "  nama_anggota AS 'Nama Anggota', " &
            "  jenis_anggota AS 'Jenis', " &
            "  kode_buku AS 'Kode Buku', " &
            "  judul AS 'Judul Buku', " &
            "  jumlah AS 'Jml', " &
            "  tanggal_pinjam AS 'Tgl Pinjam', " &
            "  tanggal_jatuh_tempo AS 'Jatuh Tempo', " &
            "  jumlah_perpanjangan AS 'Perpanjangan', " &
            "  status_transaksi AS 'Status', " &
            "  jumlah_terkembali AS 'Terkembali' " &
            "FROM v_riwayat_peminjaman "

        If Not String.IsNullOrWhiteSpace(keyword) Then
            query &= "WHERE kode_peminjaman LIKE @keyword " &
                     "OR no_anggota LIKE @keyword " &
                     "OR nama_anggota LIKE @keyword " &
                     "OR kode_buku LIKE @keyword " &
                     "OR judul LIKE @keyword " &
                     "OR status_transaksi LIKE @keyword "
        End If

        query &= "ORDER BY tanggal_pinjam DESC, kode_peminjaman DESC;"

        MuatDataKeGrid(query, keyword)
    End Sub

    ' =========================================================================
    ' SUBRUTIN BANTUAN UNTUK MENGISI DATAGRIDVIEW
    ' =========================================================================
    Private Sub MuatDataKeGrid(query As String, Optional keyword As String = "")
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    If Not String.IsNullOrWhiteSpace(keyword) Then
                        cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
                    End If

                    Dim da As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    DataGridView1.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' EVENT KLIK LABEL & PENCARIAN
    ' =========================================================================
    ' Klik Label7 (Kunjungan Terakhir)
    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click
        modeTampilan = "kunjungan"
        TampilkanKunjungan(txtPintasanGridView.Text.Trim())
    End Sub

    ' Klik Label12 (Histori Pinjaman)
    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles Label12.Click
        modeTampilan = "pinjaman"
        TampilkanHistoriPinjaman(txtPintasanGridView.Text.Trim())
    End Sub
    End Sub

    Sub txtPintasanGridView_Enter(sender As Object, e As EventArgs)

        If txtPintasanGridView.Text = "Cari" Then

            txtPintasanGridView.Text = ""
            txtPintasanGridView.ForeColor = SystemColors.ControlText

        End If

    End Sub

    Sub txtPintasanGridView_Leave(Sender As Object, e As EventArgs)

        If txtPintasanGridView.Text.Trim = "" Then

            txtPintasanGridView.Text = "Cari"
            txtPintasanGridView.ForeColor = SystemColors.ScrollBar

        End If

    ' Tombol Cari (sesuaikan nama kontrol jika berbeda di Designer Anda)
    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles Button2.Click
        CariData()
    End Sub

    Private Sub CariData()
        Dim keyword As String = txtPintasanGridView.Text.Trim()

        ' Abaikan jika teks masih berupa placeholder "Cari..."
        If keyword = "Cari..." Then Return

        If modeTampilan = "pinjaman" Then
            TampilkanHistoriPinjaman(keyword)
        Else
            TampilkanKunjungan(keyword)
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub PanelPintasanGridView_Paint(sender As Object, e As PaintEventArgs) Handles PanelPintasanGridView.Paint

    End Sub

    Private Sub txtPintasanGridView_TextChanged(sender As Object, e As EventArgs) Handles txtPintasanGridView.TextChanged
        CariData()
    End Sub
End Class