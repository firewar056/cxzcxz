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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        txtUser = New TextBox()
        txtPass = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        btnLogin = New Button()
        btnDelete = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.MistyRose
        Label1.BorderStyle = BorderStyle.Fixed3D
        Label1.FlatStyle = FlatStyle.Flat
        Label1.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(163))
        Label1.Location = New Point(298, 82)
        Label1.Name = "Label1"
        Label1.Size = New Size(127, 32)
        Label1.TabIndex = 0
        Label1.Text = "Đăng Nhập"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.MintCream
        PictureBox1.BorderStyle = BorderStyle.FixedSingle
        PictureBox1.Location = New Point(174, 64)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(366, 235)
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' txtUser
        ' 
        txtUser.Font = New Font("Modern No. 20", 11.9999981F)
        txtUser.Location = New Point(321, 142)
        txtUser.Name = "txtUser"
        txtUser.Size = New Size(187, 25)
        txtUser.TabIndex = 2
        ' 
        ' txtPass
        ' 
        txtPass.Font = New Font("Modern No. 20", 11.9999981F)
        txtPass.Location = New Point(321, 184)
        txtPass.Name = "txtPass"
        txtPass.PasswordChar = "*"c
        txtPass.Size = New Size(187, 25)
        txtPass.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.MistyRose
        Label2.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label2.Location = New Point(194, 145)
        Label2.Name = "Label2"
        Label2.Size = New Size(116, 20)
        Label2.TabIndex = 4
        Label2.Text = "Tên đăng nhập."
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.MistyRose
        Label3.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label3.Location = New Point(229, 187)
        Label3.Name = "Label3"
        Label3.Size = New Size(79, 20)
        Label3.TabIndex = 5
        Label3.Text = "Mật khẩu."
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.MistyRose
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Modern No. 20", 8.999999F)
        btnLogin.Location = New Point(258, 249)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(89, 30)
        btnLogin.TabIndex = 6
        btnLogin.Text = "Đăng nhập"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.MistyRose
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.Font = New Font("Modern No. 20", 8.999999F)
        btnDelete.Location = New Point(371, 249)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(89, 30)
        btnDelete.TabIndex = 7
        btnDelete.Text = "Xóa"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Wheat
        ClientSize = New Size(716, 390)
        Controls.Add(btnDelete)
        Controls.Add(btnLogin)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtPass)
        Controls.Add(txtUser)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        Font = New Font("Modern No. 20", 8.999999F)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form1"
        Text = "Quản Lý Sinh Viên"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtUser As TextBox
    Friend WithEvents txtPass As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnDelete As Button

End Class
