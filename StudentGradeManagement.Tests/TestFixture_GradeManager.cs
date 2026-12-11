using System;
using System.Collections.Generic;
using System.Text;

namespace StudentGradeManagement.Tests
{
    [TestClass]
    public sealed class TestFixture_GradeManager
    {
        [TestMethod]
        public void AddStudent_AddsStudentRecord_ReturnsVoid() 
        {
            //Arrange
            Student student = new(1, "Prabesh", 75);
            GradeManager gradeManager = new();

            //Act
            gradeManager.AddStudent(student);
        }

        [TestMethod]
        public void FindStudentById_FindsAStudent_ReturnsTrue() 
        {
            //Arrange
            Student student = new(1, "Prabesh", 75);
            GradeManager gradeManager = new();

            //Act
            gradeManager.AddStudent(student);
            Student studentRecord = gradeManager.FindStudentById(1)!;

            //Assert
            Assert.AreEqual(1, student.StudentId);
        }

        [TestMethod]
        public void RemoveStudentById_RemoveStudent_ReturnsTrue() 
        {
            //Arrange
            Student student1 = new(1, "Prabesh", 75);
            Student student2 = new(2, "Alisha", 65);
            Student student3 = new(3, "Bisakha", 87);
            GradeManager gradeManager = new();

            //Act
            gradeManager.AddStudent(student1);
            gradeManager.AddStudent(student2);
            gradeManager.AddStudent(student3);

            bool IsRemoved = gradeManager.RemoveStudentById(2);

            //Assert
            Assert.IsTrue(IsRemoved);
        }
    }
}
