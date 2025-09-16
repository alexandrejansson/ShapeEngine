// 004-literals-strings
// This file demonstrates various ways to define literals and strings in C#.

// Numeric literals
int decimalLiteral = 1_000_000;
int hexLiteral = 0xFF_EC_DE;
int binaryLiteral = 0b1111_1110_1110_1100_1101_1110;
double scientificLiteral = 1.23e4;

Console.WriteLine("Numeric Literals:");
Console.WriteLine($"Decimal with separators: {decimalLiteral}");
Console.WriteLine($"Hexadecimal: {hexLiteral}");
Console.WriteLine($"Binary: {binaryLiteral}");
Console.WriteLine($"Scientific notation: {scientificLiteral}\n");

// Character and string literals
char charLiteral = 'A';
string standardString = "This is a standard string with a tab\t and a newline\n.";
string verbatimString = @"This is a verbatim string. No escape sequences are processed.
C:\Users\Default\";

Console.WriteLine("Character and String Literals:");
Console.WriteLine($"Character: {charLiteral}");
Console.WriteLine($"Standard string: {standardString}");
Console.WriteLine($"Verbatim string: {verbatimString}\n");

// Raw string literals (C# 11 and later)
string name = "World";
string rawString = """
    This is a raw string literal.
    It can contain multiple lines and "quotes" without escaping.
    Hello, {name}! is not interpolated here.
    """;

// Interpolated raw string literals
string interpolatedRawString = $"""
    This is an interpolated raw string literal.
    The value of name is {name}.
    """;

Console.WriteLine("Raw String Literals:");
Console.WriteLine(rawString);
Console.WriteLine(interpolatedRawString);

// Interpolated strings
var date = DateTime.Now;
Console.WriteLine($"\nInterpolated Strings:");
Console.WriteLine($"Today's date is {date:yyyy-MM-dd}, and the time is {date:HH:mm:ss}.");
