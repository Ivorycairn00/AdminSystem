Imports MySql.Data.MySqlClient
Public Class FormDataPeminjam

    Private lune As Boolean = False

    Private Sub showdataPeminjam()
        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection
            Dim query As String = "SELECT * FROM anggota"
            Dim cmd As New MySqlCommand(query, conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)
            dgvDataPeminjam.DataSource = table
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()
        End Try
    End Sub

    Private Sub FormDataPeminjam_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        showdataPeminjam()
        dgvDataPeminjam.Columns("id_anggota").ReadOnly = True
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        lune = True
        Form1.Show()
        Form1.TampilkanData()
        Me.Close()
    End Sub

    Private Sub btnDataBuku_Click(sender As Object, e As EventArgs) Handles btnDataBuku.Click
        lune = True
        FormDataBukuvb.Show()
        Me.Close()
    End Sub

    Private Sub btnDetailTransaksi_Click(sender As Object, e As EventArgs) Handles btnDetailTransaksi.Click
        lune = True
        FormDetailTransaksi.Show()
        Me.Close()
    End Sub

    Private Sub FormDataPeminjam_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If e.CloseReason = CloseReason.UserClosing AndAlso Not lune Then
            Form1.Show()
            Form1.TampilkanData()
        End If
    End Sub

    Private Sub btnTmbhUpPeminjam_Click(sender As Object, e As EventArgs) Handles btnTmbhUpPeminjam.Click
        dgvDataPeminjam.EndEdit()

        Try
            Dim conn = Koneksi.GetConnection
            For Each row As DataGridViewRow In dgvDataPeminjam.Rows
                If row.IsNewRow Then Continue For
                Dim id_anggota = Convert.ToString(row.Cells("id_anggota").Value)
                Dim nama = Convert.ToString(row.Cells("nama").Value)
                Dim alamat = Convert.ToString(row.Cells("alamat").Value)
                Dim no_telpon = Convert.ToString(row.Cells("no_telpon").Value)

                If String.IsNullOrWhiteSpace(nama) OrElse String.IsNullOrWhiteSpace(alamat) OrElse String.IsNullOrWhiteSpace(no_telpon) Then
                    MessageBox.Show("Semua kolom harus diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                If no_telpon.Length < 10 Then
                    MessageBox.Show("Nomor telepon harus memiliki minimal 10 digit.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim sql As String
                If String.IsNullOrWhiteSpace(id_anggota) Then
                    sql = "INSERT INTO anggota (nama, alamat, no_telpon) VALUES (@nama, @alamat, @no_telpon)"
                Else
                    sql = "UPDATE anggota SET nama=@nama, alamat=@alamat, no_telpon=@no_telpon WHERE id_anggota=@id_anggota"
                End If
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@nama", nama)
                    cmd.Parameters.AddWithValue("@alamat", alamat)
                    cmd.Parameters.AddWithValue("@no_telpon", no_telpon)
                    If Not String.IsNullOrWhiteSpace(id_anggota) Then
                        cmd.Parameters.AddWithValue("@id_anggota", id_anggota)
                    End If
                    cmd.ExecuteNonQuery()
                End Using
            Next
            MessageBox.Show("Data berhasil disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            showdataPeminjam()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()
        End Try
    End Sub

    Private Sub btnDeletePeminjam_Click(sender As Object, e As EventArgs) Handles btnDeletePeminjam.Click
        If dgvDataPeminjam.SelectedRows.Count = 0 Then
            MessageBox.Show("Pilih baris yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim id_anggota = Convert.ToString(dgvDataPeminjam.SelectedRows(0).Cells("id_anggota").Value)
        Dim nama = Convert.ToString(dgvDataPeminjam.SelectedRows(0).Cells("nama").Value)

        Dim konfirmasi As DialogResult
        konfirmasi = MessageBox.Show("Apakah Anda yakin ingin menghapus data anggota '" & nama & "'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            Try
                Dim conn = Koneksi.GetConnection
                Dim sql As String = "DELETE FROM anggota WHERE id_anggota=@id_anggota"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id_anggota", id_anggota)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Data berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                showdataPeminjam()
            Catch ex As MySqlException
                If ex.Number = 1451 Then
                    MessageBox.Show("Anggota tidak dapat dihapus karena masih memiliki riwayat transaksi di detail_transaksi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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