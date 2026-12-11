namespace StudentGradeManagement.Tests
{
    [TestClass]
    public sealed class TestFixture_Student
    {
        [TestMethod]
        public void CalculateGrade_CheckGrade_EqualsB()
        {
            //Arrange
            Student student = new(1, "Prabesh", 75);

            //Act
            string grade = student.CalculateGrade();

            //Assert
            Assert.AreEqual("B", grade);

        }

        [TestMethod]
        public void HasPassed_CheckPass_IsTrue() 
        {
            //Arrange
            Student student = new(1, "Bisakha", 67);

            //Act
            bool HasPassed = student.HasPassed();

            //Assert
            Assert.IsTrue(HasPassed);
        }
    }
}
