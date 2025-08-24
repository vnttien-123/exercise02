using System;
internal class exercise2
{
    static void Main(string[] args)
    {
        ex1();
        ex2();
        ex3();
    }
    //1.C-to-F, K
    static void ex1()
    {
        double cel, fah, kel;
        Console.Write("Enter Celsius: ");
        string? s = Console.ReadLine();
        while (!double.TryParse(s, out cel))
        {
            Console.WriteLine("Loi dinh dang. Vui long nhap lai. ");
            Console.Write("Enter Celsius: ");
            s = Console.ReadLine();
        }
        Console.WriteLine($"Celsius: {cel}");
        kel = cel + 273;
        fah = cel * 18 / 10 + 32;
        Console.WriteLine($"Kelvin= {kel}");
        Console.WriteLine($"Fahrenheit= {fah}");
    }
    //3. +-*/ mod
    static void ex3()
    {
        int a, b;
        Console.Write("Enter a: ");
        string? s1 = Console.ReadLine();
        while (!int.TryParse(s1, out a))
        {
            Console.WriteLine("Loi dinh dang. Vui long nhap lai. ");
            Console.Write("Enter a: ");
            s1 = Console.ReadLine();
        }
        Console.Write("Enter b: ");
        string? s2 = Console.ReadLine();
        while (!int.TryParse(s2, out b))
        {
            Console.WriteLine("Loi dinh dang. Vui long nhap lai. ");
            Console.Write("Enter b: ");
            s2 = Console.ReadLine();
        }
        Console.WriteLine($"{a} + {b} = {a + b}");
        Console.WriteLine($"{a} - {b} = {a - b}");
        Console.WriteLine($"{a} * {b} = {a * b}");
        Console.WriteLine($"{a} / {b} = {(float)a / b}");
        Console.WriteLine($"{a} mod {b} = {a % b}");
    }
    //2.Sphere surface, volume
    static void ex2()
    {
        float r;
        double s, v;
        Console.Write("Enter radius r: ");
        string? s1 = Console.ReadLine();
        while (!float.TryParse(s1, out r) || r < 0)
        {
            Console.WriteLine("Loi dinh dang. Vui long nhap lai. ");
            Console.Write("Enter radius r: ");
            s1 = Console.ReadLine();
        }
        s = 4 * Math.PI * Math.Pow(r, 2);
        v = 4.0 / 3.0 * Math.PI * Math.Pow(r, 3);
        Console.WriteLine($"Surface: {s}");
        Console.WriteLine($"Volume: {v}");
    }
}

