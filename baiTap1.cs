using System;

class Program
{
    static void Main()
    {
        Console.Write("Nhap so thu nhat a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Nhap so thu hai b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Nhap phep toan (+, -, *, /, %): ");
        char op = Console.ReadKey().KeyChar;
        Console.WriteLine();

        string result = "";

        switch (op)
        {
            case '+':
                result = (a + b).ToString("F2");
                break;
            case '-':
                result = (a - b).ToString("F2");
                break;
            case '*':
                result = (a * b).ToString("F2");
                break;
            case '/':
                if (b == 0)
                    result = "Loi: Khong the chia cho 0!";
                else
                    result = (a / b).ToString("F2");
                break;
            case '%':
                if (b == 0)
                    result = "Loi: Khong the chia cho 0!";
                else
                    result = (a % b).ToString("F2");
                break;
            default:
                result = "Loi: Phep toan khong hop le!";
                break;
        }

        Console.WriteLine($"Ket qua: {result}");
    }
}
