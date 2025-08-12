using System;
using System.Runtime.InteropServices;

namespace ProblemSolutions
{
	internal class Program
	{
		static void Main(string[] args)
		{
			// Part 01 Problems

			#region Problem: Divide by Zero Exception Handling

			/*
				Problem: Write a program that:
				O Reads two integers from the user and divides them.
				O Catches DivideByZeroException and displays an appropriate message.
				O Uses a finally block to print "Operation complete" regardless of success or failure.
			*/

			// my solution for Problem: Divide by Zero Exception Handling goes here.
			Console.Write("Enter a number1: ");
			int num1 = int.Parse(Console.ReadLine());

			Console.Write("Enter a number2: ");
			int num2 = int.Parse(Console.ReadLine());
			// condition

			try
			{
				int operation = num1 / num2;
				Console.WriteLine($"Result: {operation}");

			}
			catch (DivideByZeroException)
			{
				Console.WriteLine("Error: Cannot divide by zero. Please enter a non-zero [[[second number]]].");
			}
			finally
			{
				Console.WriteLine("Operation complete");
			}


			#endregion

			#region Problem: Defensive Code with int.TryParse()

			/*
				Problem: Modify the Test DefensiveCode method in demo to:
				O Accept only positive integers for both x and Y.
				O Ensure Y is greater than 1.
			*/

			// my solution for Problem: Defensive Code with int.TryParse() goes here.

			#endregion

			#region Problem: Nullable Integer and Null-Coalescing Operator

			/*
				Problem: Write a program that:
				O Declares a nullable integer.
				O Uses the null-coalescing operator (??) to assign a default value if the variable is null.
				O Demonstrates the difference between using HasValue and Value properties.
			*/

			// my solution for Problem: Nullable Integer and Null-Coalescing Operator goes here.
			int? x = null;
			int z = x ?? 1;
			// null-coalescing operator to assign default if null
			Console.WriteLine($"x.HasValue: {x.HasValue}");
			Console.WriteLine($"z (x ?? 1): {z}");

			x = 303;

			Console.WriteLine($"x.HasValue: {x.HasValue}");
			Console.WriteLine($"x.Value: {x.Value}");

			#endregion

			#region Problem: IndexOutOfRangeException Handling

			/*
				Problem: Create a program to:
				O Declare a 1D array of size 5.
				O Try accessing an index out of bounds and handle the IndexOutOfRangeException.
			*/

			// my solution for Problem: IndexOutOfRangeException Handling goes here.

			int[] arr = new int[5];

			try
			{
				Console.WriteLine(arr[5]);
			}
			catch (IndexOutOfRangeException)
			{
				Console.WriteLine("out of bounds: IndexOutOfRangeException");
			}

			#endregion

			#region Problem: Sum of Elements in 3x3 Multi-Dimensional Array

			/*
				Problem: Write a program that:
				O Creates a 3x3 array with user-provided values.
				O Calculates and prints the sum of elements in each row and column.
			*/

			// my solution for Problem: Sum of Elements in 3x3 Multi-Dimensional Array goes here.

			int[,] multiDimArray = new int[3, 3];

			Console.WriteLine("Enter 9 int for 3 x 3 arr");

			// Input values from user
			for (int r = 0; r < 3; r++)
			{
				for (int c = 0; c < 3; c++)
				{
					Console.WriteLine($"element: [{r}, {c}]: ");
					multiDimArray[r, c] = int.Parse(Console.ReadLine());
				}
			}

			// Calculate and print row sums
         Console.WriteLine("\nRow Sums:");
			for (int r = 0; r < 3; r++)
			{
				int rowSum = 0;
				for (int c = 0; c < 3; c++)
				{
					rowSum += multiDimArray[r, c];
				}
				Console.WriteLine($"sum of row {r}: {rowSum}");
			}

			// Calculate and print column sums
			Console.WriteLine("\nColumn Sums:");
			for (int c = 0; c < 3; c++)
			{
				int colSum = 0;
				for (int r = 0; r < 3; r++)
				{
					colSum += multiDimArray[r, c];
				}
            Console.WriteLine($"Sum of column {c}: {colSum}");
			}
			#endregion

			#region Problem: Jagged Array Population and Printing

			/*
				Problem: Write a program that:
				O Creates a jagged array with three rows of varying sizes.
				O Populates each row with user input.
				O Prints all values row by row.
			*/

			// my solution for Problem: Jagged Array Population and Printing goes here.
         int[][] jagged = new int[3][];
jagged[0] = new int[2]; // Row 0 has 2 elements
jagged[1] = new int[4]; // Row 1 has 4 elements
jagged[2] = new int[3]; // Row 2 has 3 elements

// Step 2: Populate each row with user input
for (int row = 0; row < jagged.Length; row++)
{
    Console.WriteLine($"\nEnter {jagged[row].Length} values for row {row}:");
    for (int col = 0; col < jagged[row].Length; col++)
    {
        Console.Write($"Element [{row}][{col}]: ");
        jagged[row][col] = int.Parse(Console.ReadLine());
    }
}

// Step 3: Print all values row by row
Console.WriteLine("\nJagged Array Contents:");
for (int row = 0; row < jagged.Length; row++)
{
    Console.Write($"Row {row}: ");
    for (int col = 0; col < jagged[row].Length; col++)
    {
        Console.Write(jagged[row][col] + " ");
    }
    Console.WriteLine();
}

			#endregion

			#region Problem: Nullable Reference Types

			/*
				Problem: Demonstrate the use of nullable reference types by:
				O Declaring a nullable string.
				O Assigning it a value conditionally based on user input.
				O Using the null-forgiveness operator (!) to suppress warnings.
			*/

			// my solution for Problem: Nullable Reference Types goes here.
string? userName = null;

// Step 2: Ask user whether to provide a name
Console.Write("Do you want to enter your name? (yes/no): ");
string response = Console.ReadLine()!.Trim().ToLower(); // Using ! to suppress warning

if (response == "yes")
{
    Console.Write("Enter your name: ");
    userName = Console.ReadLine(); // Nullable assignment
}

// Step 3: Use null-forgiveness operator to suppress warning when accessing
Console.WriteLine("\nResult:");
if (userName != null)
{
    Console.WriteLine($"Hello, {userName}!");
}
else
{
    Console.WriteLine("No name was provided.");
}

			#endregion

			#region Problem: Boxing and Unboxing Demonstration

			/*
				Problem: Write a program that:
				O Demonstrates boxing by assigning a value type to an object.
				O Demonstrates unboxing and checks for invalid cast exceptions.
			*/

			// my solution for Problem: Boxing and Unboxing Demonstration goes here.
#region Problem: Boxing and Unboxing with Exception Safety

// Step 1: Boxing — assign a value type to an object
int originalValue = 42;
object boxedValue = originalValue; // Boxing occurs here

Console.WriteLine($"Boxed value: {boxedValue} (Type: {boxedValue.GetType()})");

// Step 2: Unboxing — cast object back to value type
try
{
    int unboxedValue = (int)boxedValue; // Valid unboxing
    Console.WriteLine($"Unboxed value: {unboxedValue}");
}
catch (InvalidCastException ex)
{
    Console.WriteLine($"Unboxing failed: {ex.Message}");
}

// Step 3: Attempt invalid unboxing
try
{
    // This will throw because boxedValue is not a double
    double wrongUnbox = (double)boxedValue;
    Console.WriteLine($"Wrong unboxed value: {wrongUnbox}");
}
catch (InvalidCastException ex)
{
    Console.WriteLine($"Invalid cast detected: {ex.Message}");
}

			#endregion

			#region Problem: SumAndMultiply Method (Out Parameters)

			/*
				Problem: Write a method SumAndMultiply that:
				O Accepts two integers and calculates their sum and product using out parameters.
				O Calls the method and prints the results.
			*/

			// my solution for Problem: SumAndMultiply Method (Out Parameters) goes here.
#region Problem: Sum and Multiply Using Out Parameters

// Step 1: Define the method
void SumAndMultiply(int a, int b, out int sum, out int product)
{
    sum = a + b;
    product = a * b;
}

// Step 2: Call the method and print results
Console.Write("Enter first number: ");
int num1 = int.Parse(Console.ReadLine()!);

Console.Write("Enter second number: ");
int num2 = int.Parse(Console.ReadLine()!);

SumAndMultiply(num1, num2, out int resultSum, out int resultProduct);

Console.WriteLine($"\nSum: {resultSum}");
Console.WriteLine($"Product: {resultProduct}");
			#endregion


			#region Problem: Method with Optional Parameters and Named Parameters

			/*
				Problem: Create a method that:
				O Accepts a string and an optional integer (default value: 5).
				O Prints the string the specified number of times.
				O Demonstrates the use of named parameters.
			*/

			// my solution for Problem: Method with Optional Parameters and Named Parameters goes here.
// Step 1: Define the method with an optional parameter
void RepeatMessage(string message, int count = 5)
{
    for (int i = 0; i < count; i++)
    {
        Console.WriteLine($"[{i + 1}] {message}");
    }
}

// Step 2: Call the method using named parameters
Console.WriteLine("Calling with both parameters:");
RepeatMessage(message: "Hello, Seif!", count: 3);

Console.WriteLine("\nCalling with only the required parameter:");
RepeatMessage(message: "Default repetition");

			#endregion

			#region Problem: Null Propagation Operator with Nullable Array

			/*
				Problem: Write a program that:
				O Declares a nullable integer array.
				O Uses the null propagation operator (?.) to safely access its properties.
			*/

			// my solution for Problem: Null Propagation Operator with Nullable Array goes here.
int[]? numbers = null;

// Step 2: Safely access array properties using null propagation
Console.WriteLine("Attempting to access Length:");
Console.WriteLine($"Length: {numbers?.Length}"); // Will print null

// Step 3: Assign array and access again
numbers = new int[] { 10, 20, 30 };

Console.WriteLine("\nAfter assigning values:");
Console.WriteLine($"Length: {numbers?.Length}"); // Will print 3
Console.WriteLine($"First Element: {numbers?[0]}"); // Will print 10

			#endregion

			#region Problem: Day of Week to Number using Switch Expression

			/*
				Problem: Write a program that:
				O Asks the user to enter a day of the week.
				O Uses a switch expression to map the day to its corresponding number (e.g., "Monday" -> 1).
			*/

			// my solution for Problem: Day of Week to Number using Switch Expression goes here.
Console.Write("Enter a day of the week: ");
string inputDay = Console.ReadLine()!.Trim().ToLower();

// Step 2: Map day to number using switch expression
int dayNumber = inputDay switch
{
    "monday"    => 1,
    "tuesday"   => 2,
    "wednesday" => 3,
    "thursday"  => 4,
    "friday"    => 5,
    "saturday"  => 6,
    "sunday"    => 7,
    _           => -1 // Invalid input
};

// Step 3: Print result
if (dayNumber == -1)
    Console.WriteLine("Invalid day entered.");
else
    Console.WriteLine($"Day number for '{inputDay}' is: {dayNumber}");

			#endregion

			#region Problem: SumArray Method with Params Keyword

			/*
				Problem: Write a method SumArray that:
				O Accepts a variable number of integers using the params keyword.
				O Returns the sum of the provided integers.
				O Demonstrates calling the method with both an array and individual values.
			*/

			// my solution for Problem: SumArray Method with Params Keyword goes here.
#region Problem: SumArray Using Params and Flexible Invocation

// Step 1: Define the method using params
int SumArray(params int[] numbers)
{
    int sum = 0;
    foreach (int num in numbers)
    {
        sum += num;
    }
    return sum;
}

// Step 2: Call with individual values
int result1 = SumArray(1, 2, 3, 4);
Console.WriteLine($"Sum of individual values: {result1}");

// Step 3: Call with an array
int[] values = { 10, 20, 30 };
int result2 = SumArray(values);
Console.WriteLine($"Sum of array values: {result2}");

			#endregion
		}
	}
}