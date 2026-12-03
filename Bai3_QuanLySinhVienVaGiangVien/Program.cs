using Bai3_QuanLySinhVienVaGiangVien;

namespace Lab01_03
{
    internal class Program
    {
        static List<Person> danhSach = new List<Person>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            bool tiepTuc = true;
            while (tiepTuc)
            {
                Console.WriteLine("\n===== QUẢN LÝ NHÂN SỰ TRƯỜNG HỌC (LAB01-03) =====");
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Thêm giáo viên");
                Console.WriteLine("3. Xuất danh sách sinh viên");
                Console.WriteLine("4. Xuất danh sách giáo viên");
                Console.WriteLine("5. Số lượng sinh viên và giáo viên");
                Console.WriteLine("6. Danh sách sinh viên thuộc khoa CNTT");
                Console.WriteLine("7. Danh sách giáo viên có chuyên môn chứa \"Lập trình\"");
                Console.WriteLine("8. Sinh viên điểm TB cao nhất thuộc khoa CNTT");
                Console.WriteLine("9. Thống kê sinh viên theo xếp loại");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng: ");

                string? chon = Console.ReadLine()?.Trim();
                switch (chon)
                {
                    case "1": ThemSinhVien(); break;
                    case "2": ThemGiaoVien(); break;
                    case "3": XuatDanhSachSV(); break;
                    case "4": XuatDanhSachGV(); break;
                    case "5": ThongKeSoLuong(); break;
                    case "6": LocSVKhoaCNTT(); break;
                    case "7": LocGVChuyenMonLapTrinh(); break;
                    case "8": SVMaxDiemCNTT(); break;
                    case "9": ThongKeTheoXepLoai(); break;
                    case "0": tiepTuc = false; break;
                    default: Console.WriteLine("=> Lựa chọn không hợp lệ!"); break;
                }

                if (tiepTuc)
                {
                    Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
                    Console.ReadKey();
                }
            }
        }

        // Chức năng 1: Thêm sinh viên
        static void ThemSinhVien()
        {
            Console.WriteLine("\n--- THÊM SINH VIÊN ---");
            var danhSachSV = danhSach.OfType<Student>();

            string maSo;
            while (true)
            {
                Console.Write("Mã số: ");
                maSo = (Console.ReadLine() ?? "").Trim();
                if (string.IsNullOrEmpty(maSo))
                {
                    Console.WriteLine("=> Mã số không được để trống!");
                    continue;
                }
                if (danhSachSV.Any(sv => sv.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("=> Mã số sinh viên đã tồn tại, vui lòng nhập mã khác!");
                    continue;
                }
                break;
            }

            Console.Write("Họ tên: ");
            string hoTen = (Console.ReadLine() ?? "").Trim();

            Console.Write("Khoa: ");
            string khoa = (Console.ReadLine() ?? "").Trim();

            double diemTB = NhapSoThuc("Điểm trung bình (0 - 10): ", 0, 10);

            Console.Write("Số điện thoại (có thể bỏ trống): ");
            string? sdtInput = Console.ReadLine();
            string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput.Trim();

            danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
            Console.WriteLine("=> Thêm sinh viên thành công!");
        }

        // Chức năng 2: Thêm giáo viên
        static void ThemGiaoVien()
        {
            Console.WriteLine("\n--- THÊM GIÁO VIÊN ---");
            var danhSachGV = danhSach.OfType<Person>();

            string maSo;
            while (true)
            {
                Console.Write("Mã số: ");
                maSo = (Console.ReadLine() ?? "").Trim();
                if (string.IsNullOrEmpty(maSo))
                {
                    Console.WriteLine("=> Mã số không được để trống!");
                    continue;
                }
                if (danhSachGV.Any(gv => gv.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("=> Mã số giáo viên đã tồn tại, vui lòng nhập mã khác!");
                    continue;
                }
                break;
            }

            Console.Write("Họ tên: ");
            string hoTen = (Console.ReadLine() ?? "").Trim();

            Console.Write("Khoa: ");
            string khoa = (Console.ReadLine() ?? "").Trim();

            Console.Write("Chuyên môn: ");
            string chuyenMon = (Console.ReadLine() ?? "").Trim();

            danhSach.Add(new Person(maSo, hoTen, khoa, chuyenMon));
            Console.WriteLine("=> Thêm giáo viên thành công!");
        }

        // Chức năng 3: Xuất danh sách sinh viên
        static void XuatDanhSachSV()
        {
            Console.WriteLine("\n--- DANH SÁCH SINH VIÊN ---");
            var dsSV = danhSach.OfType<Student>().ToList();
            if (!dsSV.Any())
            {
                Console.WriteLine("(Chưa có sinh viên nào)");
                return;
            }

            foreach (var sv in dsSV)
            {
                Console.WriteLine(sv);
            }
        }

        // Chức năng 4: Xuất danh sách giáo viên//
        static void XuatDanhSachGV()
        {
            Console.WriteLine("\n--- DANH SÁCH GIÁO VIÊN ---");
            var dsGV = danhSach.OfType<Person>().ToList();
            if (!dsGV.Any())
            {
                Console.WriteLine("(Chưa có giáo viên nào)");
                return;
            }

            foreach (var gv in dsGV)
            {
                Console.WriteLine(gv);
            }
        }

        // Chức năng 5: Số lượng từng danh sách
        static void ThongKeSoLuong()
        {
            Console.WriteLine("\n--- SỐ LƯỢNG TỪNG DANH SÁCH ---");
            var danhSachSV = danhSach.OfType<Student>();
            var danhSachGV = danhSach.OfType<Person>();

            Console.WriteLine($"Số lượng sinh viên: {danhSachSV.Count()}");
            Console.WriteLine($"Số lượng giáo viên: {danhSachGV.Count()}");
        }

        // Chức năng 6: SV thuộc khoa CNTT
        static void LocSVKhoaCNTT()
        {
            Console.WriteLine("\n--- SINH VIÊN THUỘC KHOA CNTT ---");
            var ketQua = danhSach.OfType<Student>()
                .Where(x => x.Khoa == "CNTT")
                .ToList();

            if (!ketQua.Any())
            {
                Console.WriteLine("(Không có sinh viên nào thuộc khoa CNTT)");
                return;
            }

            foreach (var sv in ketQua)
            {
                Console.WriteLine(sv);
            }
        }

        // Chức năng 7: GV có chuyên môn chứa "Lập trình"
        static void LocGVChuyenMonLapTrinh()
        {
            Console.WriteLine("\n--- GIÁO VIÊN CÓ CHUYÊN MÔN CHỨA \"LẬP TRÌNH\" ---");
            var ketQua = danhSach.OfType<Person>()
                .Where(x => x.ChuyenMon.ToString().Contains("Lập trình", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!ketQua.Any())
            {
                Console.WriteLine("(Không tìm thấy giáo viên phù hợp)");
                return;
            }

            foreach (var gv in ketQua)
            {
                Console.WriteLine(gv);
            }
        }

        // Chức năng 8: SV điểm TB cao nhất, khoa CNTT
        static void SVMaxDiemCNTT()
        {
            Console.WriteLine("\n--- SINH VIÊN ĐIỂM TB CAO NHẤT KHOA CNTT ---");
            var svCaoNhat = danhSach.OfType<Student>()
                .Where(x => x.Khoa == "CNTT")
                .OrderByDescending(x => x.DiemTB)
                .FirstOrDefault();

            if (svCaoNhat == null)
            {
                Console.WriteLine("(Không có sinh viên khoa CNTT để xét)");
                return;
            }

            Console.WriteLine(svCaoNhat);
        }

        // Hàm phụ xếp loại học lực
        static string XepLoai(double diemTB)
        {
            if (diemTB >= 9.0) return "Xuất sắc";
            if (diemTB >= 8.0) return "Giỏi";
            if (diemTB >= 6.5) return "Khá";
            if (diemTB >= 5.0) return "Trung bình";
            return "Yếu";
        }

        // Chức năng 9: Thống kê theo xếp loại
        static void ThongKeTheoXepLoai()
        {
            Console.WriteLine("\n--- THỐNG KÊ SINH VIÊN THEO XẾP LOẠI ---");
            var dsSV = danhSach.OfType<Student>().ToList();
            if (!dsSV.Any())
            {
                Console.WriteLine("(Chưa có dữ liệu sinh viên)");
                return;
            }

            var thongKe = dsSV
                .GroupBy(x => XepLoai(x.DiemTB))
                .Select(g => new
                {
                    XepLoai = g.Key,
                    SoLuong = g.Count()
                });

            foreach (var nhom in thongKe)
            {
                Console.WriteLine($"{nhom.XepLoai,-15}: {nhom.SoLuong} sinh viên");
            }
        }

        // Hàm hỗ trợ nhập số thực trong khoảng [min, max]
        static double NhapSoThuc(string thongBao, double min, double max)
        {
            while (true)
            {
                Console.Write(thongBao);
                string? input = Console.ReadLine();
                if (double.TryParse(input, out double giaTri) && giaTri >= min && giaTri <= max)
                {
                    return giaTri;
                }
                Console.WriteLine($"=> Giá trị không hợp lệ! Vui lòng nhập số từ {min} đến {max}.");
            }
        }
    }
}