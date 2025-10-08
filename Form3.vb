Imports Microsoft.Data.SqlClient
Imports System.Data

Public Class Form3
    Dim connStr As String = "Data Source=LAPTOP-QPEUM736\SQLEXPRESS;Initial Catalog=QL_SINHVIEN;Integrated Security=True;Trust Server Certificate=True"

    ' Load form
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSinhVien()   ' load danh sách sinh viên vào DataGridView
        LoadLopHoc()     ' load danh sách lớp vào combobox
        LoadGioiTinh()   ' load giới tính vào combobox
    End Sub

    '  Hàm load combobox Giới tính
    Private Sub LoadGioiTinh()
        cboGioiTinh.Items.Clear()
        cboGioiTinh.Items.Add("Nam")
        cboGioiTinh.Items.Add("Nữ")
        cboGioiTinh.SelectedIndex = 0
    End Sub

    ' Hàm load bảng SINHVIEN
    Private Sub LoadSinhVien()
        Using conn As New SqlConnection(connStr)
            Dim sql As String = "SELECT MASV, HOSV, TENSV, DIACHI, GIOITINH, NGAYSINH, MALOP FROM SINHVIEN"
            Dim da As New SqlDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvSinhVien.DataSource = dt
        End Using
    End Sub

    ' Khi click chọn vào DataGridView → đưa dữ liệu vào textbox
    Private Sub dgvSinhVien_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSinhVien.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvSinhVien.Rows(e.RowIndex)

            txtMaSV.Text = row.Cells("MASV").Value.ToString()
            txtHoSV.Text = row.Cells("HOSV").Value.ToString()
            txtTenSV.Text = row.Cells("TENSV").Value.ToString()
            txtDiaChi.Text = row.Cells("DIACHI").Value.ToString()

            '  Gán giới tính từ DataGridView vào combobox
            If row.Cells("GIOITINH").Value IsNot DBNull.Value Then
                cboGioiTinh.Text = row.Cells("GIOITINH").Value.ToString()
            Else
                cboGioiTinh.SelectedIndex = 0
            End If

            ' Xử lý NULL cho NGAYSINH
            If row.Cells("NGAYSINH").Value IsNot DBNull.Value Then
                dtNgaySinh.Value = Convert.ToDateTime(row.Cells("NGAYSINH").Value)
            Else
                dtNgaySinh.Value = DateTime.Now
            End If

            cbMalop.SelectedValue = row.Cells("MALOP").Value.ToString()
        End If
    End Sub

    Private Function KiemTraMaLop(maLop As String) As Boolean
        Using conn As New SqlConnection(connStr)
            conn.Open()
            Dim sql As String = "SELECT COUNT(*) FROM LOPHOC WHERE MALOP = @MALOP"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MALOP", maLop)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function

    ' Nút Thêm
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Using conn As New SqlConnection(connStr)
            conn.Open()
            Dim sql As String = "INSERT INTO SINHVIEN (MASV, HOSV, TENSV, DIACHI, GIOITINH, NGAYSINH, MALOP) 
                                 VALUES (@MASV, @HOSV, @TENSV, @DIACHI, @GIOITINH, @NGAYSINH, @MALOP)"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MASV", txtMaSV.Text)
                cmd.Parameters.AddWithValue("@HOSV", txtHoSV.Text)
                cmd.Parameters.AddWithValue("@TENSV", txtTenSV.Text)
                cmd.Parameters.AddWithValue("@DIACHI", txtDiaChi.Text)
                cmd.Parameters.AddWithValue("@GIOITINH", cboGioiTinh.Text)
                cmd.Parameters.AddWithValue("@NGAYSINH", dtNgaySinh.Value)
                cmd.Parameters.AddWithValue("@MALOP", cbMalop.SelectedValue)
                cmd.ExecuteNonQuery()
            End Using
        End Using
        MessageBox.Show("Thêm sinh viên thành công!")
        LoadSinhVien()
        If Not KiemTraMaLop(cbMalop.SelectedValue.ToString()) Then
            MessageBox.Show("Mã lớp này không tồn tại trong bảng LOPHOC!")
            Exit Sub
        End If
    End Sub

    ' Nút Sửa
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Using conn As New SqlConnection(connStr)
            conn.Open()
            Dim sql As String = "UPDATE SINHVIEN 
                                 SET HOSV=@HOSV, TENSV=@TENSV, DIACHI=@DIACHI, GIOITINH=@GIOITINH, NGAYSINH=@NGAYSINH, MALOP=@MALOP
                                 WHERE MASV=@MASV"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MASV", txtMaSV.Text)
                cmd.Parameters.AddWithValue("@HOSV", txtHoSV.Text)
                cmd.Parameters.AddWithValue("@TENSV", txtTenSV.Text)
                cmd.Parameters.AddWithValue("@DIACHI", txtDiaChi.Text)
                cmd.Parameters.AddWithValue("@GIOITINH", cboGioiTinh.Text)
                cmd.Parameters.AddWithValue("@NGAYSINH", dtNgaySinh.Value)
                cmd.Parameters.AddWithValue("@MALOP", cbMalop.SelectedValue)
                cmd.ExecuteNonQuery()
            End Using
        End Using
        MessageBox.Show("Cập nhật thành công!")
        LoadSinhVien()
    End Sub

    ' Nút Xóa
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        If dgvSinhVien.CurrentRow IsNot Nothing Then
            Dim maSV As String = dgvSinhVien.CurrentRow.Cells("MASV").Value.ToString()
            Using conn As New SqlConnection(connStr)
                conn.Open()
                ' Xóa bảng con trước (KETQUA)
                Dim sqlKetQua As String = "DELETE FROM KETQUA WHERE MASV=@MASV"
                Using cmd1 As New SqlCommand(sqlKetQua, conn)
                    cmd1.Parameters.AddWithValue("@MASV", maSV)
                    cmd1.ExecuteNonQuery()
                End Using
                ' Xóa sinh viên
                Dim sqlSV As String = "DELETE FROM SINHVIEN WHERE MASV=@MASV"
                Using cmd2 As New SqlCommand(sqlSV, conn)
                    cmd2.Parameters.AddWithValue("@MASV", maSV)
                    cmd2.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Đã xóa sinh viên có mã: " & maSV)
            LoadSinhVien()
        Else
            MessageBox.Show("Vui lòng chọn sinh viên để xóa!")
        End If
    End Sub

    Private Sub LoadLopHoc()
        Using conn As New SqlConnection(connStr)
            conn.Open()
            Dim sql As String = "SELECT MALOP, TENLOP FROM LOPHOC"
            Dim da As New SqlDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            cbMalop.DataSource = dt
            cbMalop.DisplayMember = "TENLOP"   ' Hiển thị tên lớp
            cbMalop.ValueMember = "MALOP"     ' Giá trị thực sự là mã lớp
        End Using
    End Sub



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f2 As New Form2()
        f2.Show()
        Me.Hide()
    End Sub

    Private Sub cbMalop_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbMalop.SelectedIndexChanged

    End Sub
End Class
