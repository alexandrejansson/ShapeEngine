// 005-logic-nulls
// This file demonstrates boolean logic, comparison operators, and null-coalescing operators.

// Boolean logic
bool a = true;
bool b = false;
Console.WriteLine("Boolean Logic:");
Console.WriteLine($"a AND b: {a && b}");
Console.WriteLine($"a OR b: {a || b}");
Console.WriteLine($"NOT a: {!a}\n");

// Comparison operators
int x = 10;
int y = 20;
Console.WriteLine("Comparison Operators:");
Console.WriteLine($"x == y: {x == y}");
Console.WriteLine($"x != y: {x != y}");
Console.WriteLine($"x > y: {x > y}");
Console.WriteLine($"x < y: {x < y}\n");

// Null-coalescing and null-conditional operators
string? nullableString = null;
string nonNullableString = "Hello, C#!";

// The null-coalescing operator '??' returns the left-hand operand if it's not null;
// otherwise, it returns the right-hand operand.
string result = nullableString ?? "Default Value";
Console.WriteLine("Null-Coalescing Operator (??):");
Console.WriteLine($"Result of (nullableString ?? \"Default Value\"): {result}\n");

// The null-conditional operator '?.' applies a member access operation only if the operand is non-null;
// otherwise, it returns null.
int? length = nullableString?.Length;
Console.WriteLine("Null-Conditional Operator (?.):");
Console.WriteLine($"Length of nullableString: {(length.HasValue ? length.Value.ToString() : "null")}");

length = nonNullableString?.Length;
Console.WriteLine($"Length of nonNullableString: {length}\n");

// Chaining null-conditional operators
Customer? customer = new Customer { Address = new Address { Street = "123 Main St" } };
string? street = customer?.Address?.Street;
Console.WriteLine($"Customer's street: {street ?? "Not available"}");

customer.Address = null;
street = customer?.Address?.Street;
Console.WriteLine($"Customer's street after setting Address to null: {street ?? "Not available"}");

// Helper classes for the null-conditional operator example.
// These are defined at the end of the file, outside of the top-level statements.
public class Customer
{
    public Address? Address { get; set; }
}

public class Address
{
    public string? Street { get; set; }
}
