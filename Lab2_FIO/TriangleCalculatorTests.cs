using NUnit.Framework;
using Serilog;
using System.Collections.Generic;

namespace Lab1.Tests
{
    [TestFixture]
    public class TriangleCalculatorTests
    {
        private TriangleCalculator _calculator;

        [SetUp]
        public void Setup()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File("logs/test_log.txt")
                .CreateLogger();

            _calculator = new TriangleCalculator();
        }

        [TearDown]
        public void Teardown()
        {
            Log.CloseAndFlush();
        }

        [Test]
        public void Test1_NullInput_ReturnsEmptyType()
        {
            var result = _calculator.TriangleMethod(null, "3", "4");
            Assert.That(result.Type, Is.EqualTo(""));
        }

        [Test]
        public void Test2_EmptyString_ReturnsEmptyType()
        {
            var result = _calculator.TriangleMethod("", "3", "4");
            Assert.That(result.Type, Is.EqualTo(""));
        }

        [Test]
        public void Test3_NonNumeric_ReturnsEmptyType()
        {
            var result = _calculator.TriangleMethod("abc", "3", "4");
            Assert.That(result.Type, Is.EqualTo(""));
        }


        [Test]
        public void Test5_NegativeSide_ReturnsNotTriangle()
        {
            var result = _calculator.TriangleMethod("-5", "3", "4");
            Assert.That(result.Type, Is.EqualTo("не треугольник"));
        }

        [Test]
        public void Test6_ZeroSide_ReturnsNotTriangle()
        {
            var result = _calculator.TriangleMethod("0", "3", "4");
            Assert.That(result.Type, Is.EqualTo("не треугольник"));
        }

        [Test]
        public void Test7_SumLessThanThird_ReturnsNotTriangle()
        {
            var result = _calculator.TriangleMethod("1", "1", "3");
            Assert.That(result.Type, Is.EqualTo("не треугольник"));
        }

        [Test]
        public void Test8_SumEqualThird_ReturnsNotTriangle()
        {
            var result = _calculator.TriangleMethod("1", "2", "3");
            Assert.That(result.Type, Is.EqualTo("не треугольник"));
        }

        [Test]
        public void Test9_Equilateral_ReturnsEquilateral()
        {
            var result = _calculator.TriangleMethod("7", "7", "7");
            Assert.That(result.Type, Is.EqualTo("равносторонний"));
        }

        [Test]
        public void Test10_EquilateralFloat_ReturnsEquilateral()
        {
            var result = _calculator.TriangleMethod("0.1", "0.1", "0.1");
            Assert.That(result.Type, Is.EqualTo("равносторонний"));
        }

        [Test]
        public void Test11_IsoscelesFirstTwoEqual_ReturnsIsosceles()
        {
            var result = _calculator.TriangleMethod("5", "5", "6");
            Assert.That(result.Type, Is.EqualTo("равнобедренный"));
        }

        [Test]
        public void Test12_IsoscelesLastTwoEqual_ReturnsIsosceles()
        {
            var result = _calculator.TriangleMethod("5", "6", "5");
            Assert.That(result.Type, Is.EqualTo("равнобедренный"));
        }

        [Test]
        public void Test13_IsoscelesFirstAndThirdEqual_ReturnsIsosceles()
        {
            var result = _calculator.TriangleMethod("6", "5", "5");
            Assert.That(result.Type, Is.EqualTo("равнобедренный"));
        }

        [Test]
        public void Test14_IsoscelesFloat_ReturnsIsosceles()
        {
            var result = _calculator.TriangleMethod("5.5", "5.5", "6.5");
            Assert.That(result.Type, Is.EqualTo("равнобедренный"));
        }

        [Test]
        public void Test15_Scalene_ReturnsScalene()
        {
            var result = _calculator.TriangleMethod("3", "4", "5");
            Assert.That(result.Type, Is.EqualTo("разносторонний"));
        }

        [Test]
        public void Test16_ScaleneFloat_ReturnsScalene()
        {
            var result = _calculator.TriangleMethod("3.5", "4.8", "6.1");
            Assert.That(result.Type, Is.EqualTo("разносторонний"));
        }

        [Test]
        public void Test17_VerySmallValues_WorksCorrectly()
        {
            var result = _calculator.TriangleMethod("0.0001", "0.0001", "0.0001");
            Assert.That(result.Type, Is.EqualTo("равносторонний"));
        }

        [Test]
        public void Test18_VeryLargeValues_WorksCorrectly()
        {
            var result = _calculator.TriangleMethod("1000000", "1000000", "1000000");
            Assert.That(result.Type, Is.EqualTo("равносторонний"));
        }

        [Test]
        public void Test19_CoordinatesCount_Returns3Vertices()
        {
            var result = _calculator.TriangleMethod("3", "4", "5");
            Assert.That(result.Coords.Count, Is.EqualTo(3));
        }

        [Test]
        public void Test20_CoordinatesWithinReasonableBounds()
        {
            var result = _calculator.TriangleMethod("3", "4", "5");
            foreach (var coord in result.Coords)
            {
                Assert.That(coord.x, Is.GreaterThanOrEqualTo(-200));
                Assert.That(coord.x, Is.LessThanOrEqualTo(200));
                Assert.That(coord.y, Is.GreaterThanOrEqualTo(-200));
                Assert.That(coord.y, Is.LessThanOrEqualTo(200));
            }
        }

        [Test]
        public void Test21_CoordinatesAreUnique()
        {
            var result = _calculator.TriangleMethod("3", "4", "5");
            var uniqueCoords = new HashSet<(int, int)>(result.Coords);
            Assert.That(uniqueCoords.Count, Is.EqualTo(3));
        }

        [Test]
        public void Test22_RightTriangle_ReturnsScalene()
        {
            var result = _calculator.TriangleMethod("3", "4", "5");
            Assert.That(result.Type, Is.EqualTo("разносторонний"));
        }

        [Test]
        public void Test23_VerySmallValidTriangle_WorksCorrectly()
        {
            var result = _calculator.TriangleMethod("0.0001", "0.0001", "0.00015");
            Assert.That(result.Type, Is.EqualTo("равнобедренный"));
        }


        [Test]
        public void Test25_DecimalWithDot_ParsesCorrectly()
        {
            var result = _calculator.TriangleMethod("3.14", "4.13", "5.12");
            Assert.That(result.Type, Is.EqualTo("разносторонний"));
        }

        [Test]
        public void Test26_MixedNegativeAndPositive_ReturnsNotTriangle()
        {
            var result = _calculator.TriangleMethod("-3", "4", "5");
            Assert.That(result.Type, Is.EqualTo("не треугольник"));
        }

        [Test]
        public void Test27_CoordinatesNotAllSame()
        {
            var result = _calculator.TriangleMethod("3", "4", "5");
            var first = result.Coords[0];
            bool allSame = true;
            foreach (var coord in result.Coords)
            {
                if (coord.x != first.x || coord.y != first.y)
                {
                    allSame = false;
                    break;
                }
            }
            Assert.That(allSame, Is.False);
        }

        [Test]
        public void Test28_LargeSidesWithinScale_WorksCorrectly()
        {
            var result = _calculator.TriangleMethod("100", "100", "150");
            Assert.That(result.Type, Is.EqualTo("равнобедренный"));
        }

        [Test]
        public void Test29_VeryLargeInvalidTriangle_ReturnsNotTriangle()
        {
            var result = _calculator.TriangleMethod("1000", "1", "1");
            Assert.That(result.Type, Is.EqualTo("не треугольник"));
        }
    }
}