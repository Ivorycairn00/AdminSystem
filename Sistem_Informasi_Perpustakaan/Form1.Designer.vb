<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PanelSidebar = New Panel()
        btnDetailTransaksi = New Button()
        btnDataPeminjam = New Button()
        btnDataBuku = New Button()
        btnDashboard = New Button()
        lblLibrarySystem = New Label()
        PanelUtama = New Panel()
        dgvAktivitas = New DataGridView()
        lblAktivitasTerbaru = New Label()
        PanelTotalTransaksi = New Panel()
        lblAngkaTransaksi = New Label()
        lblTotalTransaksi = New Label()
        PanelTotalPeminjam = New Panel()
        lblAngkaPeminjam = New Label()
        lblTotalPeminjam = New Label()
        PanelTotalBuku = New Panel()
        lblAngkaBuku = New Label()
        lblTotalBuku = New Label()
        lblJudulDashboard = New Label()
        PanelSidebar.SuspendLayout()
        PanelUtama.SuspendLayout()
        CType(dgvAktivitas, ComponentModel.ISupportInitialize).BeginInit()
        PanelTotalTransaksi.SuspendLayout()
        PanelTotalPeminjam.SuspendLayout()
        PanelTotalBuku.SuspendLayout()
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
        PanelSidebar.Size = New Size(200, 515)
        PanelSidebar.TabIndex = 0
        ' 
        ' btnDetailTransaksi
        ' 
        btnDetailTransaksi.BackColor = Color.White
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
        btnDashboard.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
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
        ' PanelUtama
        ' 
        PanelUtama.Controls.Add(dgvAktivitas)
        PanelUtama.Controls.Add(lblAktivitasTerbaru)
        PanelUtama.Controls.Add(PanelTotalTransaksi)
        PanelUtama.Controls.Add(PanelTotalPeminjam)
        PanelUtama.Controls.Add(PanelTotalBuku)
        PanelUtama.Controls.Add(lblJudulDashboard)
        PanelUtama.Dock = DockStyle.Fill
        PanelUtama.Location = New Point(200, 0)
        PanelUtama.Margin = New Padding(2)
        PanelUtama.Name = "PanelUtama"
        PanelUtama.Size = New Size(742, 515)
        PanelUtama.TabIndex = 5
        ' 
        ' dgvAktivitas
        ' 
        dgvAktivitas.AllowUserToAddRows = False
        dgvAktivitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAktivitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAktivitas.Location = New Point(31, 301)
        dgvAktivitas.Margin = New Padding(2)
        dgvAktivitas.Name = "dgvAktivitas"
        dgvAktivitas.ReadOnly = True
        dgvAktivitas.RowHeadersWidth = 62
        dgvAktivitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAktivitas.Size = New Size(680, 200)
        dgvAktivitas.TabIndex = 3
        ' 
        ' lblAktivitasTerbaru
        ' 
        lblAktivitasTerbaru.AutoSize = True
        lblAktivitasTerbaru.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAktivitasTerbaru.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblAktivitasTerbaru.Location = New Point(31, 245)
        lblAktivitasTerbaru.Margin = New Padding(2, 0, 2, 0)
        lblAktivitasTerbaru.Name = "lblAktivitasTerbaru"
        lblAktivitasTerbaru.Size = New Size(208, 32)
        lblAktivitasTerbaru.TabIndex = 2
        lblAktivitasTerbaru.Text = "Aktivitas Terbaru"
        ' 
        ' PanelTotalTransaksi
        ' 
        PanelTotalTransaksi.BackColor = Color.FromArgb(CByte(230), CByte(237), CByte(245))
        PanelTotalTransaksi.Controls.Add(lblAngkaTransaksi)
        PanelTotalTransaksi.Controls.Add(lblTotalTransaksi)
        PanelTotalTransaksi.Location = New Point(524, 108)
        PanelTotalTransaksi.Margin = New Padding(2)
        PanelTotalTransaksi.Name = "PanelTotalTransaksi"
        PanelTotalTransaksi.Size = New Size(200, 104)
        PanelTotalTransaksi.TabIndex = 2
        ' 
        ' lblAngkaTransaksi
        ' 
        lblAngkaTransaksi.AutoSize = True
        lblAngkaTransaksi.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAngkaTransaksi.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblAngkaTransaksi.Location = New Point(80, 38)
        lblAngkaTransaksi.Margin = New Padding(2, 0, 2, 0)
        lblAngkaTransaksi.Name = "lblAngkaTransaksi"
        lblAngkaTransaksi.Size = New Size(46, 54)
        lblAngkaTransaksi.TabIndex = 1
        lblAngkaTransaksi.Text = "0"
        ' 
        ' lblTotalTransaksi
        ' 
        lblTotalTransaksi.AutoSize = True
        lblTotalTransaksi.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalTransaksi.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblTotalTransaksi.Location = New Point(28, 13)
        lblTotalTransaksi.Margin = New Padding(2, 0, 2, 0)
        lblTotalTransaksi.Name = "lblTotalTransaksi"
        lblTotalTransaksi.Size = New Size(152, 28)
        lblTotalTransaksi.TabIndex = 0
        lblTotalTransaksi.Text = "Total Transaksi"
        ' 
        ' PanelTotalPeminjam
        ' 
        PanelTotalPeminjam.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
        PanelTotalPeminjam.Controls.Add(lblAngkaPeminjam)
        PanelTotalPeminjam.Controls.Add(lblTotalPeminjam)
        PanelTotalPeminjam.Location = New Point(286, 108)
        PanelTotalPeminjam.Margin = New Padding(2)
        PanelTotalPeminjam.Name = "PanelTotalPeminjam"
        PanelTotalPeminjam.Size = New Size(200, 104)
        PanelTotalPeminjam.TabIndex = 2
        ' 
        ' lblAngkaPeminjam
        ' 
        lblAngkaPeminjam.AutoSize = True
        lblAngkaPeminjam.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAngkaPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblAngkaPeminjam.Location = New Point(80, 38)
        lblAngkaPeminjam.Margin = New Padding(2, 0, 2, 0)
        lblAngkaPeminjam.Name = "lblAngkaPeminjam"
        lblAngkaPeminjam.Size = New Size(46, 54)
        lblAngkaPeminjam.TabIndex = 1
        lblAngkaPeminjam.Text = "0"
        ' 
        ' lblTotalPeminjam
        ' 
        lblTotalPeminjam.AutoSize = True
        lblTotalPeminjam.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblTotalPeminjam.Location = New Point(29, 13)
        lblTotalPeminjam.Margin = New Padding(2, 0, 2, 0)
        lblTotalPeminjam.Name = "lblTotalPeminjam"
        lblTotalPeminjam.Size = New Size(158, 28)
        lblTotalPeminjam.TabIndex = 0
        lblTotalPeminjam.Text = "Total Peminjam"
        ' 
        ' PanelTotalBuku
        ' 
        PanelTotalBuku.BackColor = Color.FromArgb(CByte(230), CByte(237), CByte(245))
        PanelTotalBuku.Controls.Add(lblAngkaBuku)
        PanelTotalBuku.Controls.Add(lblTotalBuku)
        PanelTotalBuku.Location = New Point(31, 108)
        PanelTotalBuku.Margin = New Padding(2)
        PanelTotalBuku.Name = "PanelTotalBuku"
        PanelTotalBuku.Size = New Size(200, 104)
        PanelTotalBuku.TabIndex = 1
        ' 
        ' lblAngkaBuku
        ' 
        lblAngkaBuku.AutoSize = True
        lblAngkaBuku.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAngkaBuku.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblAngkaBuku.Location = New Point(80, 38)
        lblAngkaBuku.Margin = New Padding(2, 0, 2, 0)
        lblAngkaBuku.Name = "lblAngkaBuku"
        lblAngkaBuku.Size = New Size(46, 54)
        lblAngkaBuku.TabIndex = 1
        lblAngkaBuku.Text = "0"
        ' 
        ' lblTotalBuku
        ' 
        lblTotalBuku.AutoSize = True
        lblTotalBuku.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalBuku.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblTotalBuku.Location = New Point(49, 13)
        lblTotalBuku.Margin = New Padding(2, 0, 2, 0)
        lblTotalBuku.Name = "lblTotalBuku"
        lblTotalBuku.Size = New Size(112, 28)
        lblTotalBuku.TabIndex = 0
        lblTotalBuku.Text = "Total buku"
        ' 
        ' lblJudulDashboard
        ' 
        lblJudulDashboard.AutoSize = True
        lblJudulDashboard.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulDashboard.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblJudulDashboard.Location = New Point(23, 32)
        lblJudulDashboard.Margin = New Padding(2, 0, 2, 0)
        lblJudulDashboard.Name = "lblJudulDashboard"
        lblJudulDashboard.Size = New Size(193, 46)
        lblJudulDashboard.TabIndex = 0
        lblJudulDashboard.Text = "Dashboard"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(249), CByte(251))
        ClientSize = New Size(942, 515)
        Controls.Add(PanelUtama)
        Controls.Add(PanelSidebar)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(2)
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dashboard - Library System"
        PanelSidebar.ResumeLayout(False)
        PanelSidebar.PerformLayout()
        PanelUtama.ResumeLayout(False)
        PanelUtama.PerformLayout()
        CType(dgvAktivitas, ComponentModel.ISupportInitialize).EndInit()
        PanelTotalTransaksi.ResumeLayout(False)
        PanelTotalTransaksi.PerformLayout()
        PanelTotalPeminjam.ResumeLayout(False)
        PanelTotalPeminjam.PerformLayout()
        PanelTotalBuku.ResumeLayout(False)
        PanelTotalBuku.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents lblLibrarySystem As Label
    Friend WithEvents btnDataPeminjam As Button
    Friend WithEvents btnDataBuku As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnDetailTransaksi As Button
    Friend WithEvents PanelUtama As Panel
    Friend WithEvents PanelTotalBuku As Panel
    Friend WithEvents lblTotalBuku As Label
    Friend WithEvents lblJudulDashboard As Label
    Friend WithEvents PanelTotalPeminjam As Panel
    Friend WithEvents lblAngkaPeminjam As Label
    Friend WithEvents lblTotalPeminjam As Label
    Friend WithEvents lblAngkaBuku As Label
    Friend WithEvents PanelTotalTransaksi As Panel
    Friend WithEvents lblAngkaTransaksi As Label
    Friend WithEvents lblTotalTransaksi As Label
    Friend WithEvents dgvAktivitas As DataGridView
    Friend WithEvents lblAktivitasTerbaru As Label

End Class
