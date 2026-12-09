namespace CalculatorApp.Tests
{
    [TestClass]
    public sealed class TestFixture_Calculator
    {
        [TestMethod]
        public void Add_IntegerAddition_Equals5()
        {
            //Arrange
            Calculator calc = new();

            //Act
            int result = calc.Add(2, 3);

            //Assert
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        public void Add_DoubleAddition_Equals5Point5() 
        {
            //Arrange
            Calculator calc = new();

            //Act
            double result = calc.Add(2.5, 3.0);

            //Assert
            Assert.AreEqual(5.5, result);
        }

        [TestMethod]
        public void Subtract_DoubleSubtraction_Equals2Point5() 
        {
            //Arrange
            Calculator calc = new();

            //Act
            double result = calc.Subtract(5.0, 2.5);

            //Assert
            Assert.AreEqual(2.5, result);
        }
    }
}
