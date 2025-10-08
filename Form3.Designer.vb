<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        txtMaSV = New TextBox()
        txtHoSV = New TextBox()
        txtDiaChi = New TextBox()
        txtTenSV = New TextBox()
        cboGioiTinh = New ComboBox()
        dtNgaySinh = New DateTimePicker()
        dgvSinhVien = New DataGridView()
        btnAdd = New Button()
        btnEdit = New Button()
        btnClear = New Button()
        cbMalop = New ComboBox()
        Button1 = New Button()
        PictureBox1 = New PictureBox()
        CType(dgvSinhVien, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtMaSV
        ' 
        txtMaSV.Font = New Font("Microsoft Sans Serif", 12F)
        txtMaSV.Location = New Point(601, 12)
        txtMaSV.Name = "txtMaSV"
        txtMaSV.Size = New Size(200, 26)
        txtMaSV.TabIndex = 0
        txtMaSV.Text = "Mã sinh viên"
        ' 
        ' txtHoSV
        ' 
        txtHoSV.Font = New Font("Microsoft Sans Serif", 12F)
        txtHoSV.Location = New Point(601, 54)
        txtHoSV.Name = "txtHoSV"
        txtHoSV.Size = New Size(200, 26)
        txtHoSV.TabIndex = 1
        txtHoSV.Text = "Họ sinh viên"
        ' 
        ' txtDiaChi
        ' 
        txtDiaChi.Font = New Font("Microsoft Sans Serif", 12F)
        txtDiaChi.Location = New Point(601, 145)
        txtDiaChi.Name = "txtDiaChi"
        txtDiaChi.Size = New Size(200, 26)
        txtDiaChi.TabIndex = 2
        txtDiaChi.Text = "Địa chỉ"
        ' 
        ' txtTenSV
        ' 
        txtTenSV.Font = New Font("Microsoft Sans Serif", 12F)
        txtTenSV.Location = New Point(601, 101)
        txtTenSV.Name = "txtTenSV"
        txtTenSV.Size = New Size(200, 26)
        txtTenSV.TabIndex = 3
        txtTenSV.Text = "Tên sinh viên"
        ' 
        ' cboGioiTinh
        ' 
        cboGioiTinh.Font = New Font("Microsoft Sans Serif", 12F)
        cboGioiTinh.FormattingEnabled = True
        cboGioiTinh.Location = New Point(601, 192)
        cboGioiTinh.Name = "cboGioiTinh"
        cboGioiTinh.Size = New Size(200, 28)
        cboGioiTinh.TabIndex = 4
        cboGioiTinh.Text = "Giới tính"
        ' 
        ' dtNgaySinh
        ' 
        dtNgaySinh.Font = New Font("Microsoft Sans Serif", 11.25F)
        dtNgaySinh.Location = New Point(601, 232)
        dtNgaySinh.Name = "dtNgaySinh"
        dtNgaySinh.Size = New Size(200, 24)
        dtNgaySinh.TabIndex = 6
        ' 
        ' dgvSinhVien
        ' 
        dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSinhVien.Location = New Point(9, 12)
        dgvSinhVien.Name = "dgvSinhVien"
        dgvSinhVien.Size = New Size(586, 262)
        dgvSinhVien.TabIndex = 16
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.MistyRose
        btnAdd.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnAdd.Location = New Point(384, 296)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(109, 33)
        btnAdd.TabIndex = 7
        btnAdd.Text = "Thêm"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.MistyRose
        btnEdit.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnEdit.Location = New Point(256, 296)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(109, 33)
        btnEdit.TabIndex = 19
        btnEdit.Text = "Sửa"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.MistyRose
        btnClear.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnClear.Location = New Point(130, 296)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(109, 33)
        btnClear.TabIndex = 20
        btnClear.Text = "Xóa"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' cbMalop
        ' 
        cbMalop.Font = New Font("Microsoft Sans Serif", 12F)
        cbMalop.FormattingEnabled = True
        cbMalop.Location = New Point(601, 282)
        cbMalop.Name = "cbMalop"
        cbMalop.Size = New Size(200, 28)
        cbMalop.TabIndex = 21
        cbMalop.Text = "Mã Lớp"
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.DeepSkyBlue
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        Button1.Location = New Point(1, 344)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 22
        Button1.Text = "Quay Về"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.Location = New Point(14, 308)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(33, 36)
        PictureBox1.TabIndex = 23
        PictureBox1.TabStop = False
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Wheat
        ClientSize = New Size(804, 376)
        Controls.Add(PictureBox1)
        Controls.Add(Button1)
        Controls.Add(cbMalop)
        Controls.Add(btnClear)
        Controls.Add(btnEdit)
        Controls.Add(btnAdd)
        Controls.Add(dtNgaySinh)
        Controls.Add(cboGioiTinh)
        Controls.Add(txtTenSV)
        Controls.Add(txtDiaChi)
        Controls.Add(txtHoSV)
        Controls.Add(txtMaSV)
        Controls.Add(dgvSinhVien)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form3"
        Text = "Quản Lý Sinh Viên"
        CType(dgvSinhVien, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtMaSV As TextBox
    Friend WithEvents txtHoSV As TextBox
    Friend WithEvents txtDiaChi As TextBox
    Friend WithEvents txtTenSV As TextBox
    Friend WithEvents cboGioiTinh As ComboBox
    Friend WithEvents dtNgaySinh As DateTimePicker
    Friend WithEvents dgvSinhVien As DataGridView
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents cbMalop As ComboBox
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox1 As PictureBox
End Class
