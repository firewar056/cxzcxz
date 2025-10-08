Imports Microsoft.Data.SqlClient
Imports System.Data

Public Class Form6
    Dim connStr As String = "Data Source=LAPTOP-QPEUM736\SQLEXPRESS;Initial Catalog=QL_SINHVIEN;Integrated Security=True;Trust Server Certificate=True"

    ' 📌 Load dữ liệu khi mở Form
    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadLopHoc()
        LoadJoin() ' Load dữ liệu JOIN khi mở form

        cboSearchType.Items.Add("Mã lớp")
        cboSearchType.Items.Add("Tên lớp")
        cboSearchType.SelectedIndex = 0
    End Sub

    ' 📌 Load bảng LOPHOC (CRUD chính)
    Private Sub LoadLopHoc()
        Using conn As New SqlConnection(connStr)
            Dim query As String = "SELECT * FROM LOPHOC"
            Dim adapter As New SqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgv_Lop.DataSource = dt
        End Using
    End Sub

    ' 📌 Load dữ liệu JOIN nhiều bảng (LOP, SINHVIEN, MONHOC, KETQUA)
    Private Sub LoadJoin(Optional searchCol As String = "", Optional keyword As String = "")
        Using conn As New SqlConnection(connStr)
            Dim query As String =
                "SELECT L.MALOP, L.TENLOP, SV.MASV, SV.TENSV, " &
                "M.MAMH, M.TENMH, M.SOTINCHI, KQ.DIEM " &
                "FROM LOPHOC L " &
                "INNER JOIN SINHVIEN SV ON L.MALOP = SV.MALOP " &
                "INNER JOIN KETQUA KQ ON SV.MASV = KQ.MASV " &
                "INNER JOIN MONHOC M ON KQ.MAMH = M.MAMH "

            If searchCol <> "" And keyword <> "" Then
                query &= "WHERE L." & searchCol & " LIKE @Search "
            End If

            Dim cmd As New SqlCommand(query, conn)
            If searchCol <> "" And keyword <> "" Then
                cmd.Parameters.AddWithValue("@Search", "%" & keyword & "%")
            End If

            Dim adapter As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgv_Join.DataSource = dt ' Hiển thị kết quả JOIN
        End Using
    End Sub

    ' 📌 Thêm lớp học
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Using conn As New SqlConnection(connStr)
            conn.Open()

            ' Kiểm tra trùng khóa chính
            Dim checkQuery As String = "SELECT COUNT(*) FROM LOPHOC WHERE MALOP = @MALOP"
            Using checkCmd As New SqlCommand(checkQuery, conn)
                checkCmd.Parameters.AddWithValue("@MALOP", txt_MaLop.Text)
                Dim exists As Integer = CInt(checkCmd.ExecuteScalar())

                If exists > 0 Then
                    MessageBox.Show("Mã lớp đã tồn tại, vui lòng nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            ' Nếu không trùng thì thêm mới
            Dim query As String = "INSERT INTO LOPHOC (MALOP, TENLOP) VALUES (@MALOP, @TENLOP)"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MALOP", txt_MaLop.Text)
                cmd.Parameters.AddWithValue("@TENLOP", txt_TenLop.Text)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Thêm lớp thành công!")
            LoadLopHoc()
            LoadJoin()
        End Using
    End Sub

    ' 📌 Sửa lớp học
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Using conn As New SqlConnection(connStr)
            Dim query As String = "UPDATE LOPHOC SET TENLOP=@TENLOP WHERE MALOP=@MALOP"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@MALOP", txt_MaLop.Text)
            cmd.Parameters.AddWithValue("@TENLOP", txt_TenLop.Text)
            conn.Open()
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Sửa lớp thành công!")
        LoadLopHoc()
        LoadJoin()
    End Sub

    ' 📌 Xóa lớp học
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Using conn As New SqlConnection(connStr)
            Dim query As String = "DELETE FROM LOPHOC WHERE MALOP=@MALOP"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@MALOP", txt_MaLop.Text)
            conn.Open()
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Xóa lớp thành công!")
        LoadLopHoc()
        LoadJoin()
    End Sub

    ' 📌 Làm mới form
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txt_MaLop.Clear()
        txt_TenLop.Clear()
        txtSearch.Clear()
        LoadLopHoc()
        LoadJoin()
    End Sub

    ' 📌 Tìm kiếm lớp học (chỉ lọc trong dgv_Join)
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim column As String = If(cboSearchType.Text = "Mã lớp", "MALOP", "TENLOP")
        LoadJoin(column, txtSearch.Text) ' 🔎 tìm kiếm luôn trong JOIN
    End Sub

    ' 📌 Hiển thị tất cả
    Private Sub btnShowAll_Click(sender As Object, e As EventArgs) Handles btnShowAll.Click
        LoadLopHoc()
        LoadJoin()
    End Sub

    ' 📌 Click vào dgv_Lop để lấy dữ liệu ra TextBox
    Private Sub dgv_Lop_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_Lop.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgv_Lop.Rows(e.RowIndex)
            txt_MaLop.Text = row.Cells("MALOP").Value.ToString()
            txt_TenLop.Text = row.Cells("TENLOP").Value.ToString()
        End If
    End Sub

    ' 📌 Nút quay về form 2
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f2 As New Form2()
        f2.Show()
        Me.Hide()
    End Sub

End Class
