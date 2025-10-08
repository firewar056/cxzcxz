Imports Microsoft.Data.SqlClient
Imports System.Data

Public Class Form5
    Dim connStr As String = "Data Source=LAPTOP-QPEUM736\SQLEXPRESS;Initial Catalog=QL_SINHVIEN;Integrated Security=True;Trust Server Certificate=True"

    ' Load danh sách môn học vào combobox
    Private Sub LoadMonHoc()
        Using conn As New SqlConnection(connStr)
            Dim query As String = "SELECT MAMH, TENMH FROM MONHOC"
            Dim adapter As New SqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            ' Thêm lựa chọn "Tất cả"
            Dim row As DataRow = dt.NewRow()
            row("MAMH") = "ALL"
            row("TENMH") = "Tất cả môn học"
            dt.Rows.InsertAt(row, 0)

            cboSearch.DataSource = dt
            cboSearch.DisplayMember = "TENMH"   ' Hiển thị tên môn học
            cboSearch.ValueMember = "MAMH"     ' Giá trị thực là Mã môn học
        End Using
    End Sub

    ' Load danh sách sinh viên theo môn học
    Private Sub LoadSinhVienTheoMonHoc(maMH As String)
        Using conn As New SqlConnection(connStr)
            Dim query As String

            If maMH = "ALL" Then
                query =
                "SELECT SV.MASV, SV.TENSV, L.TENLOP, MH.TENMH, KQ.DIEM " &
                "FROM SINHVIEN SV " &
                "JOIN KETQUA KQ ON SV.MASV = KQ.MASV " &
                "JOIN MONHOC MH ON KQ.MAMH = MH.MAMH " &
                "JOIN LOPHOC L ON SV.MALOP = L.MALOP"
            Else
                query =
                "SELECT SV.MASV, SV.TENSV, L.TENLOP, MH.TENMH, KQ.DIEM " &
                "FROM SINHVIEN SV " &
                "JOIN KETQUA KQ ON SV.MASV = KQ.MASV " &
                "JOIN MONHOC MH ON KQ.MAMH = MH.MAMH " &
                "JOIN LOPHOC L ON SV.MALOP = L.MALOP " &
                "WHERE MH.MAMH = @MaMH"
            End If

            Dim cmd As New SqlCommand(query, conn)
            If maMH <> "ALL" Then
                cmd.Parameters.AddWithValue("@MaMH", maMH)
            End If

            Dim adapter As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            dgv_MH.DataSource = dt
        End Using
    End Sub

    ' Load toàn bộ bảng MONHOC
    Private Sub LoadData()
        Using conn As New SqlConnection(connStr)
            Dim query As String = "SELECT MAMH, TENMH, SOTINCHI FROM MONHOC"
            Dim adapter As New SqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgv_MH.DataSource = dt
        End Using
    End Sub

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        LoadMonHoc()
    End Sub

    ' Chọn dòng trong DataGridView -> hiển thị lên TextBox
    Private Sub Dgv_MH_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_MH.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgv_MH.Rows(e.RowIndex)
            txt_MaMH.Text = row.Cells("MAMH").Value.ToString()
            txt_TenMH.Text = row.Cells("TENMH").Value.ToString()
            txt_SoTC.Text = row.Cells("SOTINCHI").Value.ToString()
        End If
    End Sub

    ' Khi chọn combobox -> hiển thị SV theo môn
    Private Sub cboSearch_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSearch.SelectedIndexChanged
        If cboSearch.SelectedValue IsNot Nothing Then
            Dim maMH As String = cboSearch.SelectedValue.ToString()
            LoadSinhVienTheoMonHoc(maMH)
        End If
    End Sub

    ' Button Thêm môn học
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Using conn As New SqlConnection(connStr)
            Dim query As String = "INSERT INTO MONHOC (MAMH, TENMH, SOTINCHI) VALUES (@MaMH, @TenMH, @SoTC)"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@MaMH", txt_MaMH.Text)
            cmd.Parameters.AddWithValue("@TenMH", txt_TenMH.Text)
            cmd.Parameters.AddWithValue("@SoTC", Integer.Parse(txt_SoTC.Text))

            conn.Open()
            Try
                cmd.ExecuteNonQuery()
                MessageBox.Show("Thêm môn học thành công!")
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Using
        LoadData()
        LoadMonHoc()
    End Sub

    ' Button Sửa môn học
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Using conn As New SqlConnection(connStr)
            Dim query As String = "UPDATE MONHOC SET TENMH = @TenMH, SOTINCHI = @SoTC WHERE MAMH = @MaMH"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@MaMH", txt_MaMH.Text)
            cmd.Parameters.AddWithValue("@TenMH", txt_TenMH.Text)
            cmd.Parameters.AddWithValue("@SoTC", Integer.Parse(txt_SoTC.Text))

            conn.Open()
            Try
                Dim rows = cmd.ExecuteNonQuery()
                If rows > 0 Then
                    MessageBox.Show("Sửa thành công!")
                Else
                    MessageBox.Show("Không tìm thấy môn học để sửa.")
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Using
        LoadData()
        LoadMonHoc()
    End Sub

    ' Button Xóa môn học
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Using conn As New SqlConnection(connStr)
            Dim query As String = "DELETE FROM MONHOC WHERE MAMH = @MaMH"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@MaMH", txt_MaMH.Text)

            conn.Open()
            Try
                Dim rows = cmd.ExecuteNonQuery()
                If rows > 0 Then
                    MessageBox.Show("Xóa thành công!")
                Else
                    MessageBox.Show("Không tìm thấy môn học để xóa.")
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Using
        LoadData()
        LoadMonHoc()
    End Sub

    ' Nút quay về form2
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f2 As New Form2()
        f2.Show()
        Me.Hide()
    End Sub
End Class
