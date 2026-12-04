using StringCalculator;
namespace StringCalculator.tests
{
    [TestFixture]
    public class CalculatorTests
    {

        [Test]
        /// Req 1
        public void Calculate_GivenEmptyString_Returns0()
        {
            //ARRANGE - Given
            string input = "";
            //ACT - When
            int result = Calculator.Calculate(input);

            //ASSERT - Then/Returns
            Assert.That(result, Is.EqualTo(0));
        }

        // Requirement 2
        [TestCase(42)]
        [TestCase(2)]
        public void Calculate_GivenSingleNumber_ReturnsThatNumber(int nbr)
        {
            // Arrange
            string input = $"{nbr}";

            // Act
            int result = Calculator.Calculate(input);

            // Assert
            Assert.That(result, Is.EqualTo(nbr));
        }

        // Requirement 3
        [TestCase("11,32", 43)]
        [TestCase("0,1", 1)]
        public void Calulcate_GivenTwoNumbersSeparatedByComma_ReturnsSum(string input,int ret)
        {
            // Arrange

            // Act
            int result = Calculator.Calculate(input);

            // Assert
            Assert.That(result, Is.EqualTo(ret));
        }

        // Requirement 4
        [TestCase("5\n7",12)]
        [TestCase("33\n0",33)]
        public void Calculate_GivenTwoNumbersSeparatedByNewLine_ReturnsSum(string input, int ret)
        {
            int result = Calculator.Calculate(input);
            Assert.That(result, Is.EqualTo(ret));
        }

        // Requirement 5
        [TestCase("1\n2,3\n4", 10)]
        [TestCase("0,4\n12\n5", 21)]
        public void Calculate_GivenMoreNumbers_ReturnsSum(string input, int ret)
        {
            // Arrange

            // Act
            int result = Calculator.Calculate(input);

            // Assert
            Assert.That(result, Is.EqualTo(ret));
        }

        // Requirement 6
        [TestCase("1,2,-1")]
        [TestCase("-55")]
        public void Calculate_GivenNegativeNumber_ShouldThrowArgumentException(string input)
        {
            // Act + Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => Calculator.Calculate(input));
        }

        // Requirement 6
        [TestCase("0", 0)] // edge case, also edge case for req 2
        public void Calculate_GivenNonNegativeNumber_ShouldNotThrowArgumentException(string input, int result)
        {
            // The should not throw check is implicit, because if something IS thrown, the test will fail anyway
            // Act + Assert
            int res=Calculator.Calculate(input);
            Assert.That(result, Is.EqualTo(res));
        }

        // Requirement 7
        [TestCase("2,1000,0,1001,10005", 1002)] //edge cases 1000 and 1001
        [TestCase("1001,10005", 0)] //edge cases no valid numers
        public void Calculate_GivenNumbersGreaterThan1000_ShouldIgnoreThem(string input, int ret)
        {
            // Arrange 

            // Act
            int result = Calculator.Calculate(input);

            // Assert
            Assert.That(result, Is.EqualTo(ret));
        }



    }
}