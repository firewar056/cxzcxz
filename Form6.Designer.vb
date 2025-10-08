<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form6))
        dgv_Lop = New DataGridView()
        Label1 = New Label()
        Label2 = New Label()
        txt_MaLop = New TextBox()
        txt_TenLop = New TextBox()
        btnClear = New Button()
        btnEdit = New Button()
        btnAdd = New Button()
        btnDelete = New Button()
        cboSearchType = New ComboBox()
        txtSearch = New TextBox()
        btnShowAll = New Button()
        btnSearch = New Button()
        dgv_Join = New DataGridView()
        PictureBox1 = New PictureBox()
        Button1 = New Button()
        CType(dgv_Lop, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgv_Join, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgv_Lop
        ' 
        dgv_Lop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_Lop.Location = New Point(29, 24)
        dgv_Lop.Name = "dgv_Lop"
        dgv_Lop.Size = New Size(267, 164)
        dgv_Lop.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold Or FontStyle.Italic)
        Label1.Location = New Point(29, 219)
        Label1.Name = "Label1"
        Label1.Size = New Size(85, 17)
        Label1.TabIndex = 1
        Label1.Text = "Nhập Mã lớp"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold Or FontStyle.Italic)
        Label2.Location = New Point(29, 263)
        Label2.Name = "Label2"
        Label2.Size = New Size(89, 17)
        Label2.TabIndex = 2
        Label2.Text = "Nhập Tên lớp"
        ' 
        ' txt_MaLop
        ' 
        txt_MaLop.Font = New Font("Segoe UI", 9.75F)
        txt_MaLop.Location = New Point(126, 216)
        txt_MaLop.Name = "txt_MaLop"
        txt_MaLop.Size = New Size(170, 25)
        txt_MaLop.TabIndex = 3
        ' 
        ' txt_TenLop
        ' 
        txt_TenLop.Font = New Font("Segoe UI", 9.75F)
        txt_TenLop.Location = New Point(126, 258)
        txt_TenLop.Name = "txt_TenLop"
        txt_TenLop.Size = New Size(170, 25)
        txt_TenLop.TabIndex = 4
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.MistyRose
        btnClear.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnClear.Location = New Point(337, 256)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(95, 27)
        btnClear.TabIndex = 27
        btnClear.Text = "Làm mới"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.MistyRose
        btnEdit.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnEdit.Location = New Point(126, 339)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(76, 27)
        btnEdit.TabIndex = 26
        btnEdit.Text = "Sửa"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.MistyRose
        btnAdd.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnAdd.Location = New Point(126, 299)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(76, 27)
        btnAdd.TabIndex = 25
        btnAdd.Text = "Thêm"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.MistyRose
        btnDelete.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnDelete.Location = New Point(126, 379)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(76, 27)
        btnDelete.TabIndex = 28
        btnDelete.Text = "Xóa"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' cboSearchType
        ' 
        cboSearchType.FormattingEnabled = True
        cboSearchType.Location = New Point(584, 252)
        cboSearchType.Name = "cboSearchType"
        cboSearchType.Size = New Size(170, 23)
        cboSearchType.TabIndex = 29
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Segoe UI", 9.75F)
        txtSearch.Location = New Point(584, 221)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(170, 25)
        txtSearch.TabIndex = 30
        ' 
        ' btnShowAll
        ' 
        btnShowAll.BackColor = Color.MistyRose
        btnShowAll.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnShowAll.Location = New Point(337, 219)
        btnShowAll.Name = "btnShowAll"
        btnShowAll.Size = New Size(95, 27)
        btnShowAll.TabIndex = 32
        btnShowAll.Text = "Hiển Thị"
        btnShowAll.UseVisualStyleBackColor = False
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.MistyRose
        btnSearch.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnSearch.Location = New Point(483, 220)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(95, 27)
        btnSearch.TabIndex = 31
        btnSearch.Text = "Tìm Kiếm"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' dgv_Join
        ' 
        dgv_Join.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_Join.Location = New Point(337, 24)
        dgv_Join.Name = "dgv_Join"
        dgv_Join.Size = New Size(553, 164)
        dgv_Join.TabIndex = 33
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.Location = New Point(834, 386)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(33, 29)
        PictureBox1.TabIndex = 35
        PictureBox1.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.DeepSkyBlue
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        Button1.Location = New Point(818, 415)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 34
        Button1.Text = "Quay Về"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Form6
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Wheat
        ClientSize = New Size(905, 450)
        Controls.Add(PictureBox1)
        Controls.Add(Button1)
        Controls.Add(dgv_Join)
        Controls.Add(btnShowAll)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        Controls.Add(cboSearchType)
        Controls.Add(btnDelete)
        Controls.Add(btnClear)
        Controls.Add(btnEdit)
        Controls.Add(btnAdd)
        Controls.Add(txt_TenLop)
        Controls.Add(txt_MaLop)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(dgv_Lop)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form6"
        Text = "Quản Lý Lớp Học"
        CType(dgv_Lop, ComponentModel.ISupportInitialize).EndInit()
        CType(dgv_Join, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgv_Lop As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_MaLop As TextBox
    Friend WithEvents txt_TenLop As TextBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents cboSearchType As ComboBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnShowAll As Button
    Friend WithEvents btnSearch As Button
    Friend WithEvents dgv_Join As DataGridView
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button
End Class
