# Unit Testing Project Samples

This repository contains three small .NET 10 console applications designed for teaching object-oriented programming and unit testing. The applications contain business logic, but no unit test projects or test classes are included. The `UnitTests` folder is intentionally empty so that students can create their own tests.

The step-by-step unit testing instructions are in [UNIT_TESTING_GUIDE.md](UNIT_TESTING_GUIDE.md).

## Requirements

- .NET 10 SDK
- A code editor or IDE with C# support
- A terminal

Verify the installed SDK with:

```bash
dotnet --version
```

The installed version should be a .NET 10 SDK version.

## Repository structure

```text
UnitTestingSampleProjects/
├── src/
│   ├── CalculatorApp/
│   │   ├── Calculator.cs
│   │   ├── CalculatorHistory.cs
│   │   ├── CalculatorApp.csproj
│   │   └── Program.cs
│   ├── StudentGradeManagement/
│   │   ├── Student.cs
│   │   ├── GradeManager.cs
│   │   ├── StudentGradeManagement.csproj
│   │   └── Program.cs
│   └── ShoppingCart/
│       ├── Product.cs
│       ├── CartItem.cs
│       ├── ShoppingCart.cs
│       ├── ShoppingCart.csproj
│       └── Program.cs
├── UnitTests/
└── UnitTestingSampleProjects.slnx
```

There are two different types of folders in this repository:

- The physical `src` and `UnitTests` directories organize files on disk.
- The `src` and `UnitTests` entries in `UnitTestingSampleProjects.slnx` are solution folders. They organize projects in an IDE or in the .NET solution view.

The solution file does not contain application code. It only identifies the projects that belong to the solution and their solution-folder locations.

## Applications

Each application is an independent console project targeting `net10.0`. Each project has a `Program.cs` file for console interaction and separate classes for business logic. This separation allows the business logic to be tested without providing console input.

### CalculatorApp

`Calculator` provides:

- Integer and decimal-compatible addition through method overloading
- Subtraction
- Multiplication
- Division
- Remainder calculation
- `DivideByZeroException` handling for division and remainder operations

`CalculatorHistory` stores result strings in a `List<string>`. It can add results, return a copy of all results, clear the history, and return the most recent result. Requesting the most recent result from an empty history throws `InvalidOperationException`.

Run it with:

```bash
dotnet run --project src/CalculatorApp/CalculatorApp.csproj
```

### StudentGradeManagement

`Student` stores an ID, name, and marks. Marks must be between 0 and 100. The grade boundaries are:

| Marks | Grade | Result |
|---|---|---|
| 80–100 | A | Pass |
| 70–79 | B | Pass |
| 60–69 | C | Pass |
| 50–59 | D | Pass |
| Below 50 | F | Fail |

`GradeManager` stores students in a `List<Student>`. It can add students, find and remove students by ID, return all students, calculate the average, and separate passed and failed students. Duplicate IDs are rejected, a missing student search returns `null`, and removing a missing student returns `false`.

Run it with:

```bash
dotnet run --project src/StudentGradeManagement/StudentGradeManagement.csproj
```

### ShoppingCart

`Product` stores an ID, name, and non-negative price.

`CartItem` stores a product and a positive quantity. It calculates the total price for that item and allows the quantity to be updated.

`ShoppingCart` stores cart items in a `List<CartItem>`. It can:

- Add products and combine quantities for an existing product
- Remove products by ID
- Update product quantities
- Calculate the subtotal
- Apply a discount percentage from 0 to 100
- Calculate the final total
- Return all cart items
- Clear the cart

Money values use `decimal`. Invalid prices, quantities, and discount percentages are rejected with `ArgumentOutOfRangeException`.

Run it with:

```bash
dotnet run --project src/ShoppingCart/ShoppingCart.csproj
```

## Build the applications

Build all projects from the solution root with:

```bash
dotnet build UnitTestingSampleProjects.slnx
```

The build should complete without warnings or errors.

To build one project only, use for example:

```bash
dotnet build src/CalculatorApp/CalculatorApp.csproj
```

## Creating unit test projects

The repository does not include test projects. Students can create one test project per application. The following commands use xUnit and should be run from the solution root.

Create the CalculatorApp test project:

```bash
dotnet new xunit -n CalculatorApp.Tests -o UnitTests/CalculatorApp.Tests --framework net10.0
dotnet add UnitTests/CalculatorApp.Tests/CalculatorApp.Tests.csproj reference src/CalculatorApp/CalculatorApp.csproj
dotnet sln UnitTestingSampleProjects.slnx add UnitTests/CalculatorApp.Tests/CalculatorApp.Tests.csproj --solution-folder UnitTests
```

Create the StudentGradeManagement test project:

```bash
dotnet new xunit -n StudentGradeManagement.Tests -o UnitTests/StudentGradeManagement.Tests --framework net10.0
dotnet add UnitTests/StudentGradeManagement.Tests/StudentGradeManagement.Tests.csproj reference src/StudentGradeManagement/StudentGradeManagement.csproj
dotnet sln UnitTestingSampleProjects.slnx add UnitTests/StudentGradeManagement.Tests/StudentGradeManagement.Tests.csproj --solution-folder UnitTests
```

Create the ShoppingCart test project:

```bash
dotnet new xunit -n ShoppingCart.Tests -o UnitTests/ShoppingCart.Tests --framework net10.0
dotnet add UnitTests/ShoppingCart.Tests/ShoppingCart.Tests.csproj reference src/ShoppingCart/ShoppingCart.csproj
dotnet sln UnitTestingSampleProjects.slnx add UnitTests/ShoppingCart.Tests/ShoppingCart.Tests.csproj --solution-folder UnitTests
```

Each `dotnet add reference` command gives a test project access to the public classes in the corresponding application. The test project does not need to start the console application. It creates the class under test directly and calls its public methods.

## Unit testing workflow

For each unit test:

1. Arrange the input objects and values.
2. Act by calling one public method.
3. Assert that the returned value, changed state, or exception is correct.

Tests should focus on one behavior at a time. Useful cases include normal inputs, boundary values, empty collections, missing IDs, duplicate IDs, zero values, and invalid values.

### Suggested CalculatorApp test cases

- Adding two integers returns their sum.
- Adding two decimal values returns their sum.
- Subtraction and multiplication return the expected values.
- Division returns the expected result.
- Division by zero throws `DivideByZeroException`.
- Remainder by zero throws `DivideByZeroException`.
- History returns results in insertion order.
- Clearing history removes all results.
- Requesting the most recent result from an empty history throws `InvalidOperationException`.

### Suggested StudentGradeManagement test cases

- Marks at 80, 70, 60, and 50 produce grades A, B, C, and D respectively.
- Marks below 50 produce grade F and a failed status.
- Marks of 0 and 100 are accepted.
- Marks below 0 or above 100 are rejected.
- Students can be added and found by ID.
- Duplicate student IDs are rejected.
- Removing an existing student succeeds.
- Removing a missing student returns `false`.
- The average of an empty manager is 0.
- Passed and failed student lists contain the correct students.

### Suggested ShoppingCart test cases

- A cart item total equals price multiplied by quantity.
- Adding a new product creates one cart item.
- Adding an existing product increases its quantity.
- Removing an existing product succeeds.
- Updating an existing product changes its quantity.
- Removing or updating a missing product returns `false`.
- The subtotal includes every cart item.
- A 0 percent discount leaves the subtotal unchanged.
- A 100 percent discount produces a zero final total.
- Negative or greater-than-100 discount percentages are rejected.
- The cart can be cleared.

## Running unit tests

For the complete test-project setup and test checklist, see [UNIT_TESTING_GUIDE.md](UNIT_TESTING_GUIDE.md).

Run one test project with:

```bash
dotnet test UnitTests/CalculatorApp.Tests/CalculatorApp.Tests.csproj
```

Replace the project path to run the other test projects.

After all test projects have been added to the solution, run all tests with:

```bash
dotnet test UnitTestingSampleProjects.slnx
```

To see test names and detailed output, use:

```bash
dotnet test UnitTestingSampleProjects.slnx --logger "console;verbosity=normal"
```

The test command builds the referenced application project, executes the test methods, and reports passed or failed results. A failed test should be investigated by reading its expected value, actual value, and the application method being tested.

## Continuous integration

The workflow at `.github/workflows/dotnet.yml` runs on pushes and pull requests targeting `main` or `master`. It installs the .NET 10 SDK, restores dependencies, builds the solution in Release configuration, and runs all tests.

When students add test projects to the solution, the workflow automatically includes those tests in the `dotnet test` step. A pull request should be merged only after this workflow completes successfully.

## Checking solution folders

Display the solution folders with:

```bash
dotnet sln UnitTestingSampleProjects.slnx list --solution-folders
```

Display the projects with:

```bash
dotnet sln UnitTestingSampleProjects.slnx list
```

## Git workflow

From the repository root:

```bash
git status
git add .
git commit -m "Add unit testing project samples documentation"
```

Do not commit generated `bin` or `obj` directories. They are build outputs and should be excluded through the repository's `.gitignore` file.
