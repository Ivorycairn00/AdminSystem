Imports MySql.Data.MySqlClient
Public Class FormDetailTransaksi

    Private lune As Boolean = False

    Private Sub showDataTransaksi()
        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection
            Dim query As String = "SELECT dt.id_peminjaman, a.nama, b.judul, dt.tanggal_peminjaman, dt.tanggal_pengembalian " &
                                  "FROM detail_transaksi dt " &
                                  "JOIN anggota a ON dt.id_anggota = a.id_anggota " &
                                  "JOIN buku b ON dt.id_buku = b.id_buku"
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

    Private Sub isiComboBoxNamaPeminjam()
        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection()
            Dim da As New MySqlDataAdapter("SELECT id_anggota, nama FROM anggota", conn)
            Dim table As New DataTable()
            da.Fill(table)
            cmbNamaPeminjam.DataSource = table
            cmbNamaPeminjam.DisplayMember = "nama"
            cmbNamaPeminjam.ValueMember = "id_anggota"
            cmbNamaPeminjam.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Gagal mengisi ComboBox: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()
        End Try
    End Sub

    Private Sub comboBoxBuku()
        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection()
            Dim da As New MySqlDataAdapter("SELECT id_buku, judul FROM buku", conn)
            Dim table As New DataTable()
            da.Fill(table)
            cmbPilihBuku.DataSource = table
            cmbPilihBuku.DisplayMember = "judul"
            cmbPilihBuku.ValueMember = "id_buku"
            cmbPilihBuku.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Gagal mengisi ComboBox: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()
        End Try
    End Sub

    Private Sub FormDetailTransaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        showDataTransaksi()
        isiComboBoxNamaPeminjam()
        comboBoxBuku()
        dgvDetailTransaksi.ReadOnly = True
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

    Private Sub btnDataPeminjam_Click(sender As Object, e As EventArgs) Handles btnDataPeminjam.Click
        lune = True
        FormDataPeminjam.Show()
        Me.Close()
    End Sub

    Private Sub FormDetailTransaksi_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If e.CloseReason = CloseReason.UserClosing AndAlso Not lune Then
            Form1.Show()
            Form1.TampilkanData()
        End If
    End Sub

    Private Sub btnSimpanPeminjaman_Click(sender As Object, e As EventArgs) Handles btnSimpanPeminjaman.Click
        If cmbNamaPeminjam.SelectedIndex = -1 OrElse cmbPilihBuku.SelectedIndex = -1 Then
            MessageBox.Show("Silakan pilih nama peminjam dan buku.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection()
            Dim cekStok As String = "SELECT jumlah_stok FROM buku WHERE id_buku = @id_buku"
            Using cmd As New MySqlCommand(cekStok, conn)
                cmd.Parameters.AddWithValue("@id_buku", cmbPilihBuku.SelectedValue)
                Dim stok As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                If stok <= 0 Then
                    MessageBox.Show("Stok buku ini habis.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            Dim query As String = "INSERT INTO detail_transaksi (id_anggota, id_buku, tanggal_peminjaman, tanggal_pengembalian) VALUES (@id_anggota, @id_buku, @tanggal_pinjam, @tanggal_kembali)"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id_anggota", cmbNamaPeminjam.SelectedValue)
                cmd.Parameters.AddWithValue("@id_buku", cmbPilihBuku.SelectedValue)
                cmd.Parameters.AddWithValue("@tanggal_pinjam", dtpTanggalPeminjaman.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@tanggal_kembali", dtpTanggalPengembalian.Value.ToString("yyyy-MM-dd"))
                cmd.ExecuteNonQuery()
            End Using

            Dim updateStok As String = "UPDATE buku SET jumlah_stok = jumlah_stok - 1 WHERE id_buku = @id_buku"
            Using cmd As New MySqlCommand(updateStok, conn)
                cmd.Parameters.AddWithValue("@id_buku", cmbPilihBuku.SelectedValue)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data peminjaman berhasil disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)

            cmbNamaPeminjam.SelectedIndex = -1
            cmbPilihBuku.SelectedIndex = -1
            showDataTransaksi()
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()
        End Try
    End Sub

    Private Sub btnDeleteTransakai_Click(sender As Object, e As EventArgs) Handles btnDeleteTransakai.Click
        If dgvDetailTransaksi.SelectedRows.Count = 0 Then
            MessageBox.Show("Silakan pilih data transaksi yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idPeminjaman As String = Convert.ToString(dgvDetailTransaksi.SelectedRows(0).Cells("id_peminjaman").Value)
        Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus data transaksi ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If konfirmasi = DialogResult.No Then Return

        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection()
            Dim sqlcek As String = "SELECT id_buku FROM detail_transaksi WHERE id_peminjaman = @id_peminjaman"
            Dim idBuku As Integer

            Using cmdCek As New MySqlCommand(sqlcek, conn)
                cmdCek.Parameters.AddWithValue("@id_peminjaman", idPeminjaman)
                idBuku = Convert.ToInt32(cmdCek.ExecuteScalar())
            End Using

            Dim sqlupdateStok As String = "UPDATE buku SET jumlah_stok = jumlah_stok + 1 WHERE id_buku = @id_buku"
            Using cmdUpdateStok As New MySqlCommand(sqlupdateStok, conn)
                cmdUpdateStok.Parameters.AddWithValue("@id_buku", idBuku)
                cmdUpdateStok.ExecuteNonQuery()
            End Using

            Dim sqlDelete As String = "DELETE FROM detail_transaksi WHERE id_peminjaman = @id_peminjaman"
            Using cmdDelete As New MySqlCommand(sqlDelete, conn)
                cmdDelete.Parameters.AddWithValue("@id_peminjaman", idPeminjaman)
                cmdDelete.ExecuteNonQuery()
            End Using

            MessageBox.Show("Data transaksi berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            showDataTransaksi()
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()
        End Try




    End Sub

    Private Sub btnUpdateTransaksi_Click(sender As Object, e As EventArgs) Handles btnUpdateTransaksi.Click
        If dgvDetailTransaksi.SelectedRows.Count = 0 Then
            MessageBox.Show("Silakan pilih data transaksi yang ingin diperbarui.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cmbNamaPeminjam.SelectedIndex = -1 OrElse cmbPilihBuku.SelectedIndex = -1 Then
            MessageBox.Show("Silakan pilih nama peminjam dan buku.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idPeminjaman As String = Convert.ToString(dgvDetailTransaksi.SelectedRows(0).Cells("id_peminjaman").Value)

        Try
            Dim conn As MySqlConnection = Koneksi.GetConnection()
            Dim sql As String = "UPDATE detail_transaksi SET id_anggota=@id_anggota, id_buku=@id_buku, tanggal_peminjaman=@tanggal_pinjam, tanggal_pengembalian=@tanggal_kembali WHERE id_peminjaman=@id_peminjaman"

            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id_anggota", cmbNamaPeminjam.SelectedValue)
                cmd.Parameters.AddWithValue("@id_buku", cmbPilihBuku.SelectedValue)
                cmd.Parameters.AddWithValue("@tanggal_pinjam", dtpTanggalPeminjaman.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@tanggal_kembali", dtpTanggalPengembalian.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@id_peminjaman", idPeminjaman)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("Data transaksi berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            showDataTransaksi()
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Koneksi.TutupKoneksi()
        End Try
    End Sub
End Class