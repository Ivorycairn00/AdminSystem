<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDataBukuvb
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
        lblJudulDataBuku = New Label()
        btnTambahBuku = New Button()
        dgvDataBuku = New DataGridView()
        btnHapusBuku = New Button()
        PanelSidebar.SuspendLayout()
        CType(dgvDataBuku, ComponentModel.ISupportInitialize).BeginInit()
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
        PanelSidebar.TabIndex = 1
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
        btnDataBuku.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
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
        ' lblJudulDataBuku
        ' 
        lblJudulDataBuku.AutoSize = True
        lblJudulDataBuku.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulDataBuku.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblJudulDataBuku.Location = New Point(224, 29)
        lblJudulDataBuku.Margin = New Padding(2, 0, 2, 0)
        lblJudulDataBuku.Name = "lblJudulDataBuku"
        lblJudulDataBuku.Size = New Size(186, 46)
        lblJudulDataBuku.TabIndex = 2
        lblJudulDataBuku.Text = "Data Buku"
        ' 
        ' btnTambahBuku
        ' 
        btnTambahBuku.BackColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnTambahBuku.FlatStyle = FlatStyle.Flat
        btnTambahBuku.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTambahBuku.ForeColor = Color.White
        btnTambahBuku.Location = New Point(712, 71)
        btnTambahBuku.Margin = New Padding(2)
        btnTambahBuku.Name = "btnTambahBuku"
        btnTambahBuku.Size = New Size(216, 34)
        btnTambahBuku.TabIndex = 3
        btnTambahBuku.Text = "Tambah/Update Buku" & vbCrLf & vbCrLf
        btnTambahBuku.UseVisualStyleBackColor = False
        ' 
        ' dgvDataBuku
        ' 
        dgvDataBuku.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvDataBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDataBuku.ColumnHeadersHeight = 40
        dgvDataBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvDataBuku.Location = New Point(224, 122)
        dgvDataBuku.Margin = New Padding(2)
        dgvDataBuku.Name = "dgvDataBuku"
        dgvDataBuku.RowHeadersWidth = 62
        dgvDataBuku.Size = New Size(704, 384)
        dgvDataBuku.TabIndex = 4
        ' 
        ' btnHapusBuku
        ' 
        btnHapusBuku.BackColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnHapusBuku.FlatStyle = FlatStyle.Flat
        btnHapusBuku.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnHapusBuku.ForeColor = Color.White
        btnHapusBuku.Location = New Point(476, 71)
        btnHapusBuku.Margin = New Padding(2)
        btnHapusBuku.Name = "btnHapusBuku"
        btnHapusBuku.Size = New Size(216, 34)
        btnHapusBuku.TabIndex = 5
        btnHapusBuku.Text = "Delete Buku"
        btnHapusBuku.UseVisualStyleBackColor = False
        ' 
        ' FormDataBukuvb
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(942, 515)
        Controls.Add(btnHapusBuku)
        Controls.Add(dgvDataBuku)
        Controls.Add(btnTambahBuku)
        Controls.Add(lblJudulDataBuku)
        Controls.Add(PanelSidebar)
        Margin = New Padding(2)
        Name = "FormDataBukuvb"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form Data Buku"
        PanelSidebar.ResumeLayout(False)
        PanelSidebar.PerformLayout()
        CType(dgvDataBuku, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents btnDetailTransaksi As Button
    Friend WithEvents btnDataPeminjam As Button
    Friend WithEvents btnDataBuku As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents lblLibrarySystem As Label
    Friend WithEvents lblJudulDataBuku As Label
    Friend WithEvents btnTambahBuku As Button
    Friend WithEvents dgvDataBuku As DataGridView
    Friend WithEvents btnHapusBuku As Button
End Class
