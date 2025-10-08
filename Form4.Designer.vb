<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        SqlCommand1 = New Microsoft.Data.SqlClient.SqlCommand()
        dgvSinhVien = New DataGridView()
        SqlCommand2 = New Microsoft.Data.SqlClient.SqlCommand()
        txtSearch = New TextBox()
        cboSearchType = New ComboBox()
        btnSearch = New Button()
        btnFilter = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        Button1 = New Button()
        btnEdit = New Button()
        CType(dgvSinhVien, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' SqlCommand1
        ' 
        SqlCommand1.CommandTimeout = 30
        SqlCommand1.EnableOptimizedParameterBinding = False
        ' 
        ' dgvSinhVien
        ' 
        dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSinhVien.Location = New Point(12, 12)
        dgvSinhVien.Name = "dgvSinhVien"
        dgvSinhVien.Size = New Size(454, 224)
        dgvSinhVien.TabIndex = 0
        ' 
        ' SqlCommand2
        ' 
        SqlCommand2.CommandTimeout = 30
        SqlCommand2.EnableOptimizedParameterBinding = False
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Segoe UI", 11.25F)
        txtSearch.Location = New Point(494, 12)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(147, 27)
        txtSearch.TabIndex = 1
        ' 
        ' cboSearchType
        ' 
        cboSearchType.Font = New Font("Segoe UI", 11.25F)
        cboSearchType.FormattingEnabled = True
        cboSearchType.Location = New Point(494, 51)
        cboSearchType.Name = "cboSearchType"
        cboSearchType.Size = New Size(147, 28)
        cboSearchType.TabIndex = 2
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.MistyRose
        btnSearch.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btnSearch.ForeColor = Color.Black
        btnSearch.Location = New Point(518, 92)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(107, 28)
        btnSearch.TabIndex = 3
        btnSearch.Text = "Tìm Kiếm"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' btnFilter
        ' 
        btnFilter.BackColor = Color.MistyRose
        btnFilter.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btnFilter.ForeColor = Color.Black
        btnFilter.Location = New Point(78, 275)
        btnFilter.Name = "btnFilter"
        btnFilter.Size = New Size(116, 28)
        btnFilter.TabIndex = 4
        btnFilter.Text = "Lọc Điểm"
        btnFilter.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold Or FontStyle.Italic Or FontStyle.Underline, GraphicsUnit.Point, CByte(163))
        Label1.Location = New Point(12, 305)
        Label1.Name = "Label1"
        Label1.Size = New Size(271, 15)
        Label1.TabIndex = 5
        Label1.Text = "Lọc sinh viên có điểm dưới trung bình (GPA < 5.0)"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.Location = New Point(582, 266)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(33, 29)
        PictureBox1.TabIndex = 25
        PictureBox1.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.DeepSkyBlue
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        Button1.Location = New Point(569, 297)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 24
        Button1.Text = "Quay Về"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.MistyRose
        btnEdit.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnEdit.Location = New Point(518, 126)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(107, 27)
        btnEdit.TabIndex = 26
        btnEdit.Text = "Sửa Điểm"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Wheat
        ClientSize = New Size(656, 329)
        Controls.Add(btnEdit)
        Controls.Add(PictureBox1)
        Controls.Add(Button1)
        Controls.Add(Label1)
        Controls.Add(btnFilter)
        Controls.Add(btnSearch)
        Controls.Add(cboSearchType)
        Controls.Add(txtSearch)
        Controls.Add(dgvSinhVien)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form4"
        Text = "Quản Lý Điểm"
        CType(dgvSinhVien, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents SqlCommand1 As Microsoft.Data.SqlClient.SqlCommand
    Friend WithEvents dgvSinhVien As DataGridView
    Friend WithEvents SqlCommand2 As Microsoft.Data.SqlClient.SqlCommand
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents cboSearchType As ComboBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnFilter As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents btnEdit As Button
End Class
