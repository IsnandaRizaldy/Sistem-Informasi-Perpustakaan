Imports MySql.Data.MySqlClient
Imports System.Data

Public Class form_pengembalian_buku

    Private selectedIdDetail As Integer = 0
    Private selectedIdBuku As Integer = 0
    Private selectedSisa As Integer = 0
    Private selectedJatuhTempo As DateTime

    Private activeKode As New HashSet(Of String)
    Private activeNoAnggota As New HashSet(Of String)

    Private isLoading As Boolean = False

    ' ==========================================
    ' FORM LOAD
    ' ==========================================
    Private Sub form_pengembalian_buku_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvBuku.AutoGenerateColumns = False
        dtpTanggalKembali.Value = DateTime.Today
        numJumlahKembali.Minimum = 0
        numJumlahKembali.Value = 0

        cmbKondisi.Items.Clear()
        cmbKondisi.Items.AddRange({"baik", "rusak", "hilang"})
        cmbKondisi.DropDownStyle = ComboBoxStyle.DropDownList

        cmbMetode.Items.Clear()
        cmbMetode.Items.AddRange({"", "tunai", "qris", "transfer"})
        cmbMetode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMetode.SelectedIndex = 0

        Dim readOnlyFields As TextBox() = {txtKodePinjam, txtNoAnggota, txtNamaAnggota, txtTanggalPinjam, txtJenisAnggota, txtDendaPerHari, txtHariTerlambat, txtTotalDenda}
        For Each tb In readOnlyFields
            tb.ReadOnly = True
            tb.BackColor = SystemColors.Control
            tb.TabStop = False
        Next

        txtCari.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        txtCari.AutoCompleteSource = AutoCompleteSource.CustomSource

        ResetForm()
        RefreshAutoComplete()

        Debug.WriteLine("[Load] Aktif: " & String.Join(", ", activeKode))
        If activeKode.Count = 0 Then
            MessageBox.Show("Tidak ada peminjaman aktif (status 'dipinjam' / 'sebagian_kembali') di database.",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' ==========================================
    ' AUTOCOMPLETE
    ' ==========================================
    Private Sub RefreshAutoComplete()
        activeKode.Clear()
        activeNoAnggota.Clear()
        Dim sumber As New AutoCompleteStringCollection()

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "SELECT p.kode_peminjaman, a.no_anggota " &
                    "FROM peminjaman p " &
                    "JOIN anggota a ON p.id_anggota = a.id_anggota " &
                    "WHERE p.status IN ('dipinjam', 'sebagian_kembali') " &
                    "ORDER BY p.kode_peminjaman"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim kode As String = reader("kode_peminjaman").ToString()
                            Dim noAgt As String = reader("no_anggota").ToString()
                            activeKode.Add(kode.ToUpper())
                            activeNoAnggota.Add(noAgt.ToUpper())
                            sumber.Add(kode)
                            sumber.Add(noAgt)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar peminjaman aktif: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        txtCari.AutoCompleteCustomSource = sumber
    End Sub

    ' ==========================================
    ' RESET FORM
    ' ==========================================
    Private Sub ResetForm()
        isLoading = True
        txtCari.Clear()
        txtKodePinjam.Clear()
        txtNoAnggota.Clear()
        txtNamaAnggota.Clear()
        txtTanggalPinjam.Clear()
        txtJenisAnggota.Clear()
        txtDendaPerHari.Clear()

        dgvBuku.DataSource = Nothing   ' <<< penting untuk bound mode

        dtpTanggalKembali.Value = DateTime.Today
        numJumlahKembali.Value = 0
        cmbKondisi.SelectedIndex = -1
        txtHariTerlambat.Clear()
        txtTotalDenda.Clear()
        cmbMetode.SelectedIndex = 0
        txtCatatan.Clear()

        selectedIdDetail = 0
        selectedIdBuku = 0
        selectedSisa = 0
        isLoading = False
    End Sub

    Private Sub ClearDataAnggota()
        isLoading = True
        txtKodePinjam.Clear()
        txtNoAnggota.Clear()
        txtNamaAnggota.Clear()
        txtTanggalPinjam.Clear()
        txtJenisAnggota.Clear()
        txtDendaPerHari.Clear()
        selectedIdDetail = 0
        selectedIdBuku = 0
        selectedSisa = 0
        numJumlahKembali.Maximum = 0
        numJumlahKembali.Value = 0
        txtHariTerlambat.Clear()
        txtTotalDenda.Clear()
        isLoading = False
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        ResetForm()
        RefreshAutoComplete()
        txtCari.Focus()
    End Sub

    ' ==========================================
    ' AUTOCOMPLETE + LOAD SAAT TEXT BERUBAH
    ' ==========================================
    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        If isLoading Then Return

        Dim key As String = txtCari.Text.Trim()
        If String.IsNullOrEmpty(key) Then
            ClearDataAnggota()
            dgvBuku.DataSource = Nothing
            Return
        End If

        Dim keyUpper As String = key.ToUpper()
        If activeKode.Contains(keyUpper) OrElse activeNoAnggota.Contains(keyUpper) Then
            LoadPeminjaman(key)
        Else
            ClearDataAnggota()
            dgvBuku.DataSource = Nothing
        End If
    End Sub

    Private Sub txtCari_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCari.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Dim key As String = txtCari.Text.Trim()
            If String.IsNullOrEmpty(key) Then
                MessageBox.Show("Masukkan Kode Peminjaman atau No Anggota terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim keyUpper As String = key.ToUpper()
            If Not activeKode.Contains(keyUpper) AndAlso Not activeNoAnggota.Contains(keyUpper) Then
                Dim daftar As String = If(activeKode.Count = 0, "(tidak ada)", String.Join(", ", activeKode))
                MessageBox.Show("Kode '" & key & "' tidak ada dalam daftar peminjaman aktif." & vbCrLf & vbCrLf &
                                "Kode aktif saat ini:" & vbCrLf & daftar,
                                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            LoadPeminjaman(key)
        End If
    End Sub

    ' ==========================================
    ' LOAD DATA ANGGOTA + DETAIL
    ' ==========================================
    Private Sub LoadPeminjaman(keyword As String)
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "SELECT p.id_peminjaman, p.kode_peminjaman, a.no_anggota, a.nama_anggota, " &
                    "       p.tanggal_pinjam, a.jenis_anggota, kp.denda_per_hari " &
                    "FROM peminjaman p " &
                    "JOIN anggota a ON p.id_anggota = a.id_anggota " &
                    "JOIN kebijakan_peminjaman kp ON a.jenis_anggota = kp.jenis_anggota " &
                    "WHERE (UPPER(p.kode_peminjaman) = UPPER(@cari) OR UPPER(a.no_anggota) = UPPER(@cari)) " &
                    "  AND p.status IN ('dipinjam', 'sebagian_kembali') " &
                    "ORDER BY p.id_peminjaman DESC LIMIT 1"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@cari", keyword)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim idPeminjaman As Integer = Convert.ToInt32(reader("id_peminjaman"))
                            isLoading = True
                            txtKodePinjam.Text = reader("kode_peminjaman").ToString()
                            txtNoAnggota.Text = reader("no_anggota").ToString()
                            txtNamaAnggota.Text = reader("nama_anggota").ToString()
                            txtTanggalPinjam.Text = Convert.ToDateTime(reader("tanggal_pinjam")).ToString("yyyy-MM-dd")
                            txtJenisAnggota.Text = reader("jenis_anggota").ToString()
                            txtDendaPerHari.Text = Convert.ToDecimal(reader("denda_per_hari")).ToString("N0")
                            isLoading = False

                            reader.Close()
                            LoadDetailBuku(idPeminjaman)
                        Else
                            ClearDataAnggota()
                            dgvBuku.DataSource = Nothing
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            isLoading = False
            MessageBox.Show("Gagal memuat data peminjaman: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ==========================================
    ' LOAD DETAIL BUKU (SISA > 0) — BINDING KE DATATABLE
    ' ==========================================
    Private Sub LoadDetailBuku(idPeminjaman As Integer)
        Dim dt As New DataTable()
        dt.Columns.Add("id_detail", GetType(Integer))
        dt.Columns.Add("id_buku", GetType(Integer))
        dt.Columns.Add("kode_buku", GetType(String))
        dt.Columns.Add("judul", GetType(String))
        dt.Columns.Add("jumlah", GetType(Integer))
        dt.Columns.Add("tanggal_jatuh_tempo", GetType(String))
        dt.Columns.Add("sudah_kembali", GetType(Integer))
        dt.Columns.Add("sisa", GetType(Integer))
        dt.Columns.Add("terlambat", GetType(Integer))

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "SELECT * FROM (" &
                    "   SELECT dp.id_detail, b.id_buku, b.kode_buku, b.judul, dp.jumlah, " &
                    "          dp.tanggal_jatuh_tempo, " &
                    "          COALESCE(SUM(pg.jumlah_kembali), 0) AS sudah_kembali, " &
                    "          (dp.jumlah - COALESCE(SUM(pg.jumlah_kembali), 0)) AS sisa " &
                    "   FROM detail_peminjaman dp " &
                    "   JOIN buku b ON dp.id_buku = b.id_buku " &
                    "   LEFT JOIN pengembalian pg ON dp.id_detail = pg.id_detail " &
                    "   WHERE dp.id_peminjaman = @id_peminjaman " &
                    "   GROUP BY dp.id_detail, b.id_buku, b.kode_buku, b.judul, dp.jumlah, dp.tanggal_jatuh_tempo " &
                    ") x " &
                    "WHERE x.sisa > 0 " &
                    "ORDER BY x.id_detail"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_peminjaman", idPeminjaman)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim jatuhTempo As DateTime = Convert.ToDateTime(reader("tanggal_jatuh_tempo"))
                            Dim terlambat As Integer = 0
                            If dtpTanggalKembali.Value.Date > jatuhTempo.Date Then
                                terlambat = CInt((dtpTanggalKembali.Value.Date - jatuhTempo.Date).TotalDays)
                            End If

                            dt.Rows.Add(
                                Convert.ToInt32(reader("id_detail")),
                                Convert.ToInt32(reader("id_buku")),
                                reader("kode_buku").ToString(),
                                reader("judul").ToString(),
                                Convert.ToInt32(reader("jumlah")),
                                jatuhTempo.ToString("yyyy-MM-dd"),
                                Convert.ToInt32(reader("sudah_kembali")),
                                Convert.ToInt32(reader("sisa")),
                                terlambat
                            )
                        End While
                    End Using
                End Using
            End Using

            dgvBuku.DataSource = dt
            Debug.WriteLine("[LoadDetailBuku] id_peminjaman=" & idPeminjaman & " rows=" & dt.Rows.Count)

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Peminjaman ditemukan, tetapi tidak ada buku dengan sisa > 0 (semua sudah dikembalikan).",
                                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat detail buku: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ==========================================
    ' KLIK BARIS
    ' ==========================================
    Private Sub dgvBuku_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBuku.CellClick
        If e.RowIndex < 0 Then Return

        Dim dt As DataTable = TryCast(dgvBuku.DataSource, DataTable)
        If dt Is Nothing OrElse e.RowIndex >= dt.Rows.Count Then Return

        Dim r As DataRow = dt.Rows(e.RowIndex)
        selectedIdDetail = Convert.ToInt32(r("id_detail"))
        selectedIdBuku = Convert.ToInt32(r("id_buku"))
        selectedSisa = Convert.ToInt32(r("sisa"))
        selectedJatuhTempo = Convert.ToDateTime(r("tanggal_jatuh_tempo"))

        If selectedSisa <= 0 Then
            numJumlahKembali.Maximum = 0
            numJumlahKembali.Value = 0
            txtHariTerlambat.Text = "0"
            txtTotalDenda.Text = "0"
            Return
        End If

        numJumlahKembali.Maximum = selectedSisa
        numJumlahKembali.Value = selectedSisa
        If cmbKondisi.SelectedIndex = -1 Then cmbKondisi.SelectedIndex = 0

        HitungDendaDanTerlambat()
    End Sub

    ' ==========================================
    ' HITUNG DENDA
    ' ==========================================
    Private Sub HitungDendaDanTerlambat()
        If selectedIdDetail = 0 OrElse selectedSisa <= 0 Then
            txtHariTerlambat.Text = "0"
            txtTotalDenda.Text = "0"
            Return
        End If

        Dim hariTerlambat As Integer = 0
        If dtpTanggalKembali.Value.Date > selectedJatuhTempo.Date Then
            hariTerlambat = CInt((dtpTanggalKembali.Value.Date - selectedJatuhTempo.Date).TotalDays)
        End If

        Dim dendaPerHari As Decimal = 0
        Decimal.TryParse(txtDendaPerHari.Text.Replace(",", ""), dendaPerHari)

        Dim totalDenda As Decimal = hariTerlambat * dendaPerHari
        If cmbKondisi.Text = "rusak" Then
            totalDenda += 25000D
        ElseIf cmbKondisi.Text = "hilang" Then
            totalDenda += 50000D
        End If

        txtHariTerlambat.Text = hariTerlambat.ToString()
        txtTotalDenda.Text = totalDenda.ToString("N0")

        ' Update kolom terlambat di baris yang aktif via DataTable
        Dim dt As DataTable = TryCast(dgvBuku.DataSource, DataTable)
        If dt IsNot Nothing AndAlso dgvBuku.CurrentRow IsNot Nothing Then
            Dim idx As Integer = dgvBuku.CurrentRow.Index
            If idx >= 0 AndAlso idx < dt.Rows.Count Then
                dt.Rows(idx)("terlambat") = hariTerlambat
            End If
        End If
    End Sub

    Private Sub RefreshKolomTerlambat()
        Dim dt As DataTable = TryCast(dgvBuku.DataSource, DataTable)
        If dt Is Nothing Then Return

        For Each r As DataRow In dt.Rows
            Dim jt As DateTime
            If Not DateTime.TryParse(r("tanggal_jatuh_tempo").ToString(), jt) Then Continue For
            Dim terlambat As Integer = 0
            If dtpTanggalKembali.Value.Date > jt.Date Then
                terlambat = CInt((dtpTanggalKembali.Value.Date - jt.Date).TotalDays)
            End If
            r("terlambat") = terlambat
        Next
    End Sub

    Private Sub dtpTanggalKembali_ValueChanged(sender As Object, e As EventArgs) Handles dtpTanggalKembali.ValueChanged
        If Not String.IsNullOrEmpty(txtKodePinjam.Text) Then
            RefreshKolomTerlambat()
            HitungDendaDanTerlambat()
        End If
    End Sub

    Private Sub numJumlahKembali_ValueChanged(sender As Object, e As EventArgs) Handles numJumlahKembali.ValueChanged
        HitungDendaDanTerlambat()
    End Sub

    Private Sub cmbKondisi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKondisi.SelectedIndexChanged
        HitungDendaDanTerlambat()
    End Sub

    ' ==========================================
    ' PROSES PENGEMBALIAN
    ' ==========================================
    Private Sub btnProses_Click(sender As Object, e As EventArgs) Handles btnProses.Click
        If ModulGlobal.userId <= 0 Then
            MessageBox.Show("Sesi login tidak valid. Silakan login ulang.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrEmpty(txtKodePinjam.Text) Then
            MessageBox.Show("Pilih kode peminjaman terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If selectedIdDetail = 0 OrElse selectedSisa <= 0 Then
            MessageBox.Show("Pilih baris buku pada tabel yang akan dikembalikan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jumlahKembali As Integer = CInt(numJumlahKembali.Value)
        If jumlahKembali <= 0 OrElse jumlahKembali > selectedSisa Then
            MessageBox.Show("Jumlah kembali tidak valid (1 s/d " & selectedSisa & ").", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cmbKondisi.SelectedIndex = -1 Then
            MessageBox.Show("Pilih kondisi buku.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim kondisi As String = cmbKondisi.Text
        Dim tglKembali As DateTime = dtpTanggalKembali.Value.Date

        Dim hariTerlambat As Integer = 0
        If tglKembali > selectedJatuhTempo.Date Then
            hariTerlambat = CInt((tglKembali - selectedJatuhTempo.Date).TotalDays)
        End If

        Dim dendaPerHari As Decimal = 0
        Decimal.TryParse(txtDendaPerHari.Text.Replace(",", ""), dendaPerHari)
        Dim totalDenda As Decimal = hariTerlambat * dendaPerHari
        Dim jenisDenda As String = "terlambat"
        Dim alasanDenda As String = "Keterlambatan " & hariTerlambat & " hari"

        If kondisi = "rusak" Then
            totalDenda += 25000D
            jenisDenda = "rusak"
            alasanDenda = "Buku rusak" & If(hariTerlambat > 0, " & terlambat " & hariTerlambat & " hari", "")
        ElseIf kondisi = "hilang" Then
            totalDenda += 50000D
            jenisDenda = "hilang"
            alasanDenda = "Buku hilang" & If(hariTerlambat > 0, " & terlambat " & hariTerlambat & " hari", "")
        End If

        Dim metode As String = If(String.IsNullOrEmpty(cmbMetode.Text), Nothing, cmbMetode.Text)
        Dim statusBayar As String = If(totalDenda > 0 AndAlso metode IsNot Nothing, "lunas", "belum_bayar")
        Dim tanggalBayar As Object = If(statusBayar = "lunas", CType(tglKembali, Object), DBNull.Value)

        Dim currentKodePeminjaman As String = txtKodePinjam.Text

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Using trans As MySqlTransaction = conn.BeginTransaction()
                    Try
                        Dim idPengembalian As Integer
                        Dim qInsert As String =
                            "INSERT INTO pengembalian (id_detail, tanggal_kembali, jumlah_kembali, kondisi_buku, id_user, catatan) " &
                            "VALUES (@id_detail, @tgl_kembali, @jml_kembali, @kondisi, @id_user, @catatan); " &
                            "SELECT LAST_INSERT_ID();"

                        Using cmd As New MySqlCommand(qInsert, conn, trans)
                            cmd.Parameters.AddWithValue("@id_detail", selectedIdDetail)
                            cmd.Parameters.AddWithValue("@tgl_kembali", tglKembali)
                            cmd.Parameters.AddWithValue("@jml_kembali", jumlahKembali)
                            cmd.Parameters.AddWithValue("@kondisi", kondisi)
                            cmd.Parameters.AddWithValue("@id_user", ModulGlobal.userId)
                            cmd.Parameters.AddWithValue("@catatan", If(String.IsNullOrWhiteSpace(txtCatatan.Text), DBNull.Value, txtCatatan.Text.Trim()))
                            idPengembalian = Convert.ToInt32(cmd.ExecuteScalar())
                        End Using

                        If totalDenda > 0 Then
                            Dim qDenda As String =
                                "INSERT INTO denda (id_pengembalian, jumlah_denda, jenis_denda, alasan, status_bayar, metode_bayar, tanggal_bayar) " &
                                "VALUES (@id_pengembalian, @jumlah_denda, @jenis_denda, @alasan, @status_bayar, @metode_bayar, @tanggal_bayar)"
                            Using cmd As New MySqlCommand(qDenda, conn, trans)
                                cmd.Parameters.AddWithValue("@id_pengembalian", idPengembalian)
                                cmd.Parameters.AddWithValue("@jumlah_denda", totalDenda)
                                cmd.Parameters.AddWithValue("@jenis_denda", jenisDenda)
                                cmd.Parameters.AddWithValue("@alasan", alasanDenda)
                                cmd.Parameters.AddWithValue("@status_bayar", statusBayar)
                                cmd.Parameters.AddWithValue("@metode_bayar", If(metode Is Nothing, DBNull.Value, CType(metode, Object)))
                                cmd.Parameters.AddWithValue("@tanggal_bayar", tanggalBayar)
                                cmd.ExecuteNonQuery()
                            End Using
                        End If

                        If kondisi = "baik" Then
                            Dim qStok As String = "UPDATE buku SET jumlah_tersedia = LEAST(jumlah_total, jumlah_tersedia + @jml) WHERE id_buku = @id_buku"
                            Using cmd As New MySqlCommand(qStok, conn, trans)
                                cmd.Parameters.AddWithValue("@jml", jumlahKembali)
                                cmd.Parameters.AddWithValue("@id_buku", selectedIdBuku)
                                cmd.ExecuteNonQuery()
                            End Using
                        ElseIf kondisi = "hilang" Then
                            Dim qHilang As String = "UPDATE buku SET jumlah_total = GREATEST(0, jumlah_total - @jml), jumlah_tersedia = GREATEST(0, jumlah_tersedia - @jml) WHERE id_buku = @id_buku"
                            Using cmd As New MySqlCommand(qHilang, conn, trans)
                                cmd.Parameters.AddWithValue("@jml", jumlahKembali)
                                cmd.Parameters.AddWithValue("@id_buku", selectedIdBuku)
                                cmd.ExecuteNonQuery()
                            End Using
                        End If

                        Dim idPeminjaman As Integer
                        Using cmdId As New MySqlCommand("SELECT id_peminjaman FROM detail_peminjaman WHERE id_detail = @id_detail", conn, trans)
                            cmdId.Parameters.AddWithValue("@id_detail", selectedIdDetail)
                            idPeminjaman = Convert.ToInt32(cmdId.ExecuteScalar())
                        End Using

                        Dim totalSisa As Integer = 0
                        Dim qSisa As String =
                            "SELECT COALESCE(SUM(dp.jumlah - COALESCE((SELECT SUM(pg.jumlah_kembali) FROM pengembalian pg WHERE pg.id_detail = dp.id_detail), 0)), 0) " &
                            "FROM detail_peminjaman dp WHERE dp.id_peminjaman = @id_peminjaman"
                        Using cmdSisa As New MySqlCommand(qSisa, conn, trans)
                            cmdSisa.Parameters.AddWithValue("@id_peminjaman", idPeminjaman)
                            totalSisa = Convert.ToInt32(cmdSisa.ExecuteScalar())
                        End Using

                        Dim statusBaru As String = If(totalSisa <= 0, "selesai", "sebagian_kembali")
                        Using cmdStatus As New MySqlCommand("UPDATE peminjaman SET status = @status WHERE id_peminjaman = @id_peminjaman", conn, trans)
                            cmdStatus.Parameters.AddWithValue("@status", statusBaru)
                            cmdStatus.Parameters.AddWithValue("@id_peminjaman", idPeminjaman)
                            cmdStatus.ExecuteNonQuery()
                        End Using

                        trans.Commit()

                        MessageBox.Show("Pengembalian berhasil diproses oleh " & ModulGlobal.namaUser & "!" & vbCrLf &
                                        "Total Denda: Rp " & totalDenda.ToString("N0"),
                                        "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        RefreshAutoComplete()

                        If totalSisa > 0 Then
                            ResetForm()
                            isLoading = True
                            txtCari.Text = currentKodePeminjaman
                            isLoading = False
                            LoadPeminjaman(currentKodePeminjaman)
                        Else
                            ResetForm()
                        End If
                    Catch ex As Exception
                        trans.Rollback()
                        MessageBox.Show("Transaksi gagal: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Koneksi gagal: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class