namespace Bai3_QuanLySinhVienVaGiangVien;

public class Student : Person
{
    public double DiemTB { get; set; }
    public string? SoDienThoai { get; set; }

    public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
        : base(GetMaSo(maSo), hoTen, khoa)
    {
        DiemTB = diemTB;
        SoDienThoai = soDienThoai;
    }

    private static string GetMaSo(string maSo)
    {
        return maSo;
    }

    public override string ToString()
    {
        string sdt = string.IsNullOrWhiteSpace(SoDienThoai) ? "Không có" : SoDienThoai;
        return $"[SV] Mã số: {MaSo} | Họ tên: {HoTen} | Khoa: {Khoa} | ĐTB: {DiemTB:0.00} | SĐT: {sdt}";
    }
}