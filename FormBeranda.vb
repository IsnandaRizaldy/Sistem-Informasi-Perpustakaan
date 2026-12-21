Imports MySql.Data.MySqlClient

Public Class FormBeranda

    Sub FormBeranda_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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

    End Sub

End Class