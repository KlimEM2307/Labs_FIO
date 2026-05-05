using System;
using Xunit;

namespace ConverterProject
{
    public class MyConverterTests
    {
        [Fact]
        public void Тест_100Точка7_Возвращает1000()
        {
            Assert.Equal(1000, MyConverter.Вычислить(100.7f));
        }

        [Fact]
        public void Тест_150_Возвращает1000()
        {
            Assert.Equal(1000, MyConverter.Вычислить(150f));
        }

        [Fact]
        public void Тест_ОгромноеЧисло_Возвращает1000()
        {
            Assert.Equal(1000, MyConverter.Вычислить(999999f));
        }

        [Fact]
        public void Тест_50_Возвращает50()
        {
            Assert.Equal(50, MyConverter.Вычислить(50f));
        }

        [Fact]
        public void Тест_50Точка3_Возвращает50()
        {
            Assert.Equal(50, MyConverter.Вычислить(50.3f));
        }

        [Fact]
        public void Тест_0Точка1_Возвращает0()
        {
            Assert.Equal(0, MyConverter.Вычислить(0.1f));
        }

        [Fact]
        public void Тест_100Точка6_Возвращает100()
        {
            Assert.Equal(100, MyConverter.Вычислить(100.6f));
        }

        [Fact]
        public void Тест_99Точка9_Возвращает99()
        {
            Assert.Equal(99, MyConverter.Вычислить(99.9f));
        }

        [Fact]
        public void Тест_1_Возвращает1()
        {
            Assert.Equal(1, MyConverter.Вычислить(1f));
        }

        [Fact]
        public void Тест_Ноль_ВыбрасываетИсключение()
        {
            Assert.Throws<ArgumentException>(() => MyConverter.Вычислить(0f));
        }

        [Fact]
        public void Тест_МинусНоль_ВыбрасываетИсключение()
        {
            Assert.Throws<ArgumentException>(() => MyConverter.Вычислить(-0f));
        }

        [Fact]
        public void Тест_Минус10_ВозвращаетМинус15()
        {
            Assert.Equal(-15, MyConverter.Вычислить(-10f));
        }

        [Fact]
        public void Тест_Минус10Точка2_ВозвращаетМинус15()
        {
            Assert.Equal(-15, MyConverter.Вычислить(-10.2f));
        }

        [Fact]
        public void Тест_Минус30Точка5_ВозвращаетМинус35()
        {
            Assert.Equal(-35, MyConverter.Вычислить(-30.5f));
        }

        [Fact]
        public void Тест_Минус0Точка1_ВозвращаетМинус5()
        {
            Assert.Equal(-5, MyConverter.Вычислить(-0.1f));
        }

        [Fact]
        public void Тест_Минус15Точка7_ВозвращаетМинус20()
        {
            Assert.Equal(-20, MyConverter.Вычислить(-15.7f));
        }

        [Fact]
        public void Тест_Минус30Точка4_ВозвращаетМинус2000()
        {
            Assert.Equal(-2000, MyConverter.Вычислить(-30.4f));
        }

        [Fact]
        public void Тест_Минус31_ВозвращаетМинус2000()
        {
            Assert.Equal(-2000, MyConverter.Вычислить(-31f));
        }

        [Fact]
        public void Тест_Минус1000_ВозвращаетМинус2000()
        {
            Assert.Equal(-2000, MyConverter.Вычислить(-1000f));
        }

        [Fact]
        public void Тест_Минус30Точка45_ВозвращаетМинус2000()
        {
            Assert.Equal(-2000, MyConverter.Вычислить(-30.45f));
        }

        [Fact]
        public void Тест_Минус30Точка5001_ВозвращаетМинус35()
        {
            Assert.Equal(-35, MyConverter.Вычислить(-30.5001f));
        }
    }
}