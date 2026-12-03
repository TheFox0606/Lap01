namespace Bai3_QuanLySinhVienVaGiangVien
{
    public class Person
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }
        public object ChuyenMon { get; internal set; }

        public Person(string maSo, string hoTen, string khoa, string chuyenMon)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
        }

        public Person(string maSo, string hoTen, string khoa)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
        }
    }
}
