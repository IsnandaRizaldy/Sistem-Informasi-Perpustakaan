Imports MySql.Data.MySqlClient

Public Class FormBuatAnggota
    Private selectedId As Integer = 0
    Private isEditMode As Boolean = False
    Private Sub FormBuatAnggota_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbJenisAnggota.SelectedIndex = 0
        cbStatus.SelectedIndex = 0
        ResetForm()
        TampilData()
    End Sub

#Region "Tampil data"
    Private Sub TampilData(Optional cari As String = "")
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                "SELECT id_anggota, no_anggota, nama_anggota, jenis_anggota, no_telepon, tanggal_daftar, status " &
                "FROM anggota " &
                "WHERE (@kw = '' " &
                "   OR nama_anggota LIKE CONCAT('%', @kw, '%') " &
                "   OR no_anggota   LIKE CONCAT('%', @kw, '%')) " &
                "ORDER BY id_anggota DESC"

                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@kw", If(cari, "").Trim())

                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                DataGridView1.AutoGenerateColumns = False
                DataGridView1.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles tbCari.TextChanged
        TampilData(tbCari.Text)
    End Sub
#End Region

#Region "Generate nomor anggota dan reset"
    Private Function GenerateNoAnggota() As String
        Dim newNo As String = "AGT001"
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "SELECT no_anggota FROM anggota WHERE no_anggota LIKE 'AGT%' " &
                    "ORDER BY id_anggota DESC LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    Dim lastNo As Object = cmd.ExecuteScalar()
                    If lastNo IsNot Nothing AndAlso Not IsDBNull(lastNo) Then
                        Dim lastStr As String = lastNo.ToString()
                        Dim numPart As Integer = 0
                        If Integer.TryParse(lastStr.Substring(3), numPart) Then
                            newNo = "AGT" & (numPart + 1).ToString("D3")
                        End If
                    End If
                End Using
            End Using
        Catch
        End Try
        Return newNo
    End Function

    Private Sub ResetForm()
        isEditMode = False
        selectedId = 0

        tbNamaLengkap.Clear()
        tbNoIdentitas.Clear()
        tbInstansi.Clear()
        tbTelepon.Clear()
        tbEmail.Clear()
        tbAlamat.Clear()

        rbLaki.Checked = False
        rbPerempuan.Checked = False

        cbJenisAnggota.SelectedItem = "umum"
        cbStatus.SelectedItem = "aktif"

        dateTanggalLahir.Value = DateTime.Today
        dateTanggalDaftar.Value = DateTime.Today
        dateBerlakuSampai.Value = DateTime.Today.AddYears(1)

        tbNoAnggota.Text = GenerateNoAnggota()
        tbNoAnggota.ReadOnly = True

        tbNamaLengkap.Focus()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        ResetForm()
        DataGridView1.ClearSelection()
    End Sub
#End Region

#Region "VALIDASI"
    Private Function ValidasiInput() As Boolean
        If String.IsNullOrWhiteSpace(tbNamaLengkap.Text) Then
            MessageBox.Show("Nama Lengkap wajib diisi.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            tbNamaLengkap.Focus()
            Return False
        End If

        If Not rbLaki.Checked AndAlso Not rbPerempuan.Checked Then
            MessageBox.Show("Pilih jenis kelamin.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cbJenisAnggota.SelectedIndex < 0 Then
            MessageBox.Show("Pilih jenis anggota.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cbStatus.SelectedIndex < 0 Then
            MessageBox.Show("Pilih status.", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

#End Region

#Region "SIMPAN (INSERT)"
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If isEditMode Then
            MessageBox.Show("Sedang mode ubah. Klik 'Ubah' untuk menyimpan perubahan, atau 'Bersihkan' untuk data baru.",
                            "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If Not ValidasiInput() Then Exit Sub

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "INSERT INTO anggota " &
                    "(no_anggota, nama_anggota, tanggal_lahir, jenis_kelamin, jenis_anggota, " &
                    "no_identitas, instansi, email, no_telepon, alamat, tanggal_daftar, masa_berlaku_sampai, status) " &
                    "VALUES " &
                    "(@no_anggota, @nama, @tgl_lahir, @jk, @jenis, " &
                    "@identitas, @instansi, @email, @telepon, @alamat, @tgl_daftar, @masa_berlaku, @status)"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@no_anggota", tbNoAnggota.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", tbNamaLengkap.Text.Trim())
                    cmd.Parameters.AddWithValue("@tgl_lahir", dateTanggalLahir.Value.Date)
                    cmd.Parameters.AddWithValue("@jk", If(rbLaki.Checked, "L", "P"))
                    cmd.Parameters.AddWithValue("@jenis", cbJenisAnggota.SelectedItem.ToString())

                    cmd.Parameters.AddWithValue("@identitas",
                        If(String.IsNullOrWhiteSpace(tbNoIdentitas.Text), DBNull.Value, CObj(tbNoIdentitas.Text.Trim())))
                    cmd.Parameters.AddWithValue("@instansi",
                        If(String.IsNullOrWhiteSpace(tbInstansi.Text), DBNull.Value, CObj(tbInstansi.Text.Trim())))
                    cmd.Parameters.AddWithValue("@email",
                        If(String.IsNullOrWhiteSpace(tbEmail.Text), DBNull.Value, CObj(tbEmail.Text.Trim())))
                    cmd.Parameters.AddWithValue("@telepon",
                        If(String.IsNullOrWhiteSpace(tbTelepon.Text), DBNull.Value, CObj(tbTelepon.Text.Trim())))
                    cmd.Parameters.AddWithValue("@alamat",
                        If(String.IsNullOrWhiteSpace(tbAlamat.Text), DBNull.Value, CObj(tbAlamat.Text.Trim())))

                    cmd.Parameters.AddWithValue("@tgl_daftar", dateTanggalDaftar.Value.Date)
                    cmd.Parameters.AddWithValue("@masa_berlaku", dateBerlakuSampai.Value.Date)
                    cmd.Parameters.AddWithValue("@status", cbStatus.SelectedItem.ToString())

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data anggota berhasil disimpan.", "Sukses",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            TampilData(tbCari.Text)
            ResetForm()

        Catch ex As MySqlException When ex.Number = 1062
            MessageBox.Show("No. Anggota atau No. Identitas sudah terdaftar.", "Duplikat",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


#End Region

#Region "PILIH BARIS GRID LALU LOAD DETAIL"
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
        If row.Cells("colIdAnggota").Value Is Nothing Then Exit Sub

        selectedId = Convert.ToInt32(row.Cells("colIdAnggota").Value)
        LoadDetail(selectedId)
        isEditMode = True
    End Sub

    Private Sub LoadDetail(id As Integer)
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT * FROM anggota WHERE id_anggota = @id"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            tbNoAnggota.Text = reader("no_anggota").ToString()
                            tbNamaLengkap.Text = reader("nama_anggota").ToString()
                            tbNoIdentitas.Text = If(IsDBNull(reader("no_identitas")), "", reader("no_identitas").ToString())
                            tbInstansi.Text = If(IsDBNull(reader("instansi")), "", reader("instansi").ToString())
                            tbEmail.Text = If(IsDBNull(reader("email")), "", reader("email").ToString())
                            tbTelepon.Text = If(IsDBNull(reader("no_telepon")), "", reader("no_telepon").ToString())
                            tbAlamat.Text = If(IsDBNull(reader("alamat")), "", reader("alamat").ToString())

                            If Not IsDBNull(reader("tanggal_lahir")) Then
                                dateTanggalLahir.Value = Convert.ToDateTime(reader("tanggal_lahir"))
                            End If

                            Dim jk As String = If(IsDBNull(reader("jenis_kelamin")), "", reader("jenis_kelamin").ToString())
                            rbLaki.Checked = (jk = "L")
                            rbPerempuan.Checked = (jk = "P")

                            cbJenisAnggota.SelectedItem = reader("jenis_anggota").ToString()
                            cbStatus.SelectedItem = reader("status").ToString()

                            dateTanggalDaftar.Value = Convert.ToDateTime(reader("tanggal_daftar"))
                            If Not IsDBNull(reader("masa_berlaku_sampai")) Then
                                dateBerlakuSampai.Value = Convert.ToDateTime(reader("masa_berlaku_sampai"))
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat detail: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


#End Region

#Region "UBAH (UPDATE)"
    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If Not isEditMode OrElse selectedId = 0 Then
            MessageBox.Show("Pilih data di tabel terlebih dahulu.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not ValidasiInput() Then Exit Sub

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "UPDATE anggota SET " &
                    "nama_anggota = @nama, " &
                    "tanggal_lahir = @tgl_lahir, " &
                    "jenis_kelamin = @jk, " &
                    "jenis_anggota = @jenis, " &
                    "no_identitas = @identitas, " &
                    "instansi = @instansi, " &
                    "email = @email, " &
                    "no_telepon = @telepon, " &
                    "alamat = @alamat, " &
                    "tanggal_daftar = @tgl_daftar, " &
                    "masa_berlaku_sampai = @masa_berlaku, " &
                    "status = @status " &
                    "WHERE id_anggota = @id"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nama", tbNamaLengkap.Text.Trim())
                    cmd.Parameters.AddWithValue("@tgl_lahir", dateTanggalLahir.Value.Date)
                    cmd.Parameters.AddWithValue("@jk", If(rbLaki.Checked, "L", "P"))
                    cmd.Parameters.AddWithValue("@jenis", cbJenisAnggota.SelectedItem.ToString())

                    cmd.Parameters.AddWithValue("@identitas",
                        If(String.IsNullOrWhiteSpace(tbNoIdentitas.Text), DBNull.Value, CObj(tbNoIdentitas.Text.Trim())))
                    cmd.Parameters.AddWithValue("@instansi",
                        If(String.IsNullOrWhiteSpace(tbInstansi.Text), DBNull.Value, CObj(tbInstansi.Text.Trim())))
                    cmd.Parameters.AddWithValue("@email",
                        If(String.IsNullOrWhiteSpace(tbEmail.Text), DBNull.Value, CObj(tbEmail.Text.Trim())))
                    cmd.Parameters.AddWithValue("@telepon",
                        If(String.IsNullOrWhiteSpace(tbTelepon.Text), DBNull.Value, CObj(tbTelepon.Text.Trim())))
                    cmd.Parameters.AddWithValue("@alamat",
                        If(String.IsNullOrWhiteSpace(tbAlamat.Text), DBNull.Value, CObj(tbAlamat.Text.Trim())))

                    cmd.Parameters.AddWithValue("@tgl_daftar", dateTanggalDaftar.Value.Date)
                    cmd.Parameters.AddWithValue("@masa_berlaku", dateBerlakuSampai.Value.Date)
                    cmd.Parameters.AddWithValue("@status", cbStatus.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@id", selectedId)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data anggota berhasil diperbarui.", "Sukses",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            TampilData(tbCari.Text)
            ResetForm()

        Catch ex As MySqlException When ex.Number = 1062
            MessageBox.Show("No. Identitas sudah dipakai anggota lain.", "Duplikat",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Gagal mengubah: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region


End Class