<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDetailTransaksi
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        PanelSidebar = New Panel()
        btnDetailTransaksi = New Button()
        btnDataPeminjam = New Button()
        btnDataBuku = New Button()
        btnDashboard = New Button()
        lblLibrarySystem = New Label()
        lblJudulTransaksi = New Label()
        lblIDPeminjaman = New Label()
        txtIDPeminjaman = New TextBox()
        lblNamaPeminjam = New Label()
        cmbNamaPeminjam = New ComboBox()
        lblPilihBuku = New Label()
        cmbPilihBuku = New ComboBox()
        lblTanggalPeminjam = New Label()
        dtpTanggalPeminjaman = New DateTimePicker()
        lblTanggalPengembalian = New Label()
        dtpTanggalPengembalian = New DateTimePicker()
        btnSimpanPeminjaman = New Button()
        btnUpdateTransaksi = New Button()
        dgvDetailTransaksi = New DataGridView()
        btnDeleteTransakai = New Button()
        PanelSidebar.SuspendLayout()
        CType(dgvDetailTransaksi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PanelSidebar
        ' 
        PanelSidebar.BackColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        PanelSidebar.Controls.Add(btnDetailTransaksi)
        PanelSidebar.Controls.Add(btnDataPeminjam)
        PanelSidebar.Controls.Add(btnDataBuku)
        PanelSidebar.Controls.Add(btnDashboard)
        PanelSidebar.Controls.Add(lblLibrarySystem)
        PanelSidebar.Dock = DockStyle.Left
        PanelSidebar.Location = New Point(0, 0)
        PanelSidebar.Margin = New Padding(2)
        PanelSidebar.Name = "PanelSidebar"
        PanelSidebar.Size = New Size(200, 565)
        PanelSidebar.TabIndex = 3
        ' 
        ' btnDetailTransaksi
        ' 
        btnDetailTransaksi.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
        btnDetailTransaksi.FlatStyle = FlatStyle.Flat
        btnDetailTransaksi.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDetailTransaksi.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDetailTransaksi.Location = New Point(17, 346)
        btnDetailTransaksi.Margin = New Padding(2)
        btnDetailTransaksi.Name = "btnDetailTransaksi"
        btnDetailTransaksi.Size = New Size(168, 36)
        btnDetailTransaksi.TabIndex = 4
        btnDetailTransaksi.Text = "Detail Transaksi"
        btnDetailTransaksi.UseVisualStyleBackColor = False
        ' 
        ' btnDataPeminjam
        ' 
        btnDataPeminjam.BackColor = Color.White
        btnDataPeminjam.FlatStyle = FlatStyle.Flat
        btnDataPeminjam.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDataPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDataPeminjam.Location = New Point(17, 266)
        btnDataPeminjam.Margin = New Padding(2)
        btnDataPeminjam.Name = "btnDataPeminjam"
        btnDataPeminjam.Size = New Size(168, 36)
        btnDataPeminjam.TabIndex = 3
        btnDataPeminjam.Text = "Data Peminjam "
        btnDataPeminjam.UseVisualStyleBackColor = False
        ' 
        ' btnDataBuku
        ' 
        btnDataBuku.BackColor = Color.White
        btnDataBuku.FlatStyle = FlatStyle.Flat
        btnDataBuku.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDataBuku.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDataBuku.Location = New Point(17, 192)
        btnDataBuku.Margin = New Padding(2)
        btnDataBuku.Name = "btnDataBuku"
        btnDataBuku.Size = New Size(168, 36)
        btnDataBuku.TabIndex = 2
        btnDataBuku.Text = "Data Buku"
        btnDataBuku.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.White
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDashboard.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDashboard.Location = New Point(17, 121)
        btnDashboard.Margin = New Padding(2)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(168, 36)
        btnDashboard.TabIndex = 1
        btnDashboard.Text = "Dashboard"
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' lblLibrarySystem
        ' 
        lblLibrarySystem.AutoSize = True
        lblLibrarySystem.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLibrarySystem.ForeColor = Color.White
        lblLibrarySystem.Location = New Point(0, 42)
        lblLibrarySystem.Margin = New Padding(2, 0, 2, 0)
        lblLibrarySystem.Name = "lblLibrarySystem"
        lblLibrarySystem.Size = New Size(211, 32)
        lblLibrarySystem.TabIndex = 0
        lblLibrarySystem.Text = "LIBRARY SYSTEM"
        ' 
        ' lblJudulTransaksi
        ' 
        lblJudulTransaksi.AutoSize = True
        lblJudulTransaksi.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulTransaksi.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblJudulTransaksi.Location = New Point(224, 20)
        lblJudulTransaksi.Margin = New Padding(2, 0, 2, 0)
        lblJudulTransaksi.Name = "lblJudulTransaksi"
        lblJudulTransaksi.Size = New Size(279, 46)
        lblJudulTransaksi.TabIndex = 4
        lblJudulTransaksi.Text = "Detail Transaksi "
        ' 
        ' lblIDPeminjaman
        ' 
        lblIDPeminjaman.AutoSize = True
        lblIDPeminjaman.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblIDPeminjaman.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblIDPeminjaman.Location = New Point(224, 82)
        lblIDPeminjaman.Margin = New Padding(2, 0, 2, 0)
        lblIDPeminjaman.Name = "lblIDPeminjaman"
        lblIDPeminjaman.Size = New Size(155, 28)
        lblIDPeminjaman.TabIndex = 6
        lblIDPeminjaman.Text = "ID Peminjaman"
        ' 
        ' txtIDPeminjaman
        ' 
        txtIDPeminjaman.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtIDPeminjaman.Location = New Point(224, 110)
        txtIDPeminjaman.Margin = New Padding(2)
        txtIDPeminjaman.Name = "txtIDPeminjaman"
        txtIDPeminjaman.ReadOnly = True
        txtIDPeminjaman.Size = New Size(241, 30)
        txtIDPeminjaman.TabIndex = 7
        txtIDPeminjaman.Text = "Auto-generate..."
        ' 
        ' lblNamaPeminjam
        ' 
        lblNamaPeminjam.AutoSize = True
        lblNamaPeminjam.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNamaPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblNamaPeminjam.Location = New Point(224, 153)
        lblNamaPeminjam.Margin = New Padding(2, 0, 2, 0)
        lblNamaPeminjam.Name = "lblNamaPeminjam"
        lblNamaPeminjam.Size = New Size(167, 28)
        lblNamaPeminjam.TabIndex = 8
        lblNamaPeminjam.Text = "Nama Peminjam"
        ' 
        ' cmbNamaPeminjam
        ' 
        cmbNamaPeminjam.DropDownStyle = ComboBoxStyle.DropDownList
        cmbNamaPeminjam.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbNamaPeminjam.FormattingEnabled = True
        cmbNamaPeminjam.Location = New Point(224, 181)
        cmbNamaPeminjam.Margin = New Padding(2)
        cmbNamaPeminjam.Name = "cmbNamaPeminjam"
        cmbNamaPeminjam.Size = New Size(241, 31)
        cmbNamaPeminjam.TabIndex = 9
        ' 
        ' lblPilihBuku
        ' 
        lblPilihBuku.AutoSize = True
        lblPilihBuku.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPilihBuku.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblPilihBuku.Location = New Point(224, 221)
        lblPilihBuku.Margin = New Padding(2, 0, 2, 0)
        lblPilihBuku.Name = "lblPilihBuku"
        lblPilihBuku.Size = New Size(108, 28)
        lblPilihBuku.TabIndex = 10
        lblPilihBuku.Text = "Pilih Buku"
        ' 
        ' cmbPilihBuku
        ' 
        cmbPilihBuku.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPilihBuku.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbPilihBuku.FormattingEnabled = True
        cmbPilihBuku.Location = New Point(224, 249)
        cmbPilihBuku.Margin = New Padding(2)
        cmbPilihBuku.Name = "cmbPilihBuku"
        cmbPilihBuku.Size = New Size(241, 31)
        cmbPilihBuku.TabIndex = 11
        ' 
        ' lblTanggalPeminjam
        ' 
        lblTanggalPeminjam.AutoSize = True
        lblTanggalPeminjam.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTanggalPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblTanggalPeminjam.Location = New Point(224, 287)
        lblTanggalPeminjam.Margin = New Padding(2, 0, 2, 0)
        lblTanggalPeminjam.Name = "lblTanggalPeminjam"
        lblTanggalPeminjam.Size = New Size(185, 28)
        lblTanggalPeminjam.TabIndex = 12
        lblTanggalPeminjam.Text = "Tanggal Peminjam"
        ' 
        ' dtpTanggalPeminjaman
        ' 
        dtpTanggalPeminjaman.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpTanggalPeminjaman.Format = DateTimePickerFormat.Short
        dtpTanggalPeminjaman.Location = New Point(224, 323)
        dtpTanggalPeminjaman.Margin = New Padding(2)
        dtpTanggalPeminjaman.Name = "dtpTanggalPeminjaman"
        dtpTanggalPeminjaman.Size = New Size(241, 30)
        dtpTanggalPeminjaman.TabIndex = 13
        ' 
        ' lblTanggalPengembalian
        ' 
        lblTanggalPengembalian.AutoSize = True
        lblTanggalPengembalian.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTanggalPengembalian.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblTanggalPengembalian.Location = New Point(224, 364)
        lblTanggalPengembalian.Margin = New Padding(2, 0, 2, 0)
        lblTanggalPengembalian.Name = "lblTanggalPengembalian"
        lblTanggalPengembalian.Size = New Size(225, 28)
        lblTanggalPengembalian.TabIndex = 14
        lblTanggalPengembalian.Text = "Tanggal Pengembalian"
        ' 
        ' dtpTanggalPengembalian
        ' 
        dtpTanggalPengembalian.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpTanggalPengembalian.Format = DateTimePickerFormat.Short
        dtpTanggalPengembalian.Location = New Point(224, 399)
        dtpTanggalPengembalian.Margin = New Padding(2)
        dtpTanggalPengembalian.Name = "dtpTanggalPengembalian"
        dtpTanggalPengembalian.Size = New Size(241, 30)
        dtpTanggalPengembalian.TabIndex = 15
        ' 
        ' btnSimpanPeminjaman
        ' 
        btnSimpanPeminjaman.FlatStyle = FlatStyle.Flat
        btnSimpanPeminjaman.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSimpanPeminjaman.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnSimpanPeminjaman.Location = New Point(224, 450)
        btnSimpanPeminjaman.Margin = New Padding(2)
        btnSimpanPeminjaman.Name = "btnSimpanPeminjaman"
        btnSimpanPeminjaman.Size = New Size(194, 36)
        btnSimpanPeminjaman.TabIndex = 16
        btnSimpanPeminjaman.Text = "Simpan Peminjaman"
        btnSimpanPeminjaman.UseVisualStyleBackColor = True
        ' 
        ' btnUpdateTransaksi
        ' 
        btnUpdateTransaksi.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
        btnUpdateTransaksi.FlatStyle = FlatStyle.Flat
        btnUpdateTransaksi.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnUpdateTransaksi.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnUpdateTransaksi.Location = New Point(442, 450)
        btnUpdateTransaksi.Margin = New Padding(2)
        btnUpdateTransaksi.Name = "btnUpdateTransaksi"
        btnUpdateTransaksi.Size = New Size(144, 36)
        btnUpdateTransaksi.TabIndex = 17
        btnUpdateTransaksi.Text = " Update"
        btnUpdateTransaksi.UseVisualStyleBackColor = False
        ' 
        ' dgvDetailTransaksi
        ' 
        dgvDetailTransaksi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDetailTransaksi.ColumnHeadersHeight = 40
        dgvDetailTransaksi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvDetailTransaksi.Location = New Point(493, 66)
        dgvDetailTransaksi.Margin = New Padding(2)
        dgvDetailTransaksi.Name = "dgvDetailTransaksi"
        dgvDetailTransaksi.RowHeadersWidth = 62
        dgvDetailTransaksi.Size = New Size(727, 360)
        dgvDetailTransaksi.TabIndex = 18
        ' 
        ' btnDeleteTransakai
        ' 
        btnDeleteTransakai.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
        btnDeleteTransakai.FlatStyle = FlatStyle.Flat
        btnDeleteTransakai.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDeleteTransakai.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDeleteTransakai.Location = New Point(605, 450)
        btnDeleteTransakai.Margin = New Padding(2)
        btnDeleteTransakai.Name = "btnDeleteTransakai"
        btnDeleteTransakai.Size = New Size(144, 36)
        btnDeleteTransakai.TabIndex = 19
        btnDeleteTransakai.Text = " Delete"
        btnDeleteTransakai.UseVisualStyleBackColor = False
        ' 
        ' FormDetailTransaksi
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1231, 565)
        Controls.Add(btnDeleteTransakai)
        Controls.Add(dgvDetailTransaksi)
        Controls.Add(btnUpdateTransaksi)
        Controls.Add(btnSimpanPeminjaman)
        Controls.Add(dtpTanggalPengembalian)
        Controls.Add(lblTanggalPengembalian)
        Controls.Add(dtpTanggalPeminjaman)
        Controls.Add(lblTanggalPeminjam)
        Controls.Add(cmbPilihBuku)
        Controls.Add(lblPilihBuku)
        Controls.Add(cmbNamaPeminjam)
        Controls.Add(lblNamaPeminjam)
        Controls.Add(txtIDPeminjaman)
        Controls.Add(lblIDPeminjaman)
        Controls.Add(lblJudulTransaksi)
        Controls.Add(PanelSidebar)
        Margin = New Padding(2)
        Name = "FormDetailTransaksi"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Detail Transaksi"
        PanelSidebar.ResumeLayout(False)
        PanelSidebar.PerformLayout()
        CType(dgvDetailTransaksi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents btnDetailTransaksi As Button
    Friend WithEvents btnDataPeminjam As Button
    Friend WithEvents btnDataBuku As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents lblLibrarySystem As Label
    Friend WithEvents lblJudulTransaksi As Label
    Friend WithEvents lblInfoPeminjaman As Label
    Friend WithEvents lblIDPeminjaman As Label
    Friend WithEvents txtIDPeminjaman As TextBox
    Friend WithEvents lblNamaPeminjam As Label
    Friend WithEvents cmbNamaPeminjam As ComboBox
    Friend WithEvents lblPilihBuku As Label
    Friend WithEvents cmbPilihBuku As ComboBox
    Friend WithEvents lblTanggalPeminjam As Label
    Friend WithEvents dtpTanggalPeminjaman As DateTimePicker
    Friend WithEvents lblTanggalPengembalian As Label
    Friend WithEvents dtpTanggalPengembalian As DateTimePicker
    Friend WithEvents btnSimpanPeminjaman As Button
    Friend WithEvents btnUpdateTransaksi As Button
    Friend WithEvents dgvDetailTransaksi As DataGridView
    Friend WithEvents btnDeleteTransakai As Button
End Class
