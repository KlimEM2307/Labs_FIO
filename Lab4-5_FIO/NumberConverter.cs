using System;

namespace ConverterLab
{
    public class NumberConverter
    {
        public static int Do(float x)
        {
            if (float.IsNaN(x) || float.IsInfinity(x))
            {
                throw new ArgumentException("Недопустимое значение: NaN или бесконечность");
            }

            if (x > 100)
            {
                return 1000;
            }

            if (x >= -10 && x <= 10)
            {
                throw new ArgumentException("Число попало в диапазон от -10 до 10");
            }

            int intPart = (int)x;

            if (x > 10 && x <= 100)
            {
                return intPart;
            }

            if (x >= -100 && x < -10)
            {
                return intPart - 5;
            }

            if (x < -100)
            {
                return -2000;
            }

            throw new ArgumentException("Необработанный случай");
        }
    }
}