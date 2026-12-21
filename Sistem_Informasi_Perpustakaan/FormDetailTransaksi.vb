Imports MySql.Data.MySqlClient
Public Class FormDetailTransaksi

    Private lune As Boolean = False

    Private Sub showDataTransaksi()
        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection
            Dim query As String = "SELECT * FROM detail_transaksi"
            Dim cmd As New MySqlCommand(query, conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)
            dgvDetailTransaksi.DataSource = table
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data transaksi: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()
        End Try
    End Sub

    Private Sub FormDetailTransaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        showDataTransaksi()
    End Sub
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        lune = True
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub btnDataBuku_Click(sender As Object, e As EventArgs) Handles btnDataBuku.Click
        lune = True
        FormDataBukuvb.Show()
        Me.Close()
    End Sub

    Private Sub btnDataPeminjam_Click(sender As Object, e As EventArgs) Handles btnDataPeminjam.Click
        lune = True
        FormDataPeminjam.Show()
        Me.Close()
    End Sub

    Private Sub FormDetailTransaksi_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If e.CloseReason = CloseReason.UserClosing AndAlso Not lune Then
            Form1.Show()
        End If
    End Sub


End Class