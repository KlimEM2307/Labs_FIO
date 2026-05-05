using System;
using System.Collections.Generic;
using Serilog;

namespace TriangleProject
{
    public static class Triangle
    {
        public static (string тип, List<(int x, int y)> координаты) Вычислить(string сторона1, string сторона2, string сторона3)
        {
            if (!float.TryParse(сторона1, out float a) || !float.TryParse(сторона2, out float b) || !float.TryParse(сторона3, out float c))
            {
                Log.Warning("Нечисловые данные: {0} {1} {2}", сторона1, сторона2, сторона3);
                return ("", new List<(int, int)> { (-2, -2), (-2, -2), (-2, -2) });
            }

            if (a <= 0 || b <= 0 || c <= 0)
            {
                Log.Warning("Отрицательные или нулевые стороны: {0} {1} {2}", a, b, c);
                return ("не треугольник", new List<(int, int)> { (-1, -1), (-1, -1), (-1, -1) });
            }

            if (a + b <= c || a + c <= b || b + c <= a)
            {
                Log.Warning("Не треугольник: {0} {1} {2}", a, b, c);
                return ("не треугольник", new List<(int, int)> { (-1, -1), (-1, -1), (-1, -1) });
            }

            string тип;
            if (Math.Abs(a - b) < 0.001f && Math.Abs(b - c) < 0.001f)
                тип = "равносторонний";
            else if (Math.Abs(a - b) < 0.001f || Math.Abs(a - c) < 0.001f || Math.Abs(b - c) < 0.001f)
                тип = "равнобедренный";
            else
                тип = "разносторонний";

            var координаты = ПолучитьКоординаты(a, b, c);

            Log.Information("Успех: {0} {1} {2} -> {3}", a, b, c, тип);
            return (тип, координаты);
        }

        private static List<(int x, int y)> ПолучитьКоординаты(float a, float b, float c)
        {
            float xC = (b * b + c * c - a * a) / (2 * c);
            float yC = (float)Math.Sqrt(b * b - xC * xC);

            float максимальныйРазмер = Math.Max(c, Math.Max(xC, yC));
            float масштаб = 80f / максимальныйРазмер;

            int ax = 10, ay = 90;
            int bx = 10 + (int)(c * масштаб), by = 90;
            int cx = 10 + (int)(xC * масштаб), cy = 90 - (int)(yC * масштаб);

            return new List<(int, int)> { (ax, ay), (bx, by), (cx, cy) };
        }
    }
}