// 003-global-usings/Program.cs
// This file demonstrates the use of 'using static' and benefits from the global
// using directives defined in GlobalUsings.cs.

// 'using static' allows direct access to static members of a class without
// qualifying them with the class name.
using static System.Math;

// Note that there are no 'using' directives for Console, List, Enumerable, etc.
// because they are covered by the global using directives.

var numbers = new List<double> { PI, E, Pow(2, 10) };

Console.WriteLine("Demonstrating global usings and using static:");
Console.WriteLine($"The list of numbers is: {string.Join(", ", numbers.Select(n => n.ToString("F2")))}");

double radius = 10;
double area = PI * Pow(radius, 2);
Console.WriteLine($"Area of a circle with radius {radius} is {area:F2}");

// Using the global alias
Console.WriteLine($"Current directory: {Env.CurrentDirectory}");
