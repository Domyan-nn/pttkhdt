# Rà soát báo cáo nhom10_OOAD – kết quả

File đã sửa: `nhom10_OOAD_v2.docx` (bản gốc trong Downloads không bị thay đổi). Hình mới: thư mục `hinh_moi/`.

> Khi mở bằng Word, chọn **Yes** khi được hỏi cập nhật trường (hoặc Ctrl+A rồi F9) để Mục lục, Danh mục bảng và Danh mục hình có số trang đúng.

## A. Đã sửa theo nhận xét của giảng viên

| Nhận xét | Cách sửa |
|---|---|
| Sơ đồ RDM sai hình | Vẽ lại theo ký hiệu chân quạ: đường nối đi từ cột FK của bảng con tới PK của bảng cha, hai đầu có bản số (‖, o‖, o<, ‖<). Thêm Hình 78 là RDM tổng thể (21 bảng, 26 FK); Hình 79–82 là RDM từng nhóm. Sửa lỗi hình cũ: nhãn “N” và “1” của NguyenLieu–PhieuDieuChinhKho cùng nằm một đầu. |
| Lớp không có phương thức | 21 lớp đều có đủ ba ngăn. Phương thức lấy từ thông điệp mà «control» gửi tới «entity» trong 31 biểu đồ tuần tự, ví dụ tìmTheoTênĐăngNhập() thành timTheoTenDangNhap(). Phương thức static được gạch chân. |
| Thiếu mô tả lớp | Thêm mục 5.3.8 gồm 21 bảng đặc tả (Bảng 36–56): mô tả lớp, thuộc tính, chữ ký đầy đủ của phương thức và Use Case/BR nguồn. |
| Chưa rõ loại quan hệ | Mỗi đường nối dùng đúng ký hiệu UML: hợp thành (8), kết hợp hai chiều (5), kết hợp một chiều có tên vai trò (13), phụ thuộc «use» (4). Có chú giải trên hình. Bảng 34 có thêm cột loại quan hệ và bản số. Quy ước được ghi ở mục 5.1. |

## B. Lỗi và xung đột khác đã sửa trong văn bản

1. Hai mục Danh mục bảng và Danh mục hình dùng mã trường `TOC \t "Heading 1"`, nên khi cập nhật trường sẽ hiện danh sách chương. Đã đổi sang `TOC \c "bảng"` và `TOC \c "hình"`. Mục cũ “Hình 1 … (BRD)” không khớp chú thích nên cũng đã sửa.
2. Bảng 33 thiếu Use Case: NhanVien (UC08, UC16), ChamCong (UC08, UC13), BangLuong (UC06), trong khi các biểu đồ tuần tự có gọi tới những lớp này.
3. UC30: quan hệ NguyenLieu–TonKho là 1–1 nhưng khi thêm nguyên liệu không có bước tạo TonKho. Đã bổ sung vào đặc tả và lưu ý của biểu đồ tuần tự.
4. UC02/UC07: đặc tả có “ghi nhận thao tác” (BR13) nhưng không nêu NhatKyThaoTac. Đã thêm ghi chú.
5. UC18: BR12 tính doanh thu theo thời điểm thu, còn biểu đồ chỉ truy vấn DonHang. Đã thêm ghi chú lọc theo PhieuThanhToan.thoiDiemThu.
6. Bảng 79 (BR03, BR05) có UNIQUE có điều kiện cho CaLam và BangLuong, nhưng từ điển dữ liệu chưa ghi. Đã bổ sung.
7. BR13: CHECK chỉ giới hạn tập giá trị, không đảm bảo thứ tự chuyển trạng thái. Đã ghi rõ việc kiểm tra thứ tự nằm ở tầng nghiệp vụ.
8. Quy tắc khóa chính ghi “INT tự tăng” nhưng MaPhien là VARCHAR ngẫu nhiên. Đã ghi rõ ngoại lệ này. Quy tắc chuyển đổi cũng được bổ sung cho quan hệ hợp thành và phụ thuộc.
9. Lời nói đầu, Cấu trúc báo cáo, phần kết luận Chương V và các tham chiếu Bảng/Hình đã được cập nhật theo nội dung mới.

## C. Còn tồn tại – nhóm nên tự sửa (nằm trong ảnh)

1. **Hình 58 (UC18):** thêm lifeline :PhieuThanhToan để lọc theo thời điểm thu và :DongDonHang để đếm số món bán, cho khớp BR12.
2. **Hình 42, 47 (UC02, UC07):** thêm :NhatKyThaoTac với thông điệp ghiNhatKy() theo BR13.
3. **Hình 72 (UC30):** thêm thông điệp khởi tạo TonKho khi thêm nguyên liệu mới.
4. **Hình 64 (UC24A):** bước 1 của đặc tả có “Admin ghi nhận khoản cần đối soát từ chứng từ tạm”, nhưng biểu đồ không có thông điệp tạo KhoanDoiSoat cho nhánh này.
5. **Hình 65 (UC24B):** thông điệp “hiển thị tổng…” gửi tới tác nhân đang vẽ nét liền; nên dùng nét đứt (trả về/hiển thị). Khung ref ghi “UC24C Ghi nhận thanh toán và trừ kho”, khác tiêu đề mục “UC24C … Ghi nhận giao dịch”.
6. **Use Case:** Admin làm được mọi việc tại quầy của Nhân viên. Nên dùng tổng quát hóa tác nhân (Admin kế thừa Nhân viên) thay vì nối cả hai tác nhân vào cùng một UC.
7. **Trùng lặp:** NFR01–NFR04 được viết hai lần (Chương II mục 3.3 và Chương III mục 1.5) với câu chữ khác nhau.
8. **Đánh số tiêu đề không thống nhất:** Chương I–III dùng “1.”, “1.1.”, còn Chương IV–V dùng “4.1”, “5.1”.
9. **Thiếu dữ liệu kiểm toán (gợi ý, chưa sửa vì làm đổi RDM):** KhoanDoiSoat không lưu Admin đối soát; DonHang không lưu người và thời điểm hủy; ChamCong không lưu giờ gốc trước khi điều chỉnh.
