<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form5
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form5))
        dgv_MH = New DataGridView()
        txt_SoTC = New TextBox()
        txt_TenMH = New TextBox()
        txt_MaMH = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        btnClear = New Button()
        btnEdit = New Button()
        btnAdd = New Button()
        cboSearch = New ComboBox()
        PictureBox1 = New PictureBox()
        Button1 = New Button()
        Label4 = New Label()
        CType(dgv_MH, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgv_MH
        ' 
        dgv_MH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_MH.Location = New Point(11, 11)
        dgv_MH.Margin = New Padding(2)
        dgv_MH.Name = "dgv_MH"
        dgv_MH.RowHeadersWidth = 62
        dgv_MH.Size = New Size(505, 226)
        dgv_MH.TabIndex = 20
        ' 
        ' txt_SoTC
        ' 
        txt_SoTC.Font = New Font("Segoe UI", 11.25F)
        txt_SoTC.Location = New Point(151, 313)
        txt_SoTC.Margin = New Padding(2)
        txt_SoTC.Name = "txt_SoTC"
        txt_SoTC.Size = New Size(200, 27)
        txt_SoTC.TabIndex = 16
        ' 
        ' txt_TenMH
        ' 
        txt_TenMH.Font = New Font("Segoe UI", 11.25F)
        txt_TenMH.Location = New Point(151, 279)
        txt_TenMH.Margin = New Padding(2)
        txt_TenMH.Name = "txt_TenMH"
        txt_TenMH.Size = New Size(200, 27)
        txt_TenMH.TabIndex = 15
        ' 
        ' txt_MaMH
        ' 
        txt_MaMH.Font = New Font("Segoe UI", 11.25F)
        txt_MaMH.Location = New Point(151, 243)
        txt_MaMH.Margin = New Padding(2)
        txt_MaMH.Name = "txt_MaMH"
        txt_MaMH.Size = New Size(200, 27)
        txt_MaMH.TabIndex = 14
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold Or FontStyle.Italic)
        Label3.Location = New Point(65, 316)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(68, 17)
        Label3.TabIndex = 13
        Label3.Text = "Số tín chỉ:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold Or FontStyle.Italic)
        Label2.Location = New Point(65, 283)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(88, 17)
        Label2.TabIndex = 12
        Label2.Text = "Tên môn học:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold Or FontStyle.Italic)
        Label1.Location = New Point(65, 247)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(84, 17)
        Label1.TabIndex = 11
        Label1.Text = "Mã môn học:"
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.MistyRose
        btnClear.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnClear.Location = New Point(388, 324)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(62, 27)
        btnClear.TabIndex = 24
        btnClear.Text = "Xóa"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.MistyRose
        btnEdit.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnEdit.Location = New Point(388, 282)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(62, 27)
        btnEdit.TabIndex = 23
        btnEdit.Text = "Sửa"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.MistyRose
        btnAdd.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        btnAdd.Location = New Point(388, 242)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(62, 27)
        btnAdd.TabIndex = 22
        btnAdd.Text = "Thêm"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' cboSearch
        ' 
        cboSearch.Font = New Font("Segoe UI", 11.25F)
        cboSearch.FormattingEnabled = True
        cboSearch.Location = New Point(521, 35)
        cboSearch.Name = "cboSearch"
        cboSearch.Size = New Size(147, 28)
        cboSearch.TabIndex = 26
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.Location = New Point(588, 296)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(33, 29)
        PictureBox1.TabIndex = 28
        PictureBox1.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.DeepSkyBlue
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        Button1.Location = New Point(572, 325)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 27
        Button1.Text = "Quay Về"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.FlatStyle = FlatStyle.Popup
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        Label4.Location = New Point(527, 11)
        Label4.Name = "Label4"
        Label4.Size = New Size(141, 21)
        Label4.TabIndex = 29
        Label4.Text = "Tra Cứu Môn Học"
        ' 
        ' Form5
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Wheat
        ClientSize = New Size(681, 370)
        Controls.Add(Label4)
        Controls.Add(PictureBox1)
        Controls.Add(Button1)
        Controls.Add(cboSearch)
        Controls.Add(btnClear)
        Controls.Add(btnEdit)
        Controls.Add(btnAdd)
        Controls.Add(dgv_MH)
        Controls.Add(txt_SoTC)
        Controls.Add(txt_TenMH)
        Controls.Add(txt_MaMH)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form5"
        Text = "Quản Lý Môn Học"
        CType(dgv_MH, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents dgv_MH As DataGridView
    Friend WithEvents txt_SoTC As TextBox
    Friend WithEvents txt_TenMH As TextBox
    Friend WithEvents txt_MaMH As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents cboSearch As ComboBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label4 As Label
End Class
