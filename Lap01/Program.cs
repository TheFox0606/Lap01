Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Chuong trinh nhap 3 so");

int a = 0, b = 0, c = 0;


Console.WriteLine("Nhập số a");
a = int.Parse(Console.ReadLine());

Console.WriteLine("Nhập số b");
b = int.Parse(Console.ReadLine());

Console.WriteLine("Nhập số c");
c = int.Parse(Console.ReadLine());


// Cộng 3 số với nhau

int sum = a + b + c;
float av = sum / 3.0f;

int max = a;

//Console.WriteLine("tổng 3 số là: {0}, sum");
Console.WriteLine($"Tổng 3 số là: {sum}");

Console.WriteLine($"Trung bình 3 số là: {av}");


// format code: ctrl + k + d

if (b > max)
    max = b;
if (c > max)
    max = c;

Console.WriteLine($"Số lớn nhất là: {max}");