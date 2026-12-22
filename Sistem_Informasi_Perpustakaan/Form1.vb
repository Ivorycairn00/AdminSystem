Imports MySql.Data.MySqlClient

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilkanData()
        Aktivitas()
        dgvAktivitas.ReadOnly = True
    End Sub

    Private Sub Form1_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        Aktivitas()
    End Sub

    Public Sub TampilkanData()
        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection

            Dim cmdBuku As New MySqlCommand("SELECT COUNT(*) FROM buku", conn)
            lblAngkaBuku.Text = cmdBuku.ExecuteScalar().ToString()

            Dim cmdPeminjam As New MySqlCommand("SELECT COUNT(*) FROM anggota", conn)
            lblAngkaPeminjam.Text = cmdPeminjam.ExecuteScalar().ToString()

            Dim cmdTransaksi As New MySqlCommand("SELECT COUNT(*) FROM detail_transaksi", conn)
            lblAngkaTransaksi.Text = cmdTransaksi.ExecuteScalar().ToString()


        Catch ex As Exception

            MessageBox.Show("Gagal menampilkan data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()

        End Try
    End Sub

    Public Sub Aktivitas()
        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection
            Dim query As String = "SELECT dt.id_peminjaman, a.nama, b.judul, dt.tanggal_peminjaman, dt.tanggal_pengembalian " &
                                  "FROM detail_transaksi dt " &
                                  "JOIN anggota a ON dt.id_anggota = a.id_anggota " &
                                  "JOIN buku b ON dt.id_buku = b.id_buku " &
                                  "ORDER BY dt.tanggal_peminjaman DESC LIMIT 6"
            Dim da As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvAktivitas.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan aktivitas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()
        End Try
    End Sub

    Private Sub btnDataBuku_Click(sender As Object, e As EventArgs) Handles btnDataBuku.Click
        FormDataBukuvb.Show()
        Me.Hide()
    End Sub

    Private Sub btnDataPeminjam_Click(sender As Object, e As EventArgs) Handles btnDataPeminjam.Click
        FormDataPeminjam.Show()
        Me.Hide()
    End Sub

    Private Sub btnDetailTransaksi_Click(sender As Object, e As EventArgs) Handles btnDetailTransaksi.Click
        FormDetailTransaksi.Show()
        Me.Hide()
    End Sub


End Class
