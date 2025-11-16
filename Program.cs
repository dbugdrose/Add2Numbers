//Darcy Rose

//Date Revised: 9/17/25

//Add 2 Numbers

//Asked user to input two numbers and had the computer add them together

//Edit notes: switched code from concantentation to interpolation, added additional equation line 9/17/25

//Peer reviewed by Brandon Estrada, code runs well and is well put together. Like the touch at the end where it shows the numbers I inputted along with the result. Tested it with large numbers as well and worked.

using System.Diagnostics.CodeAnalysis;

Console.Clear();
Console.WriteLine("Let's add some numbers! Please enter a number.");
int num1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Your number is {num1}. Good choice.");
Console.WriteLine("Please enter another number.");
int num2 = Convert.ToInt32(Console.ReadLine());
int sum = num1 + num2;
Console.WriteLine($"Your second number is {num2}? If you say so.");
Console.WriteLine($"{num1} + {num2} = {sum}");
Console.WriteLine($"Congratulations! Your total is {sum}.");
