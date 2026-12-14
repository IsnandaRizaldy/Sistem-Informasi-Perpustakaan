Imports MySql.Data.MySqlClient

Public Class FormHalamanDepan

    Private Sub FormHalamanDepan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        TimerJam.Enabled = True
        TimerJam.Interval = 1000

        LabelNamaDanRole.Visible = False
        PictureBoxRole.Visible = False
        LabelNamaLengkap.Visible = False

        txtNamaPengguna.Visible = True
        txtNamaPengguna.Clear()
        txtNamaPengguna_Leave(sender, e)
        txtKataSandi.Visible = True
        txtKataSandi.Clear()
        txtKataSandi_Leave(sender, e)
        btnLogin.Visible = True


    End Sub

    Private Sub TimerJam_Tick(sender As Object, e As EventArgs) Handles TimerJam.Tick

        LabelTanggalDanWaktu.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy | HH:mm:ss")

    End Sub

    'TextBox Nama Pengguna Kalau di Klik akan hilang isinya dan warnana berubah
    Private Sub txtNamaPengguna_Enter(sender As Object, e As EventArgs) Handles txtNamaPengguna.Enter

        If txtNamaPengguna.Text = "Nama Pengguna" Then

            txtNamaPengguna.Text = ""
            txtNamaPengguna.ForeColor = SystemColors.ControlText

        End If

    End Sub

    Private Sub txtNamaPengguna_Leave(sender As Object, e As EventArgs) Handles txtNamaPengguna.Leave

        If txtNamaPengguna.Text.Trim() = "" Then

            txtNamaPengguna.Text = "Nama Pengguna"
            txtNamaPengguna.ForeColor = SystemColors.ScrollBar

        End If

    End Sub

    'TextBox Kata Sandi Kalau di Klik akan hilang isinya dan warnana berubah
    Private Sub txtKataSandi_Enter(sender As Object, e As EventArgs) Handles txtKataSandi.Enter

        If txtKataSandi.Text = "Kata Sandi" Then

            txtKataSandi.UseSystemPasswordChar = True
            txtKataSandi.Text = ""
            txtKataSandi.ForeColor = SystemColors.ControlText

        End If



    End Sub

    Private Sub txtKataSandi_Leave(sender As Object, e As EventArgs) Handles txtKataSandi.Leave

        If txtKataSandi.Text.Trim() = "" Then

            txtKataSandi.Text = "Kata Sandi"
            txtKataSandi.ForeColor = SystemColors.ScrollBar
            txtKataSandi.UseSystemPasswordChar = False

        End If

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        ' 1. Mengambil input dari pengguna
        Dim username As String = txtNamaPengguna.Text.Trim()
        Dim password As String = txtKataSandi.Text

        ' 2. Preventif kalau inputnya kosong
        If username = "" OrElse username = "Nama Pengguna" OrElse
           password = "" OrElse password = "Kata Sandi" Then
            MessageBox.Show(
                "Username dan password tidak boleh kosong!",
                "Peringatan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()

                conn.Open()

                ' 3. Mencari akun berdasarkan username (tambahkan id_user & username)
                Dim sql As String =
                    "SELECT id_user, username, nama_lengkap, role, password_hash " &
                    "FROM users " &
                    "WHERE username = @username " &
                    "AND status = 'aktif' LIMIT 1"

                Dim idUser As Integer = 0
                Dim usernameDb As String = ""
                Dim nama As String = ""
                Dim role As String = ""
                Dim passwordDatabase As String = ""

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.Add(
                        "@username", MySqlDbType.VarChar, 50
                    ).Value = username

                    Using reader As MySqlDataReader = cmd.ExecuteReader()

                        ' 4. Memeriksa apakah akun ditemukan
                        If Not reader.Read() Then
                            MessageBox.Show(
                                "Username tidak ditemukan atau akun tidak aktif!",
                                "Login Gagal",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            )
                            txtNamaPengguna.Focus()
                            Return
                        End If

                        ' 5. Mengambil data akun dari database
                        Dim nama As String = reader("nama_lengkap").ToString()
                        Dim role As String = reader("role").ToString()
                        Dim passwordDatabase As String =
                        reader("password_hash").ToString()

                        ' 6. Membandingkan password
                        If password <> passwordDatabase Then

                            MessageBox.Show(
                            "Password salah!",
                            "Login Gagal",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        )
                            txtKataSandi.Clear()
                            txtKataSandi.Focus()
                            Return

                        End If

                        ' 7. Menentukan dashboard berdasarkan role
                        'Tergantung Rolenya, akan berbeda beberapa tampilan di beranda
                        Select Case role.ToLower()
                        idUser = Convert.ToInt32(reader("id_user"))
                        usernameDb = reader("username").ToString()
                        nama = reader("nama_lengkap").ToString()
                        role = reader("role").ToString()
                        passwordDatabase = reader("password_hash").ToString()

                    End Using
                End Using

                ' 6. Membandingkan password (BCrypt + fallback plaintext)
                If Not VerifikasiPassword(password, passwordDatabase) Then
                    MessageBox.Show(
                        "Password salah!",
                        "Login Gagal",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )
                    txtKataSandi.Clear()
                    txtKataSandi.Focus()
                    Return
                End If

                ' 6b. Opsional: akun lama plaintext otomatis di-upgrade ke BCrypt
                If Not passwordDatabase.StartsWith("$2") Then
                    Dim hashBaru As String = BCrypt.Net.BCrypt.HashPassword(password)
                    Using connUpd As MySqlConnection = GetConnection()
                        connUpd.Open()
                        Using cmdUpd As New MySqlCommand(
                            "UPDATE users SET password_hash = @hash WHERE id_user = @id", connUpd)
                            cmdUpd.Parameters.AddWithValue("@hash", hashBaru)
                            cmdUpd.Parameters.AddWithValue("@id", idUser)
                            cmdUpd.ExecuteNonQuery()
                        End Using
                    End Using
                End If

                                PictureBoxRole.Visible = True
                                PictureBoxRole.Image = My.Resources.Logo_Admin_Putih
                ' 6c. Simpan data user yang login ke ModulGlobal
                ModulGlobal.userId = idUser
                ModulGlobal.userLogin = usernameDb
                ModulGlobal.namaUser = nama
                ModulGlobal.roleUser = role

                ' 7. Menentukan dashboard berdasarkan role
                Select Case role.ToLower()

                    Case "admin"

                        LabelNamaDanRole.Visible = True
                        LabelNamaDanRole.Text = "Selamat Datang " & role.ToUpper() & " " & nama & "!"

                        PictureBoxRole.Visible = True
                        PictureBoxRole.Image = My.Resources.Logo_Admin_Putih

                        LabelNamaLengkap.Visible = True
                        LabelNamaLengkap.Text = nama

                        txtNamaPengguna.Visible = False
                        txtKataSandi.Visible = False
                        btnLogin.Visible = False

                    Case "petugas"

                        LabelNamaDanRole.Visible = True
                        LabelNamaDanRole.Text = "Selamat Datang " & role.ToUpper() & " " & nama & "!"

                        PictureBoxRole.Visible = True
                        PictureBoxRole.Image = My.Resources.Logo_Petugas_Putih

                        LabelNamaLengkap.Visible = True
                        LabelNamaLengkap.Text = nama

                        txtNamaPengguna.Visible = False
                        txtKataSandi.Visible = False
                        btnLogin.Visible = False

                    Case Else
                        MessageBox.Show(
                            "Role akun tidak dikenali!",
                            "Login Gagal",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        )
                        Return

                End Select

                MessageBox.Show(
                    "Login Berhasil",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                )

            End Using

        Catch ex As MySqlException

            MessageBox.Show(
                "Gagal mengakses database: " & ex.Message,
                "Kesalahan Database",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    Private Function VerifikasiPassword(passwordInput As String, hashDiDatabase As String) As Boolean
        If String.IsNullOrEmpty(hashDiDatabase) Then Return False

        ' A. Hash BCrypt (hasil form pembuatan akun)
        If hashDiDatabase.StartsWith("$2") Then
            Try
                Return BCrypt.Net.BCrypt.Verify(passwordInput, hashDiDatabase)
            Catch
                Return False
            End Try
        End If

        ' B. Fallback akun contoh lama yang masih plaintext (111111, 222222, 333333)
        If passwordInput = hashDiDatabase Then
            Return True
        End If

        Return False
    End Function

    Sub txtPintasanGridView_Enter(sender As Object, e As EventArgs) Handles txtPintasanGridView.Enter

        If txtPintasanGridView.Text = "Cari" Then

            txtPintasanGridView.Text = ""
            txtPintasanGridView.ForeColor = SystemColors.ControlText

        End If

    End Sub

    Sub txtPintasanGridView_Leave(Sender As Object, e As EventArgs) Handles txtPintasanGridView.Leave

        If txtPintasanGridView.Text.Trim() = "" Then

            txtPintasanGridView.Text = "Cari"
            txtPintasanGridView.ForeColor = SystemColors.ScrollBar

        End If

    End Sub

    Private Sub PictureBoxRole_Click(sender As Object, e As EventArgs) Handles PictureBoxRole.Click

        dropdownUser.Show(PictureBoxRole, New Point(0, PictureBoxRole.Height))

    End Sub

    Private Sub TambahUserToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TambahUserToolStripMenuItem.Click

        Me.Hide()
        FormCreateAccount.Show()

    End Sub

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click

        FormHalamanDepan_Load(sender, e)

    End Sub
End Class