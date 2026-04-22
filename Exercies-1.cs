using System;

class Program
{
    static void Main(string[] args)
    {
        // Thiết lập mã hóa để hiển thị tiếng Việt có dấu trong Console
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("======= MENU BÀI TẬP C# =======");
            Console.WriteLine("1. Cộng hai số");
            Console.WriteLine("2. Hoán đổi giá trị 2 biến");
            Console.WriteLine("3. Nhân hai số thực (Float)");
            Console.WriteLine("4. Chuyển Feet sang Meter");
            Console.WriteLine("5. Chuyển đổi Celsius <-> Fahrenheit");
            Console.WriteLine("6. Kiểm tra kích thước kiểu dữ liệu");
            Console.WriteLine("7. In giá trị ASCII");
            Console.WriteLine("8. Tính diện tích hình tròn");
            Console.WriteLine("9. Tính diện tích hình vuông");
            Console.WriteLine("10. Chuyển đổi ngày sang Năm-Tuần-Ngày");
            Console.WriteLine("0. Thoát");
            Console.Write("\nChọn bài tập (0-10): ");

            string choice = Console.ReadLine();
            Console.WriteLine("-------------------------------");

            switch (choice)
            {
                case "1": SumTwoNumbers(); break;
                case "2": SwapVariables(); break;
                case "3": MultiplyFloats(); break;
                case "4": FeetToMeter(); break;
                case "5": TemperatureConverter(); break;
                case "6": SizeOfDataTypes(); break;
                case "7": PrintASCII(); break;
                case "8": AreaCircle(); break;
                case "9": AreaSquare(); break;
                case "10": ConvertDays(); break;
                case "0": return;
                default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
            }

            Console.WriteLine("\nNhấn phím bất kỳ để quay lại Menu...");
            Console.ReadKey();
        }
    }

    // 1. Add Two Numbers
    static void SumTwoNumbers()
    {
        Console.Write("Nhập số thứ nhất: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Nhập số thứ hai: ");
        double b = double.Parse(Console.ReadLine());
        Console.WriteLine($"Tổng: {a} + {b} = {a + b}");
    }

    // 2. Swap Values
    static void SwapVariables()
    {
        Console.Write("Nhập a: ");
        string a = Console.ReadLine();
        Console.Write("Nhập b: ");
        string b = Console.ReadLine();

        string temp = a;
        a = b;
        b = temp;

        Console.WriteLine($"Sau khi hoán đổi: a = {a}, b = {b}");
    }

    // 3. Multiply Floating Point Numbers
    static void MultiplyFloats()
    {
        Console.Write("Nhập số thực 1: ");
        float x = float.Parse(Console.ReadLine());
        Console.Write("Nhập số thực 2: ");
        float y = float.Parse(Console.ReadLine());
        Console.WriteLine($"Kết quả: {x} * {y} = {x * y}");
    }

    // 4. Feet to Meter
    static void FeetToMeter()
    {
        Console.Write("Nhập số Feet: ");
        double feet = double.Parse(Console.ReadLine());
        double meter = feet * 0.3048;
        Console.WriteLine($"{feet} feet = {meter} meters");
    }

    // 5. Celsius to Fahrenheit and vice versa
    static void TemperatureConverter()
    {
        Console.WriteLine("1. C sang F\n2. F sang C");
        int subChoice = int.Parse(Console.ReadLine());
        if (subChoice == 1)
        {
            Console.Write("Nhập độ C: ");
            double c = double.Parse(Console.ReadLine());
            double f = (c * 9 / 5) + 32;
            Console.WriteLine($"Kết quả: {f}°F");
        }
        else
        {
            Console.Write("Nhập độ F: ");
            double f = double.Parse(Console.ReadLine());
            double c = (f - 32) * 5 / 9;
            Console.WriteLine($"Kết quả: {c}°C");
        }
    }

    // 6. Size of Data Types
    static void SizeOfDataTypes()
    {
        Console.WriteLine($"Size of int: {sizeof(int)} bytes");
        Console.WriteLine($"Size of float: {sizeof(float)} bytes");
        Console.WriteLine($"Size of double: {sizeof(double)} bytes");
        Console.WriteLine($"Size of char: {sizeof(char)} bytes");
        Console.WriteLine($"Size of bool: {sizeof(bool)} byte");
    }

    // 7. Print ASCII Value
    static void PrintASCII()
    {
        Console.Write("Nhập một ký tự: ");
        char c = Console.ReadKey().KeyChar;
        int ascii = (int)c;
        Console.WriteLine($"\nMã ASCII của '{c}' là: {ascii}");
    }

    // 8. Area of Circle
    static void AreaCircle()
    {
        Console.Write("Nhập bán kính r: ");
        double r = double.Parse(Console.ReadLine());
        double area = Math.PI * r * r;
        Console.WriteLine($"Diện tích hình tròn: {area:F2}");
    }

    // 9. Area of Square
    static void AreaSquare()
    {
        Console.Write("Nhập cạnh hình vuông: ");
        double a = double.Parse(Console.ReadLine());
        Console.WriteLine($"Diện tích hình vuông: {a * a}");
    }

    // 10. Convert days to years, weeks and days
    static void ConvertDays()
    {
        Console.Write("Nhập số ngày: ");
        int totalDays = int.Parse(Console.ReadLine());

        int years = totalDays / 365;
        int weeks = (totalDays % 365) / 7;
        int days = (totalDays % 365) % 7;

        Console.WriteLine($"{totalDays} ngày = {years} năm, {weeks} tuần, {days} ngày");
    }
}