using System;
using System.Collections.Generic;
using System.Globalization;
using Serilog;

namespace Lab1
{
    public class TriangleResult
    {
        public string Type { get; set; } = "";
        public List<(int x, int y)> Coords { get; set; } = new List<(int, int)>();
    }

    public class TriangleCalculator
    {
        private const float Eps = 1e-6f;

        public TriangleResult TriangleMethod(string s1, string s2, string s3)
        {
            float a, b, c;

            if (!float.TryParse(s1, NumberStyles.Float, CultureInfo.InvariantCulture, out a) ||
                !float.TryParse(s2, NumberStyles.Float, CultureInfo.InvariantCulture, out b) ||
                !float.TryParse(s3, NumberStyles.Float, CultureInfo.InvariantCulture, out c))
            {
                Log.Warning("не число: " + (s1 ?? "null") + " " + (s2 ?? "null") + " " + (s3 ?? "null"));
                return new TriangleResult { Type = "", Coords = new List<(int, int)> { (-2, -2), (-2, -2), (-2, -2) } };
            }

            if (a <= 0 || b <= 0 || c <= 0)
            {
                Log.Warning("отрицательные или нулевые: " + a + " " + b + " " + c);
                return new TriangleResult { Type = "не треугольник", Coords = new List<(int, int)> { (-1, -1), (-1, -1), (-1, -1) } };
            }

            if (a + b <= c + Eps || a + c <= b + Eps || b + c <= a + Eps)
            {
                Log.Warning("не треугольник: " + a + " " + b + " " + c);
                return new TriangleResult { Type = "не треугольник", Coords = new List<(int, int)> { (-1, -1), (-1, -1), (-1, -1) } };
            }

            string tip = GetTriangleType(a, b, c);
            var coords = GetCoords(a, b, c);

            Log.Information("успех: " + a + " " + b + " " + c + " -> " + tip);
            return new TriangleResult { Type = tip, Coords = coords };
        }

        private string GetTriangleType(float a, float b, float c)
        {
            bool eqAB = Math.Abs(a - b) < Eps;
            bool eqBC = Math.Abs(b - c) < Eps;
            bool eqCA = Math.Abs(c - a) < Eps;

            if (eqAB && eqBC) return "равносторонний";
            if (eqAB || eqBC || eqCA) return "равнобедренный";
            return "разносторонний";
        }

        private List<(int x, int y)> GetCoords(float a, float b, float c)
        {
            float xc = (b * b + c * c - a * a) / (2 * c);
            float yc = (float)Math.Sqrt(Math.Abs(b * b - xc * xc));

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
            var calculator = new TriangleCalculator();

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

                var r = calculator.TriangleMethod(a, b, c);

                Console.WriteLine($"Тип: {r.Type}");
                if (r.Coords.Count >= 3)
                    Console.WriteLine($"Коорд: A({r.Coords[0].x},{r.Coords[0].y}) B({r.Coords[1].x},{r.Coords[1].y}) C({r.Coords[2].x},{r.Coords[2].y})");
            }

            Log.Information("стоп");
            Log.CloseAndFlush();
        }
    }
}