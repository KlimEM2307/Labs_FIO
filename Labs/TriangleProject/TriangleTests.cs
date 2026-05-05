using Xunit;
using System.Collections.Generic;

namespace TriangleProject
{
    public class TriangleTests
    {
        [Fact]
        public void Тест_Равносторонний()
        {
            var результат = Triangle.Вычислить("5", "5", "5");
            Assert.Equal("равносторонний", результат.тип);
        }

        [Fact]
        public void Тест_РавностороннийСПлавающейТочкой()
        {
            var результат = Triangle.Вычислить("5.5", "5.5", "5.5");
            Assert.Equal("равносторонний", результат.тип);
        }

        [Fact]
        public void Тест_Равнобедренный_AB()
        {
            var результат = Triangle.Вычислить("5", "5", "3");
            Assert.Equal("равнобедренный", результат.тип);
        }

        [Fact]
        public void Тест_Равнобедренный_AC()
        {
            var результат = Triangle.Вычислить("5", "3", "5");
            Assert.Equal("равнобедренный", результат.тип);
        }

        [Fact]
        public void Тест_Равнобедренный_BC()
        {
            var результат = Triangle.Вычислить("3", "5", "5");
            Assert.Equal("равнобедренный", результат.тип);
        }

        [Fact]
        public void Тест_Разносторонний()
        {
            var результат = Triangle.Вычислить("3", "4", "5");
            Assert.Equal("разносторонний", результат.тип);
        }

        [Fact]
        public void Тест_НеТреугольник_Неравенство()
        {
            var результат = Triangle.Вычислить("1", "1", "10");
            Assert.Equal("не треугольник", результат.тип);
        }

        [Fact]
        public void Тест_НеТреугольник_СуммаРавнаСтороне()
        {
            var результат = Triangle.Вычислить("2", "3", "5");
            Assert.Equal("не треугольник", результат.тип);
        }

        [Fact]
        public void Тест_НеТреугольник_Ноль()
        {
            var результат = Triangle.Вычислить("0", "5", "5");
            Assert.Equal("не треугольник", результат.тип);
        }

        [Fact]
        public void Тест_НеТреугольник_Отрицательное()
        {
            var результат = Triangle.Вычислить("-3", "4", "5");
            Assert.Equal("не треугольник", результат.тип);
        }

        [Fact]
        public void Тест_НеТреугольник_КоординатыМинусОдин()
        {
            var результат = Triangle.Вычислить("1", "1", "10");
            Assert.All(результат.координаты, к => Assert.Equal((-1, -1), к));
        }

        [Fact]
        public void Тест_НечисловыеДанные()
        {
            var результат = Triangle.Вычислить("абв", "5", "5");
            Assert.Equal("", результат.тип);
        }

        [Fact]
        public void Тест_НечисловыеДанные_КоординатыМинусДва()
        {
            var результат = Triangle.Вычислить("абв", "5", "5");
            Assert.All(результат.координаты, к => Assert.Equal((-2, -2), к));
        }

        [Fact]
        public void Тест_ПустыеСтроки()
        {
            var результат = Triangle.Вычислить("", "", "");
            Assert.Equal("", результат.тип);
        }

        [Fact]
        public void Тест_СмешанныеДанные()
        {
            var результат = Triangle.Вычислить("5", "хцй", "10");
            Assert.Equal("", результат.тип);
        }

        [Fact]
        public void Тест_КоординатыВПределахПоля()
        {
            var результат = Triangle.Вычислить("3", "4", "5");
            foreach (var к in результат.координаты)
            {
                Assert.InRange(к.x, 0, 100);
                Assert.InRange(к.y, 0, 100);
            }
        }

        [Fact]
        public void Тест_БольшиеЧисла()
        {
            var результат = Triangle.Вычислить("1000000", "1000000", "1000000");
            Assert.Equal("равносторонний", результат.тип);
        }

        [Fact]
        public void Тест_МаленькиеЧисла()
        {
            var результат = Triangle.Вычислить("0.001", "0.001", "0.001");
            Assert.Equal("равносторонний", результат.тип);
        }

        [Fact]
        public void Тест_Пробелы()
        {
            var результат = Triangle.Вычислить(" 5 ", " 5 ", " 5 ");
            Assert.Equal("равносторонний", результат.тип);
        }

        [Fact]
        public void Тест_ТочностьFloat()
        {
            var результат = Triangle.Вычислить("5.0001", "5", "5");
            Assert.Equal("равнобедренный", результат.тип);
        }
    }
}