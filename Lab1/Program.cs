using Serilog;
using System;
using System.Collections.Generic;

namespace Lab1
{
    class Program
    {
        static void Main(string[] args)
        {
            string templ = "{Timestamp:HH:mm:ss} | [{Level:u3}] | {Message:lj}{NewLine}{Exception}";

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(outputTemplate: templ)
                .WriteTo.File("logs/log.txt", outputTemplate: templ)
                .CreateLogger();

            Log.Information("старт");

            while (true)
            {
                Console.WriteLine("\nВведите стороны:");
                Console.Write("A: ");
                string a = Console.ReadLine();
                if (a == "exit") break;
                Console.Write("B: ");
                string b = Console.ReadLine();
                Console.Write("C: ");
                string c = Console.ReadLine();

                var r = TriangleMethod(a, b, c);

                Console.WriteLine($"Тип: {r.type}");
                Console.WriteLine($"Коорд: A({r.coords[0].x},{r.coords[0].y}) B({r.coords[1].x},{r.coords[1].y}) C({r.coords[2].x},{r.coords[2].y})");
            }

            Log.Information("стоп");
            Log.CloseAndFlush();
        }

        public static (string type, List<(int x, int y)> coords) TriangleMethod(string s1, string s2, string s3)
        {
            float a, b, c;

            if (!float.TryParse(s1, out a) || !float.TryParse(s2, out b) || !float.TryParse(s3, out c))
            {
                Log.Warning("не число: " + s1 + " " + s2 + " " + s3);
                return ("", new List<(int, int)> { (-2, -2), (-2, -2), (-2, -2) });
            }

            if (a <= 0 || b <= 0 || c <= 0)
            {
                Log.Warning("отрицательные: " + a + " " + b + " " + c);
                return ("не треугольник", new List<(int, int)> { (-1, -1), (-1, -1), (-1, -1) });
            }

            if (a + b <= c || a + c <= b || b + c <= a)
            {
                Log.Warning("не треугольник: " + a + " " + b + " " + c);
                return ("не треугольник", new List<(int, int)> { (-1, -1), (-1, -1), (-1, -1) });
            }

            string tip = "";
            if (a == b && b == c) tip = "равносторонний";
            else if (a == b || a == c || b == c) tip = "равнобедренный";
            else tip = "разносторонний";

            var coords = GetCoords(a, b, c);

            Log.Information("успех: " + a + " " + b + " " + c + " -> " + tip);
            return (tip, coords);
        }

        static List<(int x, int y)> GetCoords(float a, float b, float c)
        {
            float xc = (b * b + c * c - a * a) / (2 * c);
            float yc = (float)Math.Sqrt(b * b - xc * xc);

            float max = c;
            if (xc > max) max = xc;
            if (yc > max) max = yc;
            float scale = 80f / max;

            var res = new List<(int, int)>();
            res.Add((10, 90));
            res.Add((10 + (int)(c * scale), 90));
            res.Add((10 + (int)(xc * scale), 90 - (int)(yc * scale)));
            return res;
        }
    }
}