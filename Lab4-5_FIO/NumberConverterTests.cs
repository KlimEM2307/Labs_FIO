using NUnit.Framework;
using System;

namespace ConverterLab.Tests
{
    [TestFixture]
    public class NumberConverterTests
    {
        [Test]
        public void Test1_ValueGreaterThan100_Returns1000()
        {
            int result = NumberConverter.Do(100.1f);
            Assert.That(result, Is.EqualTo(1000));
        }

        [Test]
        public void Test2_Value150_Returns1000()
        {
            int result = NumberConverter.Do(150.5f);
            Assert.That(result, Is.EqualTo(1000));
        }

        [Test]
        public void Test3_Value200_Returns1000()
        {
            int result = NumberConverter.Do(200f);
            Assert.That(result, Is.EqualTo(1000));
        }

        [Test]
        public void Test4_Value101_Returns1000()
        {
            int result = NumberConverter.Do(101f);
            Assert.That(result, Is.EqualTo(1000));
        }

        [Test]
        public void Test5_Value65_7_Returns65()
        {
            int result = NumberConverter.Do(65.7f);
            Assert.That(result, Is.EqualTo(65));
        }

        [Test]
        public void Test6_Value15_8_Returns15()
        {
            int result = NumberConverter.Do(15.8f);
            Assert.That(result, Is.EqualTo(15));
        }

        [Test]
        public void Test7_Value11_1_Returns11()
        {
            int result = NumberConverter.Do(11.1f);
            Assert.That(result, Is.EqualTo(11));
        }

        [Test]
        public void Test8_Value100_Returns100()
        {
            int result = NumberConverter.Do(100f);
            Assert.That(result, Is.EqualTo(100));
        }

        [Test]
        public void Test9_Value10_ThrowsArgumentException()
        {
            TestDelegate action = () => NumberConverter.Do(10f);
            Assert.That(action, Throws.ArgumentException);
        }

        [Test]
        public void Test10_Value5_5_ThrowsArgumentException()
        {
            TestDelegate action = () => NumberConverter.Do(5.5f);
            Assert.That(action, Throws.ArgumentException);
        }

        [Test]
        public void Test11_Value0_ThrowsArgumentException()
        {
            TestDelegate action = () => NumberConverter.Do(0f);
            Assert.That(action, Throws.ArgumentException);
        }

        [Test]
        public void Test12_ValueNegative5_3_ThrowsArgumentException()
        {
            TestDelegate action = () => NumberConverter.Do(-5.3f);
            Assert.That(action, Throws.ArgumentException);
        }

        [Test]
        public void Test13_ValueNegative10_ThrowsArgumentException()
        {
            TestDelegate action = () => NumberConverter.Do(-10f);
            Assert.That(action, Throws.ArgumentException);
        }

        [Test]
        public void Test14_ValueNegative11_5_ReturnsMinus16()
        {
            int result = NumberConverter.Do(-11.5f);
            Assert.That(result, Is.EqualTo(-16));
        }

        [Test]
        public void Test15_ValueNegative20_3_ReturnsMinus25()
        {
            int result = NumberConverter.Do(-20.3f);
            Assert.That(result, Is.EqualTo(-25));
        }

        [Test]
        public void Test16_ValueNegative50_9_ReturnsMinus55()
        {
            int result = NumberConverter.Do(-50.9f);
            Assert.That(result, Is.EqualTo(-55));
        }

        [Test]
        public void Test17_ValueNegative99_5_ReturnsMinus104()
        {
            int result = NumberConverter.Do(-99.5f);
            Assert.That(result, Is.EqualTo(-104));
        }

        [Test]
        public void Test18_ValueNegative100_ReturnsMinus105()
        {
            int result = NumberConverter.Do(-100f);
            Assert.That(result, Is.EqualTo(-105));
        }

        [Test]
        public void Test19_ValueNegative101_2_ReturnsMinus2000()
        {
            int result = NumberConverter.Do(-101.2f);
            Assert.That(result, Is.EqualTo(-2000));
        }

        [Test]
        public void Test20_ValueNegative150_5_ReturnsMinus2000()
        {
            int result = NumberConverter.Do(-150.5f);
            Assert.That(result, Is.EqualTo(-2000));
        }

        [Test]
        public void Test21_ValueNegative200_ReturnsMinus2000()
        {
            int result = NumberConverter.Do(-200f);
            Assert.That(result, Is.EqualTo(-2000));
        }

        [Test]
        public void Test22_ValueNaN_ThrowsArgumentException()
        {
            TestDelegate action = () => NumberConverter.Do(float.NaN);
            Assert.That(action, Throws.ArgumentException);
        }

        [Test]
        public void Test23_ValuePositiveInfinity_ThrowsArgumentException()
        {
            TestDelegate action = () => NumberConverter.Do(float.PositiveInfinity);
            Assert.That(action, Throws.ArgumentException);
        }

        [Test]
        public void Test24_ValueNegativeInfinity_ThrowsArgumentException()
        {
            TestDelegate action = () => NumberConverter.Do(float.NegativeInfinity);
            Assert.That(action, Throws.ArgumentException);
        }

        [Test]
        public void Test25_Value94_5_Returns94()
        {
            int result = NumberConverter.Do(94.5f);
            Assert.That(result, Is.EqualTo(94));
        }

        [Test]
        public void Test26_ValueNegative94_5_ReturnsMinus99()
        {
            int result = NumberConverter.Do(-94.5f);
            Assert.That(result, Is.EqualTo(-99));
        }

        [Test]
        public void Test29_Value100_1_Returns1000()
        {
            int result = NumberConverter.Do(100.1f);
            Assert.That(result, Is.EqualTo(1000));
        }

        [Test]
        public void Test30_ValueNegative100_1_ReturnsMinus2000()
        {
            int result = NumberConverter.Do(-100.1f);
            Assert.That(result, Is.EqualTo(-2000));
        }
    }
}