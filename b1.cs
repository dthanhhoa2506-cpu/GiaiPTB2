using System;

namespace GiaiPhuongTrinh
{
    // Lop giai phuong trinh bac 1: ax + b = 0
    class GiaiPTB1
    {
        protected double a, b;

        public GiaiPTB1(double a, double b)
        {
            this.a = a;
            this.b = b;
        }

        public virtual void Giai()
        {
            if (a == 0)
            {
                if (b == 0)
                    Console.WriteLine("Phuong trinh vo so nghiem.");
                else
                    Console.WriteLine("Phuong trinh vo nghiem.");
            }
            else
            {
                double x = -b / a;
                Console.WriteLine($"Phuong trinh co nghiem x = {x}");
            }
        }
    }

    // Lop giai phuong trinh bac 2: ax^2 + bx + c = 0
    class GiaiPTB2 : GiaiPTB1
    {
        private double c;

        public GiaiPTB2(double a, double b, double c) : base(a, b)
        {
            this.c = c;
        }

        public override void Giai()
        {
            if (a == 0)
            {
                Console.WriteLine("Day la phuong trinh bac nhat:");
                base.Giai(); // goi lai ham giai phuong trinh bac 1
            }
            else
            {
                double delta = b * b - 4 * a * c;

                if (delta < 0)
                    Console.WriteLine("Phuong trinh vo nghiem.");
                else if (delta == 0)
                {
                    double x = -b / (2 * a);
                    Console.WriteLine($"Phuong trinh co nghiem kep x1 = x2 = {x}");
                }
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    Console.WriteLine("Phuong trinh co 2 nghiem phan biet:");
                    Console.WriteLine($"x1 = {x1}");
                    Console.WriteLine($"x2 = {x2}");
                }
            }
        }
    }

    // Chuong trinh chinh
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== GIAI PHUONG TRINH BAC 2 ===");
            Console.Write("Nhap a = ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Nhap b = ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Nhap c = ");
            double c = double.Parse(Console.ReadLine());

            GiaiPTB2 pt = new GiaiPTB2(a, b, c);
            pt.Giai();

            Console.ReadKey();
        }
    }
}

