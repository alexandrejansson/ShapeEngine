// 002-file-scoped-namespace/Models.cs
// Demonstrates a file-scoped namespace.
// This entire file is within the 'MyOrg.FileScoped' namespace.

namespace MyOrg.FileScoped;

// A simple data model.
public class User
{
    public string Name { get; set; } = "Default User";
}
