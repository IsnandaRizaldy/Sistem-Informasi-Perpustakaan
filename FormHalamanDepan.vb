Imports MySql.Data.MySqlClient

Public Class FormHalamanDepan

    Private Sub FormHalamanDepan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        TampilkanHalaman(New FormBeranda())
        PanelLblBeranda.BorderStyle = BorderStyle.Fixed3D
        PanelLblBeranda.BackColor = SystemColors.ActiveBorder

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

        lblKeanggotaan.Enabled = False
        lblDaftarKunjungan.Enabled = False
        lblSiklusBuku.Enabled = False
        lblKatalogBuku.Enabled = False
        pbKeanggotaan.Enabled = False
        pbDaftarKunjungan.Enabled = False
        pbSiklusBuku.Enabled = False
        pbKatalogBuku.Enabled = False


    End Sub

    Private Sub TampilkanHalaman(halaman As Form)

        ' Menghapus form yang sebelumnya ditampilkan
        While PanelKonten.Controls.Count > 0
            Dim kontrolLama As Control = PanelKonten.Controls(0)

            PanelKonten.Controls.Remove(kontrolLama)
            kontrolLama.Dispose()
        End While

        ' Mengatur form agar bisa dimasukkan ke dalam Panel
        halaman.TopLevel = False
        halaman.FormBorderStyle = FormBorderStyle.None
        halaman.Dock = DockStyle.Fill

        ' Memasukkan form ke dalam Panel
        PanelKonten.Controls.Add(halaman)

        ' Menampilkan form
        halaman.Show()

    End Sub


    Private Sub ResetMenu()

        ' Mengembalikan semua menu ke kondisi normal

        Dim daftarMenu As Panel() = {
        PanelLblBeranda,
        PanelLblKeanggotaan,
        PanelLblDaftarKunjungan,
        PanelLblSiklusBuku,
        PanelLblKatalogBuku
    }

        For Each menu As Panel In daftarMenu

            menu.BackColor = SystemColors.Control
            menu.BorderStyle = BorderStyle.FixedSingle

        Next

    End Sub


    Private Sub AktifkanMenu(menu As Panel)

        ' Reset seluruh menu terlebih dahulu
        ResetMenu()

        ' Mengubah tampilan menu yang dipilih
        menu.BackColor = SystemColors.ActiveBorder
        menu.BorderStyle = BorderStyle.Fixed3D

    End Sub



    ' Menu Beranda
    Private Sub pbBeranda_Click(sender As Object, e As EventArgs) Handles pbBeranda.Click

        AktifkanMenu(PanelLblBeranda)
        TampilkanHalaman(New FormBeranda())
        PanelLblBeranda.BorderStyle = BorderStyle.Fixed3D
        PanelLblBeranda.BackColor = SystemColors.ActiveBorder

    End Sub

    Private Sub lblBeranda_Click(sender As Object, e As EventArgs) Handles lblBeranda.Click

        AktifkanMenu(PanelLblBeranda)
        TampilkanHalaman(New FormBeranda())
        PanelLblBeranda.BorderStyle = BorderStyle.Fixed3D
        PanelLblBeranda.BackColor = SystemColors.ActiveBorder
    End Sub


    ' Menu Keanggotaan
    'Private Sub pbKeanggotaan_Click(sender As Object, e As EventArgs) Handles pbKeanggotaan.Click

    'TampilkanHalaman(New FormAnggota())

    'End Sub


    ' Menu Daftar Kunjungan
    Private Sub pbDaftarKunjungan_Click(sender As Object, e As EventArgs) Handles pbDaftarKunjungan.Click

        AktifkanMenu(PanelLblDaftarKunjungan)
        TampilkanHalaman(New FormKunjungan())
        PanelLblDaftarKunjungan.BorderStyle = BorderStyle.Fixed3D
        PanelLblDaftarKunjungan.BackColor = SystemColors.ActiveBorder

    End Sub

    Private Sub lblDaftarKunjungan_Click(sender As Object, e As EventArgs) Handles lblDaftarKunjungan.Click

        AktifkanMenu(PanelLblDaftarKunjungan)
        TampilkanHalaman(New FormKunjungan())
        PanelLblDaftarKunjungan.BorderStyle = BorderStyle.Fixed3D
        PanelLblDaftarKunjungan.BackColor = SystemColors.ActiveBorder

    End Sub


    ' Menu Siklus Buku
    'Private Sub pbSiklusBuku_Click(sender As Object, e As EventArgs) Handles pbSiklusBuku.Click

    'TampilkanHalaman(New FormSiklusBuku())

    'End Sub

    ' Menu Katalog Buku
    'Private Sub pbKatalogBuku_Click(sender As Object, e As EventArgs) Handles pbKatalogBuku.Click

    'TampilkanHalaman(New FormKatalogBuku())

    'End Sub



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
            If username = "" OrElse username = "Nama Pengguna" Then
                txtNamaPengguna.Focus()
            Else
                txtKataSandi.Focus()
            End If
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                ' 3. Mencari akun berdasarkan username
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
                    cmd.Parameters.Add("@username", MySqlDbType.VarChar, 50).Value = username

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

                ' 6c. Simpan data user yang login ke ModulGlobal
                ModulGlobal.userId = idUser
                ModulGlobal.userLogin = usernameDb
                ModulGlobal.namaUser = nama
                ModulGlobal.roleUser = role

                ' 7. Menentukan tampilan dashboard berdasarkan role
                Select Case role.ToLower()

                    Case "admin"
                        LabelNamaDanRole.Visible = True
                        LabelNamaDanRole.Text = "Selamat Datang " & role.ToUpper() & " " & nama & "!"

                        PictureBoxRole.Visible = True
                        PictureBoxRole.Image = My.Resources.Logo_Admin_Putih

                        LabelNamaLengkap.Visible = True
                        LabelNamaLengkap.Text = nama

                        lblKeanggotaan.Enabled = True
                        lblDaftarKunjungan.Enabled = True
                        lblSiklusBuku.Enabled = True
                        lblKatalogBuku.Enabled = True
                        pbKeanggotaan.Enabled = True
                        pbDaftarKunjungan.Enabled = True
                        pbSiklusBuku.Enabled = True
                        pbKatalogBuku.Enabled = True

                    Case "petugas"
                        LabelNamaDanRole.Visible = True
                        LabelNamaDanRole.Text = "Selamat Datang " & role.ToUpper() & " " & nama & "!"

                        PictureBoxRole.Visible = True
                        PictureBoxRole.Image = My.Resources.Logo_Petugas_Putih

                        LabelNamaLengkap.Visible = True
                        LabelNamaLengkap.Text = nama

                        lblKeanggotaan.Enabled = True
                        lblDaftarKunjungan.Enabled = True
                        lblSiklusBuku.Enabled = True
                        lblKatalogBuku.Enabled = True
                        pbKeanggotaan.Enabled = True
                        pbDaftarKunjungan.Enabled = True
                        pbSiklusBuku.Enabled = True
                        pbKatalogBuku.Enabled = True

                        TambahUserToolStripMenuItem.Visible = False

                    Case Else
                        MessageBox.Show(
                        "Role akun tidak dikenali!",
                        "Login Gagal",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )
                        Return

                End Select

                txtNamaPengguna.Visible = False
                txtKataSandi.Visible = False
                btnLogin.Visible = False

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

        TampilkanHalaman(New FormCreateAccount())
        ResetMenu()

    End Sub

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click

        Me.Show()
        Me.Close()

    End Sub

    Private Sub lblKeanggotaan_Click(sender As Object, e As EventArgs) Handles lblKeanggotaan.Click
        AktifkanMenu(PanelLblKeanggotaan)
        TampilkanHalaman(New FormBuatAnggota())
        PanelLblKeanggotaan.BorderStyle = BorderStyle.Fixed3D
        PanelLblKeanggotaan.BackColor = SystemColors.ActiveBorder
    End Sub

    Private Sub lblKatalogBuku_Click(sender As Object, e As EventArgs) Handles lblKatalogBuku.Click

    End Sub

    Private Sub pbKeanggotaan_Click(sender As Object, e As EventArgs) Handles pbKeanggotaan.Click

    End Sub
End Class