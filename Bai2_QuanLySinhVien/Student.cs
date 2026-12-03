namespace Bai2_QuanLySinhVien
    {
    public class Student
{
    public string MaSo { get; set; }
    public string HoTen { get; set; }
    public string Khoa { get; set; }
    public double DiemTB { get; set; }
    public string? SoDienThoai { get; set; }
    public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
    {
        MaSo = maSo;
        HoTen = hoTen;
        Khoa = khoa;
        DiemTB = diemTB;
        SoDienThoai = soDienThoai;
    }
    public override string ToString()
    {
        return $"Mã Số: {MaSo}, Họ Tên: {HoTen}, Khoa: {Khoa}, Điểm TB: {DiemTB}, Số Điện Thoại: {SoDienThoai}";
    }
}
}
