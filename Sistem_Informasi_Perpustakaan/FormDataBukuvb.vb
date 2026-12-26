Imports MySql.Data.MySqlClient

Public Class FormDataBukuvb
    Private lune As Boolean = False

    Private Sub showdata()
        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection()
            Dim cmd As New MySqlCommand("SELECT * FROM buku", conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)
            dgvDataBuku.DataSource = table

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()
        End Try

    End Sub
    Private Sub FormDataBukuvb_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        showdata()
        dgvDataBuku.Columns("id_buku").ReadOnly = True
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        lune = True
        Form1.Show()
        Form1.TampilkanData()
        Me.Close()
    End Sub

    Private Sub btnDataPeminjam_Click(sender As Object, e As EventArgs) Handles btnDataPeminjam.Click
        lune = True
        FormDataPeminjam.Show()
        Me.Close()
    End Sub

    Private Sub btnDetailTransaksi_Click(sender As Object, e As EventArgs) Handles btnDetailTransaksi.Click
        lune = True
        FormDetailTransaksi.Show()
        Me.Close()
    End Sub

    Private Sub FormDataBukuvb_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If e.CloseReason = CloseReason.UserClosing AndAlso Not lune Then
            Form1.Show()
            Form1.TampilkanData()
        End If
    End Sub

    Private Sub btnTambahBuku_Click(sender As Object, e As EventArgs) Handles btnTambahBuku.Click
        Try
            dgvDataBuku.EndEdit()
            Dim conn As MySqlConnection = Koneksi.GetConnection()
            For Each row As DataGridViewRow In dgvDataBuku.Rows
                If row.IsNewRow Then Continue For
                Dim id_buku As String = Convert.ToString(row.Cells("id_buku").Value)
                Dim judul As String = Convert.ToString(row.Cells("judul").Value)
                Dim pengarang As String = Convert.ToString(row.Cells("pengarang").Value)
                Dim penerbit As String = Convert.ToString(row.Cells("penerbit").Value)
                Dim tahun_terbit As String = Convert.ToString(row.Cells("tahun_terbit").Value)
                Dim jumlah_stok As String = Convert.ToString(row.Cells("jumlah_stok").Value)

                If String.IsNullOrWhiteSpace(judul) OrElse String.IsNullOrWhiteSpace(pengarang) OrElse String.IsNullOrWhiteSpace(penerbit) OrElse String.IsNullOrWhiteSpace(tahun_terbit) OrElse String.IsNullOrWhiteSpace(jumlah_stok) Then
                    MessageBox.Show("Semua kolom harus diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim sql As String
                If String.IsNullOrWhiteSpace(id_buku) Then
                    sql = "INSERT INTO buku (judul, pengarang, penerbit, tahun_terbit, jumlah_stok) VALUES (@judul, @pengarang, @penerbit, @tahun_terbit, @jumlah_stok)"
                Else
                    sql = "UPDATE buku SET judul=@judul, pengarang=@pengarang, penerbit=@penerbit, tahun_terbit=@tahun_terbit, jumlah_stok=@jumlah_stok WHERE id_buku=@id_buku"
                End If
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@judul", judul)
                    cmd.Parameters.AddWithValue("@pengarang", pengarang)
                    cmd.Parameters.AddWithValue("@penerbit", penerbit)
                    cmd.Parameters.AddWithValue("@tahun_terbit", tahun_terbit)
                    cmd.Parameters.AddWithValue("@jumlah_stok", jumlah_stok)

                    If Not String.IsNullOrWhiteSpace(id_buku) Then
                        cmd.Parameters.AddWithValue("@id_buku", id_buku)
                    End If
                    cmd.ExecuteNonQuery()
                End Using
            Next
            MessageBox.Show("Data berhasil disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            showdata()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()
        End Try
    End Sub

    Private Sub btnHapusBuku_Click(sender As Object, e As EventArgs) Handles btnHapusBuku.Click
        If dgvDataBuku.SelectedRows.Count = 0 Then
            MessageBox.Show("Pilih baris yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim id_buku As String = Convert.ToString(dgvDataBuku.SelectedRows(0).Cells("id_buku").Value)
        Dim judul As String = Convert.ToString(dgvDataBuku.SelectedRows(0).Cells("judul").Value)

        Dim konfirmasi As DialogResult
        konfirmasi = MessageBox.Show("Apakah Anda yakin ingin menghapus buku dengan judul '" & judul & "'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            Try
                Dim conn As MySqlConnection = Koneksi.GetConnection()
                Dim sql As String = "DELETE FROM buku WHERE id_buku=@id_buku"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id_buku", id_buku)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Data berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                showdata()
            Catch ex As MySqlException
                If ex.Number = 1451 Then
                    MessageBox.Show("Buku tidak dapat dihapus karena masih memiliki riwayat transaksi di detail_transaksi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Gagal menghapus data: " & ex.Message)
                End If
            Catch ex As Exception
                MessageBox.Show("Gagal menghapus data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                Koneksi.TutupKoneksi()
            End Try
        End If
    End Sub
End Class