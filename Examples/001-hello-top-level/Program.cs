// 001-hello-top-level
// Demonstrates top-level statements, a feature that simplifies the entry point of a C# application.
// There is no explicit Main method or Program class defined in this file.
// The compiler generates them behind the scenes.

// The 'args' array is directly available to access command-line arguments.
if (args.Length > 0)
{
    Console.WriteLine($"Hello, {string.Join(" ", args)}!");
}
else
{
    Console.WriteLine("Hello, World!");
}
