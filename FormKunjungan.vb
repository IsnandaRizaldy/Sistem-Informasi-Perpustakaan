Imports MySql.Data.MySqlClient

Public Class FormKunjungan
    Private Sub Label2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub RadioButton2_CheckedChanged_1(sender As Object, e As EventArgs) Handles rbBukanAnggota.CheckedChanged
        AturPanel()
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles lblNamaAnggota.Click

    End Sub

    Private Sub Label7_Click_1(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub FormKunjungan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadKunjunganHariIni()
        LoadSaranAnggota()
        PanelNonAnggota.Location = PanelAnggota.Location
        rbAnggota.Checked = True
        AturPanel()
    End Sub
    Private Sub AturPanel()
        PanelAnggota.Visible = rbAnggota.Checked
        PanelNonAnggota.Visible = Not rbAnggota.Checked

        ' kosongkan isian agar data lama tidak ikut tersimpan
        tbNoAnggota.Clear()
        tbNamaPengunjung.Clear()
        tbInstansi.Clear()
    End Sub

    Private Sub rbAnggota_CheckedChanged(sender As Object, e As EventArgs) Handles rbAnggota.CheckedChanged
        AturPanel()
    End Sub

    ' ================= LOAD DATA HARI INI =================
    Private Sub LoadKunjunganHariIni()
        Try
            DataGridView1.Rows.Clear()

            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "SELECT " &
                    "  DATE_FORMAT(k.waktu_masuk, '%H:%i') AS jam, " &
                    "  COALESCE(a.nama_anggota, k.nama_pengunjung) AS nama, " &
                    "  COALESCE(k.asal_instansi, a.instansi, '-') AS instansi, " &
                    "  CASE WHEN k.id_anggota IS NOT NULL THEN 'Anggota' ELSE 'Bukan Anggota' END AS status, " &
                    "  k.tujuan " &
                    "FROM kunjungan k " &
                    "LEFT JOIN anggota a ON a.id_anggota = k.id_anggota " &
                    "WHERE DATE(k.waktu_masuk) = CURDATE() " &
                    "ORDER BY k.waktu_masuk DESC"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        Dim jumlah As Integer = 0

                        While reader.Read()
                            jumlah += 1

                            Dim tujuan As String = reader("tujuan").ToString()
                            If tujuan.Length > 0 Then
                                tujuan = Char.ToUpper(tujuan(0)) & tujuan.Substring(1)
                            End If

                            DataGridView1.Rows.Add(
                                reader("jam").ToString(),
                                reader("nama").ToString(),
                                reader("instansi").ToString(),
                                reader("status").ToString(),
                                tujuan
                            )
                        End While

                        ' Update label jumlah pengunjung (sesuaikan nama labelnya)
                        lblJumlahPengunjung.Text = jumlah.ToString() & " Pengunjung"
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadSaranAnggota()
        Try
            Dim daftarSaran As New AutoCompleteStringCollection()

            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT no_anggota FROM anggota ORDER BY no_anggota"
                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            daftarSaran.Add(reader("no_anggota").ToString())
                        End While
                    End Using
                End Using
            End Using

            With tbNoAnggota
                .AutoCompleteMode = AutoCompleteMode.SuggestAppend
                .AutoCompleteSource = AutoCompleteSource.CustomSource
                .AutoCompleteCustomSource = daftarSaran
            End With

        Catch ex As Exception
            MessageBox.Show("Gagal memuat saran anggota: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub tbNoAnggota_TextChanged(sender As Object, e As EventArgs)
        ' Cari otomatis jika teks persis sama dengan no_anggota di database
        CariAnggota(tbNoAnggota.Text.Trim())
    End Sub

    Private Sub tbNoAnggota_KeyDown(sender As Object, e As KeyEventArgs) Handles tbNoAnggota.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            CariAnggota(tbNoAnggota.Text.Trim())
            rbMembaca.Focus()
        End If
    End Sub

    Private Sub CariAnggota(noAnggota As String)
        ' Jika kosong, reset label
        If noAnggota = "" Then
            lblNamaAnggota.Text = "Nama Anggota (tidak ditemukan)"
            lblJenisStatus.Text = "Jenis - status"
            tbNoAnggota.Tag = Nothing
            Exit Sub
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "SELECT id_anggota, nama_anggota, jenis_anggota, status " &
                    "FROM anggota WHERE no_anggota = @no"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@no", noAnggota)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim idAnggota As Integer = Convert.ToInt32(reader("id_anggota"))
                            Dim nama As String = reader("nama_anggota").ToString()
                            Dim jenis As String = reader("jenis_anggota").ToString()
                            Dim status As String = reader("status").ToString()

                            lblNamaAnggota.Text = nama
                            lblJenisStatus.Text = jenis & " - " & status
                            tbNoAnggota.Tag = idAnggota ' Simpan id untuk keperluan simpan nanti
                        Else
                            ' Tidak ditemukan
                            lblNamaAnggota.Text = "Nama Anggota (tidak ditemukan)"
                            lblJenisStatus.Text = "Jenis - status"
                            tbNoAnggota.Tag = Nothing
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal mencari anggota: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub tbNoAnggota_TextChanged_1(sender As Object, e As EventArgs) Handles tbNoAnggota.TextChanged
        CariAnggota(tbNoAnggota.Text.Trim())
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        ' 1. Tentukan tujuan kunjungan
        Dim tujuan As String = ""
        If rbMembaca.Checked Then
            tujuan = "membaca"
        ElseIf rbMeminjam.Checked Then
            tujuan = "meminjam"
        ElseIf rbMengembalikan.Checked Then
            tujuan = "mengembalikan"
        ElseIf rbLainnya.Checked Then
            tujuan = "lainnya"
        Else
            MessageBox.Show("Pilih tujuan kunjungan terlebih dahulu!", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idAnggota As Object = DBNull.Value
        Dim namaPengunjung As Object = DBNull.Value
        Dim asalInstansi As Object = DBNull.Value

        ' 2. Validasi berdasarkan jenis pengunjung
        If rbAnggota.Checked Then
            If tbNoAnggota.Tag Is Nothing Then
                MessageBox.Show("Nomor anggota tidak valid / tidak ditemukan!", "Validasi",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                tbNoAnggota.Focus()
                Return
            End If

            ' opsional: cegah anggota nonaktif/ditangguhkan
            If lblJenisStatus.Text.ToLower().Contains("nonaktif") OrElse
               lblJenisStatus.Text.ToLower().Contains("ditangguhkan") Then
                MessageBox.Show("Anggota berstatus nonaktif/ditangguhkan, tidak dapat mencatat kunjungan!",
                                "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            idAnggota = Convert.ToInt32(tbNoAnggota.Tag)
        Else
            If tbNamaPengunjung.Text.Trim() = "" Then
                MessageBox.Show("Nama pengunjung wajib diisi!", "Validasi",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                tbNamaPengunjung.Focus()
                Return
            End If

            namaPengunjung = tbNamaPengunjung.Text.Trim()

            If tbInstansi.Text.Trim() <> "" Then
                asalInstansi = tbInstansi.Text.Trim()
            End If
        End If

        Dim keterangan As Object = DBNull.Value
        If tbKeterangan.Text.Trim() <> "" Then
            keterangan = tbKeterangan.Text.Trim()
        End If

        ' 3. Simpan ke database
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "INSERT INTO kunjungan " &
                    "(id_anggota, nama_pengunjung, asal_instansi, tujuan, keterangan, id_user) " &
                    "VALUES (@id_anggota, @nama, @instansi, @tujuan, @ket, @user)"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_anggota", idAnggota)
                    cmd.Parameters.AddWithValue("@nama", namaPengunjung)
                    cmd.Parameters.AddWithValue("@instansi", asalInstansi)
                    cmd.Parameters.AddWithValue("@tujuan", tujuan)
                    cmd.Parameters.AddWithValue("@ket", keterangan)
                    cmd.Parameters.AddWithValue("@user", ModulGlobal.userId) ' sementara id_user = 2 (petugasNanda)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data kunjungan berhasil disimpan.", "Sukses",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            ResetForm()
            LoadKunjunganHariIni()

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan kunjungan: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ResetForm()
        rbMembaca.Checked = True
        tbKeterangan.Clear()
        AturPanel()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ResetForm()
    End Sub
End Class