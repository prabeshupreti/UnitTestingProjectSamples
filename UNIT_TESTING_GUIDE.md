# Unit Testing Guide

This guide explains how to create and run unit tests for the three sample applications. The repository intentionally does not contain test projects. Create the test projects inside `UnitTests` while following this guide.

## 1. Prepare the solution

Open a terminal at the repository root and confirm that .NET 10 is installed:

```bash
dotnet --version
```

Build the application projects before creating tests:

```bash
dotnet build UnitTestingSampleProjects.slnx
```

The application classes are the units under test. `Program.cs` only handles console interaction, so the tests should call classes such as `Calculator`, `Student`, `GradeManager`, `Product`, `CartItem`, and `ShoppingCart` directly.

## 2. Create test projects

Create one MSTest project for each application:

```bash
dotnet new mstest -n CalculatorApp.Tests -o UnitTests/CalculatorApp.Tests --framework net10.0
dotnet new mstest -n StudentGradeManagement.Tests -o UnitTests/StudentGradeManagement.Tests --framework net10.0
dotnet new mstest -n ShoppingCart.Tests -o UnitTests/ShoppingCart.Tests --framework net10.0
```

Add a project reference from each test project to the application it tests:

```bash
dotnet add UnitTests/CalculatorApp.Tests/CalculatorApp.Tests.csproj reference src/CalculatorApp/CalculatorApp.csproj
dotnet add UnitTests/StudentGradeManagement.Tests/StudentGradeManagement.Tests.csproj reference src/StudentGradeManagement/StudentGradeManagement.csproj
dotnet add UnitTests/ShoppingCart.Tests/ShoppingCart.Tests.csproj reference src/ShoppingCart/ShoppingCart.csproj
```

Add the test projects to the `UnitTests` solution folder:

```bash
dotnet sln UnitTestingSampleProjects.slnx add UnitTests/CalculatorApp.Tests/CalculatorApp.Tests.csproj --solution-folder UnitTests
dotnet sln UnitTestingSampleProjects.slnx add UnitTests/StudentGradeManagement.Tests/StudentGradeManagement.Tests.csproj --solution-folder UnitTests
dotnet sln UnitTestingSampleProjects.slnx add UnitTests/ShoppingCart.Tests/ShoppingCart.Tests.csproj --solution-folder UnitTests
```

The MSTest template creates a sample test file. Replace its contents with tests written for the relevant application, or create separate test files for each production class. Do not put production code in the test projects.

## 3. Understand a unit test

Each test should follow three steps:

1. Arrange: create the object and prepare its input.
2. Act: call one public method.
3. Assert: verify the returned value, changed state, or expected exception.

MSTest test classes use the `[TestClass]` attribute, and individual test methods use `[TestMethod]`. Common MSTest assertions include:

| Situation | Assertion |
|---|---|
| Exact value | `Assert.AreEqual` |
| Boolean result | `Assert.IsTrue` or `Assert.IsFalse` |
| Missing object | `Assert.IsNull` |
| Existing object | `Assert.IsNotNull` |
| Number of items | `Assert.AreEqual` with the collection count |
| Expected exception | `Assert.ThrowsException<T>` |

Keep each test focused on one behavior. Test public business logic, not menu text, prompts, or `Console.WriteLine` output.

## 4. Test CalculatorApp

Create tests for `Calculator` covering:

- Integer addition overload
- Decimal addition overload
- Positive and negative subtraction
- Multiplication by zero and by a negative number
- Division with a normal divisor
- Division by zero and the expected `DivideByZeroException`
- Remainder with a normal divisor
- Remainder by zero and the expected `DivideByZeroException`

Create tests for `CalculatorHistory` covering:

- Adding one result
- Adding multiple results and preserving insertion order
- Returning an empty list initially
- Clearing all results
- Returning the most recent result
- Throwing `InvalidOperationException` when no recent result exists

Run only the CalculatorApp tests with:

```bash
dotnet test UnitTests/CalculatorApp.Tests/CalculatorApp.Tests.csproj
```

## 5. Test StudentGradeManagement

Create tests for `Student` covering:

- Each grading boundary: 80, 70, 60, and 50
- A mark below 50 producing grade F
- Marks of 0 and 100
- Marks below 0 and above 100 throwing `ArgumentOutOfRangeException`
- Passing and failing status

Create tests for `GradeManager` covering:

- Adding and finding a student
- Returning `null` for an unknown ID
- Rejecting duplicate student IDs with `ArgumentException`
- Removing an existing student
- Returning `false` when removing an unknown ID
- Returning all students
- Returning 0 for an empty manager average
- Calculating the average of multiple students
- Returning only passing students
- Returning only failing students

Run only the StudentGradeManagement tests with:

```bash
dotnet test UnitTests/StudentGradeManagement.Tests/StudentGradeManagement.Tests.csproj
```

## 6. Test ShoppingCart

Create tests for `Product` covering:

- Storing the product ID, name, and price
- Accepting a zero price
- Rejecting a negative price with `ArgumentOutOfRangeException`

Create tests for `CartItem` covering:

- Storing the product and quantity
- Calculating price multiplied by quantity
- Updating a positive quantity
- Rejecting zero and negative quantities

Create tests for `ShoppingCart` covering:

- Adding a new product
- Adding an existing product and increasing its quantity
- Removing an existing product
- Returning `false` for a missing product removal
- Updating an existing product quantity
- Returning `false` for a missing product update
- Calculating an empty-cart subtotal
- Calculating a subtotal with multiple items
- Applying 0, 50, and 100 percent discounts
- Rejecting a negative discount or a discount above 100 percent
- Returning all cart items
- Clearing the cart

Run only the ShoppingCart tests with:

```bash
dotnet test UnitTests/ShoppingCart.Tests/ShoppingCart.Tests.csproj
```

## 7. Run all tests

After all test projects have been added to the solution, build and test the entire solution:

```bash
dotnet build UnitTestingSampleProjects.slnx
dotnet test UnitTestingSampleProjects.slnx
```

For more detailed test output:

```bash
dotnet test UnitTestingSampleProjects.slnx --logger "console;verbosity=normal"
```

A successful run reports the number of passed, failed, and skipped tests. If a test fails, compare its expected value with the actual value and inspect the single production method called by that test.

## 8. Test quality checklist

Before considering the tests complete, check that:

- Each test has one clear purpose.
- Tests do not depend on execution order.
- Tests do not require console input.
- Tests do not use application menu methods as a substitute for business logic.
- Normal values, boundary values, empty states, and invalid values are covered.
- Test names describe the behavior being verified.
- The test suite passes from a clean build.
