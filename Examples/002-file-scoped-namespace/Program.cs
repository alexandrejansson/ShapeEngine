// 002-file-scoped-namespace/Program.cs
// Also uses a file-scoped namespace.
// Both this file and Models.cs are in the 'MyOrg.FileScoped' namespace,
// allowing types to be used across files without extra 'using' directives.

namespace MyOrg.FileScoped;

class Program
{
    static void Main(string[] args)
    {
        var user = new User { Name = "Alice" };
        var service = new UserService();

        service.ProcessUser(user);

        Console.WriteLine($"User's fully qualified name: {user.GetType().FullName}");
        Console.WriteLine($"UserService's fully qualified name: {service.GetType().FullName}");
    }
}

// Another type in the same namespace.
public class UserService
{
    public void ProcessUser(User user)
    {
        Console.WriteLine($"Processing user: {user.Name}");
    }
}
