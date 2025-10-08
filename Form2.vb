Imports Microsoft.Data.SqlClient
Imports System.Data

Public Class Form2
    Dim connStr As String = ("Data Source=LAPTOP-QPEUM736\SQLEXPRESS;Initial Catalog=QL_SINHVIEN;Integrated Security=True;Trust Server Certificate=True")
    Dim conn As New SqlConnection(connStr)

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboBang.Items.Add("SINHVIEN")
        cboBang.Items.Add("MONHOC")
        cboBang.Items.Add("LOPHOC")
        cboBang.Items.Add("KETQUA")
    End Sub

    Private Sub LoadDataFromTable(tableName As String)
        Using conn As New SqlConnection(connStr)
            Try
                conn.Open()
                Dim query As String = $"SELECT * FROM [{tableName}]"
                Dim adapter As New SqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvSinhVien.DataSource = dt
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
            End Try
        End Using
    End Sub

    ' ====== HÀM TÌM KIẾM ======
    Private Sub SearchData()
        Dim searchText As String = txtSearch.Text.Trim()
        If String.IsNullOrEmpty(searchText) Then
            MessageBox.Show("Vui lòng nhập điều kiện tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedTable As String = cboBang.SelectedItem?.ToString()
        If String.IsNullOrEmpty(selectedTable) Then
            MessageBox.Show("Vui lòng chọn bảng dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim sql As String = ""

        Select Case selectedTable
            Case "SINHVIEN"
                sql = "SELECT MASV, HOSV, TENSV, GIOITINH, NGAYSINH, DIACHI, MALOP 
                       FROM SINHVIEN 
                       WHERE MASV LIKE @search OR HOSV LIKE @search OR TENSV LIKE @search"

            Case "LOPHOC"
                sql = "SELECT MALOP, TENLOP 
                       FROM LOPHOC 
                       WHERE MALOP LIKE @search OR TENLOP LIKE @search"

            Case "MONHOC"
                sql = "SELECT MAMH, TENMH, SOTINCHI 
                       FROM MONHOC 
                       WHERE MAMH LIKE @search OR TENMH LIKE @search"

            Case "KETQUA"
                sql = "SELECT MASV, MAMH, DIEM 
                       FROM KETQUA 
                       WHERE MASV LIKE @search OR MAMH LIKE @search"
        End Select

        Using conn As New SqlConnection(connStr)
            conn.Open()
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@search", "%" & searchText & "%")
                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvSinhVien.DataSource = dt
            End Using
        End Using
    End Sub

    ' Nút tìm kiếm
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        SearchData()
    End Sub

    ' ====== CÁC HÀM LOAD BAN ĐẦU ======
    Private Sub LoadLopHoc()
        Try
            conn.Open()
            Dim sql As String = "SELECT MALOP, TENLOP FROM LOPHOC"
            Dim da As New SqlDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvSinhVien.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub LoadMonHoc()
        Try
            conn.Open()
            Dim sql As String = "SELECT MAMH, TENMH, SOTINCHI FROM MONHOC"
            Dim da As New SqlDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvSinhVien.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub LoadKetQua()
        Try
            conn.Open()
            Dim sql As String = "SELECT MASV, MAMH, DIEM FROM KETQUA"
            Dim da As New SqlDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvSinhVien.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub LoadSinhVien()
        Try
            conn.Open()
            Dim sql As String = "SELECT MASV, HOSV, TENSV, GIOITINH, NGAYSINH, DIACHI, MALOP FROM SINHVIEN"
            Dim da As New SqlDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvSinhVien.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub cboBang_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboBang.SelectedIndexChanged
        Dim selectedTable As String = cboBang.SelectedItem.ToString()
        LoadDataFromTable(selectedTable)
    End Sub

    Private Sub dgvSinhVien_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSinhVien.CellContentClick
    End Sub

    Private Sub LoadData()
        Using conn As New SqlConnection(connStr)
            Dim da As New SqlDataAdapter("SELECT * FROM SINHVIEN", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvSinhVien.DataSource = dt
        End Using
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        If dgvSinhVien.CurrentRow Is Nothing Then
            MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedTable As String = cboBang.SelectedItem?.ToString()
        If String.IsNullOrEmpty(selectedTable) Then
            MessageBox.Show("Vui lòng chọn bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As New SqlConnection(connStr)
            conn.Open()
            Dim keyValue As String = ""

            Select Case selectedTable
                Case "SINHVIEN"
                    keyValue = dgvSinhVien.CurrentRow.Cells("MASV").Value.ToString()

                    ' Xóa dữ liệu liên quan trong KETQUA trước
                    Dim sqlKetQua As String = "DELETE FROM KETQUA WHERE MASV=@id"
                    Using cmd As New SqlCommand(sqlKetQua, conn)
                        cmd.Parameters.AddWithValue("@id", keyValue)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Xóa sinh viên
                    Dim sql As String = "DELETE FROM SINHVIEN WHERE MASV=@id"
                    Using cmd As New SqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", keyValue)
                        cmd.ExecuteNonQuery()
                    End Using

                Case "LOPHOC"
                    keyValue = dgvSinhVien.CurrentRow.Cells("MALOP").Value.ToString()
                    Dim sql As String = "DELETE FROM LOPHOC WHERE MALOP=@id"
                    Using cmd As New SqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", keyValue)
                        cmd.ExecuteNonQuery()
                    End Using

                Case "MONHOC"
                    keyValue = dgvSinhVien.CurrentRow.Cells("MAMH").Value.ToString()
                    Dim sql As String = "DELETE FROM MONHOC WHERE MAMH=@id"
                    Using cmd As New SqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", keyValue)
                        cmd.ExecuteNonQuery()
                    End Using

                Case "KETQUA"
                    Dim masv As String = dgvSinhVien.CurrentRow.Cells("MASV").Value.ToString()
                    Dim mamh As String = dgvSinhVien.CurrentRow.Cells("MAMH").Value.ToString()
                    Dim sql As String = "DELETE FROM KETQUA WHERE MASV=@masv AND MAMH=@mamh"
                    Using cmd As New SqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@masv", masv)
                        cmd.Parameters.AddWithValue("@mamh", mamh)
                        cmd.ExecuteNonQuery()
                    End Using
            End Select
        End Using

        MessageBox.Show("Đã xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadDataFromTable(selectedTable)
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvSinhVien.CurrentRow Is Nothing Then
            MessageBox.Show("Vui lòng chọn một dòng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedTable As String = cboBang.SelectedItem?.ToString()
        If String.IsNullOrEmpty(selectedTable) Then
            MessageBox.Show("Vui lòng chọn bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As New SqlConnection(connStr)
            conn.Open()

            Select Case selectedTable
                Case "SINHVIEN"
                    Dim masv As String = dgvSinhVien.CurrentRow.Cells("MASV").Value.ToString()
                    Dim hosv As String = dgvSinhVien.CurrentRow.Cells("HOSV").Value.ToString()
                    Dim tensv As String = dgvSinhVien.CurrentRow.Cells("TENSV").Value.ToString()
                    Dim gioitinh As String = dgvSinhVien.CurrentRow.Cells("GIOITINH").Value.ToString()
                    Dim ngaysinh As Date = Date.Parse(dgvSinhVien.CurrentRow.Cells("NGAYSINH").Value.ToString())
                    Dim diachi As String = dgvSinhVien.CurrentRow.Cells("DIACHI").Value.ToString()
                    Dim malop As String = dgvSinhVien.CurrentRow.Cells("MALOP").Value.ToString()

                    Dim sql As String = "UPDATE SINHVIEN 
                                     SET HOSV=@hosv, TENSV=@tensv, GIOITINH=@gt, NGAYSINH=@ns, DIACHI=@dc, MALOP=@malop 
                                     WHERE MASV=@masv"

                    Using cmd As New SqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@hosv", hosv)
                        cmd.Parameters.AddWithValue("@tensv", tensv)
                        cmd.Parameters.AddWithValue("@gt", gioitinh)
                        cmd.Parameters.AddWithValue("@ns", ngaysinh)
                        cmd.Parameters.AddWithValue("@dc", diachi)
                        cmd.Parameters.AddWithValue("@malop", malop)
                        cmd.Parameters.AddWithValue("@masv", masv)
                        cmd.ExecuteNonQuery()
                    End Using

                Case "LOPHOC"
                    Dim malop As String = dgvSinhVien.CurrentRow.Cells("MALOP").Value.ToString()
                    Dim tenlop As String = dgvSinhVien.CurrentRow.Cells("TENLOP").Value.ToString()
                    Dim sql As String = "UPDATE LOPHOC SET TENLOP=@tenlop WHERE MALOP=@malop"
                    Using cmd As New SqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@tenlop", tenlop)
                        cmd.Parameters.AddWithValue("@malop", malop)
                        cmd.ExecuteNonQuery()
                    End Using

                Case "MONHOC"
                    Dim mamh As String = dgvSinhVien.CurrentRow.Cells("MAMH").Value.ToString()
                    Dim tenmh As String = dgvSinhVien.CurrentRow.Cells("TENMH").Value.ToString()
                    Dim sotinchi As Integer = Integer.Parse(dgvSinhVien.CurrentRow.Cells("SOTINCHI").Value.ToString())
                    Dim sql As String = "UPDATE MONHOC SET TENMH=@tenmh, SOTINCHI=@stc WHERE MAMH=@mamh"
                    Using cmd As New SqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@tenmh", tenmh)
                        cmd.Parameters.AddWithValue("@stc", sotinchi)
                        cmd.Parameters.AddWithValue("@mamh", mamh)
                        cmd.ExecuteNonQuery()
                    End Using

                Case "KETQUA"
                    Dim masv As String = dgvSinhVien.CurrentRow.Cells("MASV").Value.ToString()
                    Dim mamh As String = dgvSinhVien.CurrentRow.Cells("MAMH").Value.ToString()
                    Dim diem As Double = Double.Parse(dgvSinhVien.CurrentRow.Cells("DIEM").Value.ToString())
                    Dim sql As String = "UPDATE KETQUA SET DIEM=@diem WHERE MASV=@masv AND MAMH=@mamh"
                    Using cmd As New SqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@diem", diem)
                        cmd.Parameters.AddWithValue("@masv", masv)
                        cmd.Parameters.AddWithValue("@mamh", mamh)
                        cmd.ExecuteNonQuery()
                    End Using
            End Select
        End Using

        MessageBox.Show("Đã cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadDataFromTable(selectedTable)
    End Sub



    Private Sub MenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MenuStrip1.ItemClicked

    End Sub

    Private Sub KếtQuảHọcTậpToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KếtQuảHọcTậpToolStripMenuItem.Click
        Dim f2 As New Form4()
        f2.Show()
        Me.Hide()
    End Sub

    Private Sub QuảnLýSinhViênToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuảnLýSinhViênToolStripMenuItem.Click
        Dim f2 As New Form3()
        f2.Show()
        Me.Hide()
    End Sub

    Private Sub MônHọcToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MônHọcToolStripMenuItem.Click
        Dim f2 As New Form5()
        f2.Show()
        Me.Hide()
    End Sub

    Private Sub LớpHọcToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LớpHọcToolStripMenuItem.Click
        Dim f2 As New Form6()
        f2.Show()
        Me.Hide()
    End Sub
End Class
