Imports System.Text
Imports MySql.Data.MySqlClient

Public Class FormCreateAccount
    Private idUserEdit As Integer = 0
    Private modeResetPasswordBol As Boolean = False
    Private dtUsers As DataTable

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbPeran.SelectedIndexChanged

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex < 0 Then Return

        Dim namaKolom As String =
            DataGridView1.Columns(e.ColumnIndex).Name

        Dim idUser As Integer =
            Convert.ToInt32(DataGridView1.Rows(e.RowIndex).Cells("colId").Value)

        Dim username As String =
            DataGridView1.Rows(e.RowIndex).Cells("username").Value.ToString()

        Dim status As String =
            DataGridView1.Rows(e.RowIndex).Cells("colStatus").Value.ToString()

        Dim namaLengkap As String =
            DataGridView1.Rows(e.RowIndex).Cells("namaLengkap").Value.ToString()

        Dim role As String = DataGridView1.Rows(e.RowIndex).Cells("role").Value.ToString()

        Select Case namaKolom

            Case "colAksiStatus"
                UbahStatus(idUser, username, status)

            Case "colEdit"
                ModeEdit(idUser, namaLengkap, username, role)

            Case "colReset"
                ModeResetPassword(idUser, namaLengkap, username)

        End Select
    End Sub

    Private Sub ModeTambah()
        idUserEdit = 0
        modeResetPasswordBol = False

        tbNama.Clear()
        tbNamaAkun.Clear()
        tbKataSandi.Clear()

        tbKataSandi.Enabled = True
        tbKataSandi.UseSystemPasswordChar = True
        tbNama.Enabled = True
        tbNamaAkun.Enabled = True
        cbPeran.Enabled = True

        cbPeran.SelectedIndex = 0

        BtnSimpan.Visible = True
        btnPerubahan.Visible = False
        btnBatal.Visible = False

        btnPerubahan.Text = "Simpan Perubahan"

    End Sub


    Private Sub ModeEdit(id As Integer, nama As String, username As String, role As String)
        idUserEdit = id
        modeResetPasswordBol = False
        btnPerubahan.Text = "Simpan Perubahan"

        tbNama.Text = nama
        tbNamaAkun.Text = username

        'memastikan textbox yang digunakan enabled
        tbNama.Enabled = True
        tbNamaAkun.Enabled = True
        cbPeran.Enabled = True

        'Password tidak bisa diedit di mode edit
        tbKataSandi.Text = "Password tidak dapat diubah di sini"
        tbKataSandi.Enabled = False
        tbKataSandi.UseSystemPasswordChar = False

        cbPeran.SelectedItem = role

        'Atur tombol
        BtnSimpan.Visible = False
        btnPerubahan.Visible = True
        btnBatal.Visible = True
    End Sub

    Private Sub ModeResetPassword(id As Integer, nama As String, username As String)
        modeResetPasswordBol = True
        idUserEdit = id

        ' Isi informasi pengguna
        tbNama.Text = nama
        tbNamaAkun.Text = username

        ' Nonaktifkan komponen selain password
        tbNama.Enabled = False
        tbNamaAkun.Enabled = False
        cbPeran.Enabled = False

        ' Aktifkan input password
        tbKataSandi.Enabled = True
        tbKataSandi.ReadOnly = False
        tbKataSandi.Clear()
        tbKataSandi.UseSystemPasswordChar = True

        ' Atur tombol
        BtnSimpan.Visible = False
        btnPerubahan.Visible = True
        btnBatal.Visible = True

        ' Ubah teks tombol simpan
        btnPerubahan.Text = "Reset Password"

    End Sub

    Private Sub UbahStatus(idUser As Integer, username As String, statusSekarang As String)
        Dim statusBaru As String

        If statusSekarang = "aktif" Then
            statusBaru = "nonaktif"
        Else
            statusBaru = "aktif"
        End If

        Dim konfirmasi As DialogResult =
        MessageBox.Show(
            "Apakah kamu yakin ingin mengubah status akun " &
            username & " menjadi " & statusBaru & "?",
            "Konfirmasi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi <> DialogResult.Yes Then Return
        Try
            Using conn As MySqlConnection = GetConnection()

                conn.Open()

                'Cek apakah akun merupakan admin aktif terakhir
                If statusSekarang = "aktif" Then

                    Dim queryAdmin As String =
                    "SELECT COUNT(*) FROM users " &
                    "WHERE id_user=@id AND role='admin' " &
                    "AND status='aktif'"

                    Using cmdAdmin As New MySqlCommand(queryAdmin, conn)

                        cmdAdmin.Parameters.AddWithValue("@id", idUser)

                        Dim adalahAdmin As Boolean =
                        Convert.ToInt32(cmdAdmin.ExecuteScalar()) > 0

                        If adalahAdmin Then

                            Dim queryJumlah As String =
                            "SELECT COUNT(*) FROM users " &
                            "WHERE role='admin' AND status='aktif'"

                            Using cmdJumlah As New MySqlCommand(queryJumlah, conn)

                                Dim jumlahAdmin As Integer =
                                Convert.ToInt32(cmdJumlah.ExecuteScalar())

                                If jumlahAdmin <= 1 Then
                                    MessageBox.Show(
                                    "Admin aktif terakhir tidak boleh dinonaktifkan.",
                                    "Peringatan",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                )
                                    Return
                                End If
                            End Using
                        End If
                    End Using
                End If

                'Update status akun
                Dim query As String =
                "UPDATE users SET status=@status " &
                "WHERE id_user=@id"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@status", statusBaru)
                    cmd.Parameters.AddWithValue("@id", idUser)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show(
            "Status akun berhasil diubah menjadi " & statusBaru,
            "Berhasil",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

            'Refresh DataGridView
            TampilData()

        Catch ex As Exception

            MessageBox.Show(
            "Gagal mengubah status: " & ex.Message,
            "Kesalahan",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )

        End Try

    End Sub

    Private Sub FormCreateAccount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbPeran.SelectedIndex = 0
        DataGridView1.AutoGenerateColumns = False
        TampilData()
    End Sub


    Private Sub DataGridView1_CellPaintingButton(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DataGridView1.CellPainting

        If e.RowIndex < 0 Then Return

        If DataGridView1.Columns(e.ColumnIndex).Name <> "colAksiStatus" Then
            Return
        End If

        e.PaintBackground(e.CellBounds, True)

        Dim status As String =
        DataGridView1.Rows(e.RowIndex).Cells("colStatus").Value.ToString()

        Dim teks As String
        Dim warna As Color

        If status = "aktif" Then
            teks = "Nonaktifkan"
            warna = Color.FromArgb(220, 53, 69) 'Merah
        Else
            teks = "Aktifkan"
            warna = Color.FromArgb(40, 167, 69) 'Hijau
        End If

        Dim rect As Rectangle = e.CellBounds
        rect.Inflate(-4, -4)

        Using brush As New SolidBrush(warna)
            e.Graphics.FillRectangle(brush, rect)
        End Using

        TextRenderer.DrawText(
        e.Graphics,
        teks,
        DataGridView1.Font,
        rect,
        Color.White,
        TextFormatFlags.HorizontalCenter Or
        TextFormatFlags.VerticalCenter
    )

        e.Handled = True

    End Sub

    'Menggabungkan Header AKsi Menjadi 1
    Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DataGridView1.CellPainting
        If e.RowIndex <> -1 Then Return

        Dim namaKolom As String =
        DataGridView1.Columns(e.ColumnIndex).Name

        Dim kolomAksi As String() = {
        "colEdit",
        "colReset",
        "colAksiStatus"
    }

        If Not kolomAksi.Contains(namaKolom) Then Return

        'Gambar header gabungan hanya ketika kolom pertama dilukis
        If namaKolom = "colEdit" Then

            Dim rect1 As Rectangle =
            DataGridView1.GetCellDisplayRectangle(
                DataGridView1.Columns("colEdit").Index, -1, True)

            Dim rect2 As Rectangle =
            DataGridView1.GetCellDisplayRectangle(
                DataGridView1.Columns("colReset").Index, -1, True)

            Dim rect3 As Rectangle =
            DataGridView1.GetCellDisplayRectangle(
                DataGridView1.Columns("colAksiStatus").Index, -1, True)

            Dim rectGabungan As Rectangle =
            Rectangle.Union(rect1, rect2)

            rectGabungan = Rectangle.Union(rectGabungan, rect3)

            If rectGabungan.Width > 0 AndAlso rectGabungan.Height > 0 Then

                Using brush As New SolidBrush(
                DataGridView1.ColumnHeadersDefaultCellStyle.BackColor)

                    e.Graphics.FillRectangle(brush, rectGabungan)

                End Using

                Using pen As New Pen(DataGridView1.GridColor)
                    e.Graphics.DrawRectangle(
                    pen,
                    rectGabungan.X,
                    rectGabungan.Y,
                    rectGabungan.Width - 1,
                    rectGabungan.Height - 1)
                End Using

                TextRenderer.DrawText(
                e.Graphics,
                "Aksi",
                DataGridView1.ColumnHeadersDefaultCellStyle.Font,
                rectGabungan,
                DataGridView1.ColumnHeadersDefaultCellStyle.ForeColor,
                TextFormatFlags.HorizontalCenter Or
                TextFormatFlags.VerticalCenter
            )

            End If

        End If

        'Hilangkan header bawaan ketiga kolom
        e.Handled = True

    End Sub


    Private Sub TampilData()
        Dim query As String = "select * from users"

        Try
            Using conn As MySqlConnection = GetConnection()
                Using cmd As New MySqlCommand(query, conn)
                    Dim da As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    dtUsers = dt
                    DataGridView1.DataSource = dtUsers.DefaultView
                    'For Each row As DataGridViewRow In DataGridView1.Rows

                    '    Dim status As String =
                    '        row.Cells("colStatus").Value.ToString()

                    '    If status = "aktif" Then
                    '        row.Cells("colAksiStatus").Value = "Nonaktifkan"
                    '    Else
                    '        row.Cells("colAksiStatus").Value = "Aktifkan"
                    '    End If

                    'Next
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mengambil data:" & ex.Message,
                            "error", MessageBoxButtons.OK, MessageBoxIcon.Error) 'munculkan error
        End Try
    End Sub

    Private Sub BersihkanForm()
        tbNama.Clear()
        tbNamaAkun.Clear()
        cbPeran.SelectedIndex = 0
        tbKataSandi.Clear()
        tbNama.Focus()
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        'validasi fields kosong
        If tbNama.Text.Trim() = "" OrElse
                tbNamaAkun.Text.Trim() = "" OrElse
                tbKataSandi.Text.Trim() = "" OrElse
                cbPeran.SelectedIndex = -1 Then
            MessageBox.Show("Semua field wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        'validasi password minimal
        If tbKataSandi.Text.Length < 6 Then
            MessageBox.Show("Password minimal 6 karakter.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            tbKataSandi.Focus()
            Return
        End If

        'hash password
        Dim passwordHash As String = BCrypt.Net.BCrypt.HashPassword(tbKataSandi.Text)

        'masukkan ke db
        Dim query As String =
            "insert into users(nama_lengkap,username,role,status,password_hash) " &
            "values (@nama, @username, @peran, @status, @password)"

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nama", tbNama.Text.Trim())
                    cmd.Parameters.AddWithValue("@username", tbNamaAkun.Text.Trim())
                    cmd.Parameters.AddWithValue("@peran", cbPeran.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@status", "aktif")
                    cmd.Parameters.AddWithValue("@password", passwordHash)

                    cmd.ExecuteNonQuery()
                End Using
            End Using
            BersihkanForm()
            TampilData()

            MessageBox.Show("User berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error",
                       MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DataGridView1_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellMouseLeave
        DataGridView1.Cursor = Cursors.Default
    End Sub

    Private Sub DataGridView1_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellMouseEnter
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim namaKolom As String = DataGridView1.Columns(e.ColumnIndex).Name

        Select Case namaKolom
            Case "colEdit", "colReset", "colAksiStatus"
                DataGridView1.Cursor = Cursors.Hand
            Case Else
                DataGridView1.Cursor = Cursors.Default
        End Select
    End Sub

    Private Sub btnPerubahan_Click(sender As Object, e As EventArgs) Handles btnPerubahan.Click
        If modeResetPasswordBol Then
            ' Proses reset password
            Dim passwordBaru As String = tbKataSandi.Text

            If passwordBaru = "" Then
                MessageBox.Show("Password baru harus diisi.")
                tbKataSandi.Focus()
                Return
            End If

            If passwordBaru.Length < 6 Then
                MessageBox.Show("Password minimal 6 karakter.")
                tbKataSandi.Focus()
                Return
            End If

            Dim konfirmasi As DialogResult = MessageBox.Show(
                "Yakin ingin mereset password pengguna ini?",
                "Konfirmasi Reset Password",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If konfirmasi <> DialogResult.Yes Then Return

            Try
                Dim hashPassword As String = BCrypt.Net.BCrypt.HashPassword(passwordBaru)

                Using conn As MySqlConnection = GetConnection()
                    conn.Open()

                    Dim query As String = "UPDATE users SET password_hash=@password WHERE id_user=@id"

                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@password", hashPassword)
                        cmd.Parameters.AddWithValue("@id", idUserEdit)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Password berhasil direset.")

                ModeTambah()
                TampilData()

            Catch ex As Exception
                MessageBox.Show("Gagal mereset password: " & ex.Message)
            End Try

        Else

            'Validasi input
            If tbNama.Text.Trim() = "" OrElse
           tbNamaAkun.Text.Trim() = "" OrElse
           cbPeran.SelectedIndex = -1 Then

                MessageBox.Show("Semua field wajib diisi.")
                Return

            End If

            If idUserEdit = 0 Then
                MessageBox.Show("Tidak ada data petugas yang sedang diedit.")
                Return
            End If

            Try
                Using conn As MySqlConnection = GetConnection()

                    conn.Open()

                    Dim query As String =
                    "UPDATE users SET " &
                    "nama_lengkap=@nama, " &
                    "username=@username, " &
                    "role=@role " &
                    "WHERE id_user=@id"

                    Using cmd As New MySqlCommand(query, conn)

                        cmd.Parameters.AddWithValue("@nama", tbNama.Text.Trim())
                        cmd.Parameters.AddWithValue("@username", tbNamaAkun.Text.Trim())
                        cmd.Parameters.AddWithValue("@role", cbPeran.SelectedItem.ToString())
                        cmd.Parameters.AddWithValue("@id", idUserEdit)
                        cmd.ExecuteNonQuery()

                    End Using

                End Using

                MessageBox.Show(
                "Data petugas berhasil diperbarui.",
                "Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

                'Kembalikan form ke mode tambah
                ModeTambah()

                'Muat ulang data
                TampilData()

            Catch ex As MySqlException

                If ex.Number = 1062 Then
                    MessageBox.Show("Nama akun sudah digunakan.")
                Else
                    MessageBox.Show("Gagal memperbarui data: " & ex.Message)
                End If

            Catch ex As Exception
                MessageBox.Show("Terjadi kesalahan: " & ex.Message)
            End Try
        End If

    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Dim konfirmasi As DialogResult =
        MessageBox.Show(
            "Batalkan perubahan data?",
            "Konfirmasi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi = DialogResult.Yes Then
            ModeTambah()
        End If
    End Sub

    Private Sub tbCari_TextChanged(sender As Object, e As EventArgs) Handles tbCari.TextChanged
        If dtUsers Is Nothing Then Return

        Dim kata As String = tbCari.Text.Trim()

        If kata = "" Then
            dtUsers.DefaultView.RowFilter = ""
        Else
            Dim aman As String = EscapeLike(kata)
            dtUsers.DefaultView.RowFilter =
                "nama_lengkap LIKE '%" & aman & "%' " &
                "OR username LIKE '%" & aman & "%' " &
                "OR role LIKE '%" & aman & "%'"
        End If
    End Sub

    Private Function EscapeLike(s As String) As String
        Dim sb As New StringBuilder()
        For Each c As Char In s
            Select Case c
                Case "["c : sb.Append("[[]")
                Case "]"c : sb.Append("[]]")
                Case "%"c : sb.Append("[%]")
                Case "*"c : sb.Append("[*]")
                Case "'"c : sb.Append("''")
                Case Else : sb.Append(c)
            End Select
        Next
        Return sb.ToString()
    End Function
End Class