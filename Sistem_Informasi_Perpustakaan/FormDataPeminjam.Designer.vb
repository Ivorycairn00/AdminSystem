<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDataPeminjam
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
        lblJudulPeminjam = New Label()
        btnTmbhUpPeminjam = New Button()
        dgvDataPeminjam = New DataGridView()
        btnDeletePeminjam = New Button()
        PanelSidebar.SuspendLayout()
        CType(dgvDataPeminjam, ComponentModel.ISupportInitialize).BeginInit()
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
        PanelSidebar.TabIndex = 2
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
        btnDataPeminjam.BackColor = Color.FromArgb(CByte(243), CByte(198), CByte(216))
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
        ' lblJudulPeminjam
        ' 
        lblJudulPeminjam.AutoSize = True
        lblJudulPeminjam.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulPeminjam.ForeColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        lblJudulPeminjam.Location = New Point(224, 17)
        lblJudulPeminjam.Margin = New Padding(2, 0, 2, 0)
        lblJudulPeminjam.Name = "lblJudulPeminjam"
        lblJudulPeminjam.Size = New Size(271, 46)
        lblJudulPeminjam.TabIndex = 3
        lblJudulPeminjam.Text = "Data Peminjam "
        ' 
        ' btnTmbhUpPeminjam
        ' 
        btnTmbhUpPeminjam.BackColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnTmbhUpPeminjam.FlatStyle = FlatStyle.Flat
        btnTmbhUpPeminjam.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTmbhUpPeminjam.ForeColor = Color.White
        btnTmbhUpPeminjam.Location = New Point(745, 30)
        btnTmbhUpPeminjam.Margin = New Padding(2)
        btnTmbhUpPeminjam.Name = "btnTmbhUpPeminjam"
        btnTmbhUpPeminjam.Size = New Size(183, 32)
        btnTmbhUpPeminjam.TabIndex = 4
        btnTmbhUpPeminjam.Text = "Tambah/Update"
        btnTmbhUpPeminjam.UseVisualStyleBackColor = False
        ' 
        ' dgvDataPeminjam
        ' 
        dgvDataPeminjam.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvDataPeminjam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvDataPeminjam.ColumnHeadersHeight = 40
        dgvDataPeminjam.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvDataPeminjam.Location = New Point(224, 80)
        dgvDataPeminjam.Margin = New Padding(2)
        dgvDataPeminjam.Name = "dgvDataPeminjam"
        dgvDataPeminjam.RowHeadersWidth = 62
        dgvDataPeminjam.Size = New Size(704, 432)
        dgvDataPeminjam.TabIndex = 5
        ' 
        ' btnDeletePeminjam
        ' 
        btnDeletePeminjam.BackColor = Color.FromArgb(CByte(49), CByte(84), CByte(119))
        btnDeletePeminjam.FlatStyle = FlatStyle.Flat
        btnDeletePeminjam.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDeletePeminjam.ForeColor = Color.White
        btnDeletePeminjam.Location = New Point(541, 30)
        btnDeletePeminjam.Margin = New Padding(2)
        btnDeletePeminjam.Name = "btnDeletePeminjam"
        btnDeletePeminjam.Size = New Size(183, 32)
        btnDeletePeminjam.TabIndex = 6
        btnDeletePeminjam.Text = "Delete"
        btnDeletePeminjam.UseVisualStyleBackColor = False
        ' 
        ' FormDataPeminjam
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(255), CByte(249), CByte(251))
        ClientSize = New Size(942, 515)
        Controls.Add(btnDeletePeminjam)
        Controls.Add(dgvDataPeminjam)
        Controls.Add(btnTmbhUpPeminjam)
        Controls.Add(lblJudulPeminjam)
        Controls.Add(PanelSidebar)
        Margin = New Padding(2)
        Name = "FormDataPeminjam"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form Data Peminjam"
        PanelSidebar.ResumeLayout(False)
        PanelSidebar.PerformLayout()
        CType(dgvDataPeminjam, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents btnDetailTransaksi As Button
    Friend WithEvents btnDataPeminjam As Button
    Friend WithEvents btnDataBuku As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents lblLibrarySystem As Label
    Friend WithEvents lblJudulPeminjam As Label
    Friend WithEvents btnTmbhUpPeminjam As Button
    Friend WithEvents dgvDataPeminjam As DataGridView
    Friend WithEvents btnDeletePeminjam As Button
End Class
