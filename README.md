# Conway's Game of Life

A C# implementation of Conway's Game of Life, developed as a practical exercise in **Test-Driven Development (TDD)** and unit testing.

## Technologies

* C#
* .NET
* MSTest
* Object-Oriented Programming (OOP)
* Test-Driven Development (TDD)
* Visual Studio

## Project Structure

### ConwayGameOfLife

Contains the main application code and the `GameOfLife` implementation.

### ConwaysGameOfLifeTestSuite

Contains the unit tests for the Game of Life rules, implemented using **MSTest**.

## Testing

The project was developed using the **Test-Driven Development (TDD)** approach:

1. Write a test describing the expected behavior.
2. Implement the functionality required to make the test pass.
3. Refactor the code while keeping the tests passing.

The test suite focuses on validating the rules and behavior of the Game of Life.

## How to Run

1. Clone the repository.
2. Open `ConwayGameOfLife.slnx` in Visual Studio.
3. Build the solution.
4. Open **Test Explorer** in Visual Studio.
5. Run the test suite.

## Conway's Game of Life

Conway's Game of Life is a cellular automaton based on a grid of cells. Each cell can be either alive or dead, and its state changes from one generation to the next based on its neighboring cells.

### Rules

* A live cell with fewer than two live neighbors dies.
* A live cell with two or three live neighbors survives.
* A live cell with more than three live neighbors dies.
* A dead cell with exactly three live neighbors becomes alive.
