// Ask for numbers for operation
Console.WriteLine("Enter the first number.");
double num1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter the second number.");
double num2 = Convert.ToDouble(Console.ReadLine());

// Ask for operation 
Console.WriteLine("What operation would you like? (+, -, *, /)");
string op = Console.ReadLine();
double result = 0;

// Calculator logic to check if they enter a valid operation and if so then we calculate it
if (op == "+") {
	result = num1 + num2;
}
else if (op == "-") {
	result = num1 - num2;
}
else if (op == "*") {
	result = num1 * num2;
}
else if (op == "/") {
	result = num1 / num2;
}
else {
	Console.WriteLine("I cant calculate that! Please use one of the assigned variables mentioned! (+, -, *, /)");
}

// Print the outcome
Console.WriteLine($"Sum of result: {result}")