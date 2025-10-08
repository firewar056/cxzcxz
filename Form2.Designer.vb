<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        dgvSinhVien = New DataGridView()
        btnEdit = New Button()
        btnClear = New Button()
        btnFind = New Button()
        Label1 = New Label()
        txtSearch = New TextBox()
        PictureBox1 = New PictureBox()
        cboBang = New ComboBox()
        Label2 = New Label()
        MenuStrip1 = New MenuStrip()
        MenuToolStripMenuItem = New ToolStripMenuItem()
        LớpHọcToolStripMenuItem = New ToolStripMenuItem()
        MônHọcToolStripMenuItem = New ToolStripMenuItem()
        QuảnLýSinhViênToolStripMenuItem = New ToolStripMenuItem()
        KếtQuảHọcTậpToolStripMenuItem = New ToolStripMenuItem()
        CType(dgvSinhVien, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvSinhVien
        ' 
        dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSinhVien.Location = New Point(15, 82)
        dgvSinhVien.Name = "dgvSinhVien"
        dgvSinhVien.Size = New Size(596, 232)
        dgvSinhVien.TabIndex = 0
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.MistyRose
        btnEdit.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btnEdit.Location = New Point(638, 250)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(134, 27)
        btnEdit.TabIndex = 2
        btnEdit.Text = "Sửa Dữ Liệu"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.MistyRose
        btnClear.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btnClear.Location = New Point(638, 287)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(134, 27)
        btnClear.TabIndex = 3
        btnClear.Text = "Xóa Dữ Liệu"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnFind
        ' 
        btnFind.BackColor = Color.MistyRose
        btnFind.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btnFind.Location = New Point(537, 32)
        btnFind.Name = "btnFind"
        btnFind.Size = New Size(123, 27)
        btnFind.TabIndex = 4
        btnFind.Text = "Tìm kiếm ngay"
        btnFind.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.FlatStyle = FlatStyle.Popup
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        Label1.Location = New Point(22, 37)
        Label1.Name = "Label1"
        Label1.Size = New Size(85, 21)
        Label1.TabIndex = 6
        Label1.Text = "Tìm kiếm:"
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(104, 35)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(429, 23)
        txtSearch.TabIndex = 7
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Wheat
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.Location = New Point(663, 27)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(40, 37)
        PictureBox1.TabIndex = 8
        PictureBox1.TabStop = False
        ' 
        ' cboBang
        ' 
        cboBang.FormattingEnabled = True
        cboBang.Location = New Point(626, 106)
        cboBang.Name = "cboBang"
        cboBang.Size = New Size(171, 23)
        cboBang.TabIndex = 9
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.FlatStyle = FlatStyle.Popup
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        Label2.Location = New Point(617, 82)
        Label2.Name = "Label2"
        Label2.Size = New Size(188, 21)
        Label2.TabIndex = 10
        Label2.Text = "Chọn thông tin hiển thị"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackgroundImageLayout = ImageLayout.None
        MenuStrip1.Items.AddRange(New ToolStripItem() {MenuToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(814, 28)
        MenuStrip1.TabIndex = 11
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' MenuToolStripMenuItem
        ' 
        MenuToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {LớpHọcToolStripMenuItem, MônHọcToolStripMenuItem, QuảnLýSinhViênToolStripMenuItem, KếtQuảHọcTậpToolStripMenuItem})
        MenuToolStripMenuItem.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(163))
        MenuToolStripMenuItem.Name = "MenuToolStripMenuItem"
        MenuToolStripMenuItem.Size = New Size(60, 24)
        MenuToolStripMenuItem.Text = "Menu"
        ' 
        ' LớpHọcToolStripMenuItem
        ' 
        LớpHọcToolStripMenuItem.Name = "LớpHọcToolStripMenuItem"
        LớpHọcToolStripMenuItem.Size = New Size(199, 24)
        LớpHọcToolStripMenuItem.Text = "Quản Lý Lớp học"
        ' 
        ' MônHọcToolStripMenuItem
        ' 
        MônHọcToolStripMenuItem.Name = "MônHọcToolStripMenuItem"
        MônHọcToolStripMenuItem.Size = New Size(199, 24)
        MônHọcToolStripMenuItem.Text = "Quản Lý Môn học"
        ' 
        ' QuảnLýSinhViênToolStripMenuItem
        ' 
        QuảnLýSinhViênToolStripMenuItem.Name = "QuảnLýSinhViênToolStripMenuItem"
        QuảnLýSinhViênToolStripMenuItem.Size = New Size(199, 24)
        QuảnLýSinhViênToolStripMenuItem.Text = "Quản lý Sinh viên"
        ' 
        ' KếtQuảHọcTậpToolStripMenuItem
        ' 
        KếtQuảHọcTậpToolStripMenuItem.Name = "KếtQuảHọcTậpToolStripMenuItem"
        KếtQuảHọcTậpToolStripMenuItem.Size = New Size(199, 24)
        KếtQuảHọcTậpToolStripMenuItem.Text = "Quản Lý Điểm"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Wheat
        ClientSize = New Size(814, 366)
        Controls.Add(MenuStrip1)
        Controls.Add(Label2)
        Controls.Add(cboBang)
        Controls.Add(PictureBox1)
        Controls.Add(txtSearch)
        Controls.Add(Label1)
        Controls.Add(btnFind)
        Controls.Add(btnClear)
        Controls.Add(btnEdit)
        Controls.Add(dgvSinhVien)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MainMenuStrip = MenuStrip1
        Name = "Form2"
        Text = "Quản Lý Sinh Viên"
        CType(dgvSinhVien, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvSinhVien As DataGridView
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnFind As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents cboBang As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LớpHọcToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MônHọcToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents KếtQuảHọcTậpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QuảnLýSinhViênToolStripMenuItem As ToolStripMenuItem
End Class
