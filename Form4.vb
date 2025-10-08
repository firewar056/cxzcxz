Imports Microsoft.Data.SqlClient

Public Class Form4
    Dim connStr As String = "Data Source=LAPTOP-QPEUM736\SQLEXPRESS;Initial Catalog=QL_SINHVIEN;Integrated Security=True;Trust Server Certificate=True"

    ' Khi load form -> khởi tạo combobox tìm kiếm
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboSearchType.Items.Add("Mã SV")
        cboSearchType.Items.Add("Tên SV")
        cboSearchType.Items.Add("Mã Lớp")
        cboSearchType.Items.Add("Mã Môn")
        cboSearchType.Items.Add("Tên Môn")
        cboSearchType.SelectedIndex = 0   ' mặc định chọn Mã SV

        ' Cho phép chỉnh sửa điểm trực tiếp trong DataGridView
        dgvSinhVien.EditMode = DataGridViewEditMode.EditOnEnter
        dgvSinhVien.AllowUserToAddRows = False

        LoadSinhVien("")   ' load tất cả khi vừa mở
    End Sub

    ' Hàm load dữ liệu sinh viên/môn học
    Private Sub LoadSinhVien(searchText As String, Optional searchType As String = "")
        Using conn As New SqlConnection(connStr)
            conn.Open()

            ' Truy vấn mặc định (hiện tất cả sinh viên + lớp + môn + điểm)
            Dim sql As String = "
                SELECT 
                    SV.MASV, 
                    SV.HOSV + ' ' + SV.TENSV AS HoTen,
                    SV.MALOP,
                    L.TENLOP,
                    MH.MAMH,
                    MH.TENMH,
                    KQ.DIEM
                FROM SINHVIEN SV
                LEFT JOIN LOPHOC L ON SV.MALOP = L.MALOP
                LEFT JOIN KETQUA KQ ON SV.MASV = KQ.MASV
                LEFT JOIN MONHOC MH ON KQ.MAMH = MH.MAMH
                WHERE 1=1
            "

            ' Nếu có điều kiện tìm kiếm
            If searchText <> "" AndAlso searchType <> "" Then
                Select Case searchType
                    Case "Mã SV"
                        sql &= " AND SV.MASV LIKE @search"
                    Case "Tên SV"
                        sql &= " AND (SV.HOSV + ' ' + SV.TENSV) LIKE @search"
                    Case "Mã Lớp"
                        sql &= " AND SV.MALOP LIKE @search"
                    Case "Mã Môn"
                        sql &= " AND MH.MAMH LIKE @search"
                    Case "Tên Môn"
                        sql &= " AND MH.TENMH LIKE @search"
                End Select
            End If

            Using cmd As New SqlCommand(sql, conn)
                If searchText <> "" Then
                    cmd.Parameters.AddWithValue("@search", "%" & searchText & "%")
                End If

                Dim adapter As New SqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)

                dgvSinhVien.DataSource = table
            End Using
        End Using
    End Sub

    ' Nút tìm kiếm
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim searchText = txtSearch.Text.Trim
        Dim searchType = cboSearchType.SelectedItem.ToString
        LoadSinhVien(searchText, searchType)
    End Sub

    ' Nút lọc sinh viên có điểm dưới trung bình
    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        Using conn As New SqlConnection(connStr)
            conn.Open()

            Dim sql As String = "
                SELECT 
                    SV.MASV, 
                    SV.HOSV + ' ' + SV.TENSV AS HoTen,
                    SV.MALOP, 
                    L.TENLOP,
                    AVG(KQ.DIEM) AS DiemTrungBinh
                FROM SINHVIEN SV
                INNER JOIN LOPHOC L ON SV.MALOP = L.MALOP
                INNER JOIN KETQUA KQ ON SV.MASV = KQ.MASV
                GROUP BY SV.MASV, SV.HOSV, SV.TENSV, SV.MALOP, L.TENLOP
                HAVING AVG(KQ.DIEM) < 5
            "

            Using cmd As New SqlCommand(sql, conn)
                Dim adapter As New SqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)

                dgvSinhVien.DataSource = table
            End Using
        End Using
    End Sub

    ' Quay lại Form2
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f2 As New Form2()
        f2.Show()
        Me.Hide()
    End Sub

    ' 📌 Nút sửa điểm (cập nhật KETQUA từ DataGridView)
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Using conn As New SqlConnection(connStr)
            conn.Open()

            For Each row As DataGridViewRow In dgvSinhVien.Rows
                If Not row.IsNewRow Then
                    Dim masv As String = row.Cells("MASV").Value.ToString()
                    Dim mamh As String = row.Cells("MAMH").Value.ToString()
                    Dim diem As Decimal

                    ' Nếu điểm nhập hợp lệ
                    If Decimal.TryParse(row.Cells("DIEM").Value?.ToString(), diem) Then
                        ' Chỉ cho phép điểm từ 0 -> 10
                        If diem >= 0 AndAlso diem <= 10 Then
                            Dim sql As String = "UPDATE KETQUA SET DIEM = @DIEM WHERE MASV = @MASV AND MAMH = @MAMH"
                            Using cmd As New SqlCommand(sql, conn)
                                cmd.Parameters.AddWithValue("@DIEM", diem)
                                cmd.Parameters.AddWithValue("@MASV", masv)
                                cmd.Parameters.AddWithValue("@MAMH", mamh)
                                cmd.ExecuteNonQuery()
                            End Using
                        End If
                    End If
                End If
            Next
        End Using

        MessageBox.Show("Cập nhật điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Load lại dữ liệu sau khi sửa
        LoadSinhVien("")
    End Sub
End Class