Imports MySql.Data.MySqlClient

Public Class FormBuatAnggota
    Private Sub FormBuatAnggota_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AturKolomGrid()
        TampilData()
    End Sub

    Private Sub AturKolomGrid()
        ' Wajib: jangan buat kolom otomatis dari database
        DataGridView1.AutoGenerateColumns = False

        ' Hubungkan kolom desain Anda dengan nama field database
        If DataGridView1.Columns.Contains("colNoAnggota") Then
            DataGridView1.Columns("colNoAnggota").DataPropertyName = "no_anggota"
        End If
        If DataGridView1.Columns.Contains("colNamaAnggota") Then
            DataGridView1.Columns("colNamaAnggota").DataPropertyName = "nama_anggota"
        End If
        If DataGridView1.Columns.Contains("colJenis") Then
            DataGridView1.Columns("colJenis").DataPropertyName = "jenis_anggota"
        End If
        If DataGridView1.Columns.Contains("colNoTelepon") Then
            DataGridView1.Columns("colNoTelepon").DataPropertyName = "no_telepon"
        End If
        If DataGridView1.Columns.Contains("colTanggalDaftar") Then
            DataGridView1.Columns("colTanggalDaftar").DataPropertyName = "tanggal_daftar"
            DataGridView1.Columns("colTanggalDaftar").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If
        If DataGridView1.Columns.Contains("colStatus") Then
            DataGridView1.Columns("colStatus").DataPropertyName = "status"
        End If
    End Sub

    Private Sub TampilData(Optional cari As String = "")
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "SELECT no_anggota, nama_anggota, jenis_anggota, no_telepon, tanggal_daftar, status " &
                    "FROM anggota " &
                    "WHERE (@kw = '' OR nama_anggota LIKE CONCAT('%', @kw, '%')) " &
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

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        TampilData(txtCari.Text)
    End Sub

End Class