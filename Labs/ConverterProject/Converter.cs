using System;

namespace ConverterProject
{
    public static class MyConverter
    {
        public static int Вычислить(float x)
        {
            if (x >= 100.7f)
                return 1000;

            if (x > 0 && x < 100.7f)
                return (int)x;

            if (x == 0)
                throw new ArgumentException("x не может быть равен 0");

            if (x >= -30.5f && x < 0)
                return (int)x - 5;

            if (x <= -30.4f)
                return -2000;

            return -2000;
        }
    }
}