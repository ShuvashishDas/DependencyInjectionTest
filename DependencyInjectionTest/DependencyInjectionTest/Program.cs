using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

internal class Program
{
    private static void Main(string[] args)
    {
        // Create host with dependency injection
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices(services =>
            {
                // Register services with different lifetimes
                services.AddTransient<ITransientService, GuidService>();
                services.AddScoped<IScopedService, GuidService>();
                services.AddSingleton<ISingletoneService, GuidService>();
            })
            .Build();

        Console.WriteLine();
        TestInjectionMethods(host);

        Console.WriteLine();
        // TestSingleton(host);

        Console.WriteLine();
        //TestScoped(host);
    }

    private static void TestScoped(IHost host)
    {
        // Test scoped across different scopes
        Console.WriteLine("=== Testing Scoped Across Different Scopes ===");
        using var scope1 = host.Services.CreateScope();
        var scoped1 = scope1.ServiceProvider.GetRequiredService<IScopedService>();
        Console.WriteLine($"Scoped 1 in Scope 1: {scoped1.GetGuid()}");

        using (var scope2 = host.Services.CreateScope())
        {
            var scoped3 = scope2.ServiceProvider.GetRequiredService<IScopedService>();
            Console.WriteLine($"Scoped 3 in Scope 2: {scoped3.GetGuid()}");
            Console.WriteLine($"Are same instance: {ReferenceEquals(scoped1, scoped3)}");
        }

        var scoped2 = scope1.ServiceProvider.GetRequiredService<IScopedService>();
        Console.WriteLine($"Scoped 2 in Scope 1: {scoped2.GetGuid()}");
        Console.WriteLine($"Are same instance: {ReferenceEquals(scoped1, scoped2)}");
    }

    private static void TestSingleton(IHost host)
    {
        // Test singleton across different scopes
        Console.WriteLine("=== Testing Singleton Across Different Scopes ===");
        using (var scope1 = host.Services.CreateScope())
        {
            var singleton = scope1.ServiceProvider.GetRequiredService<ISingletoneService>();
            Console.WriteLine($"Singleton in Scope 1: {singleton.GetGuid()}");
        }

        using (var scope2 = host.Services.CreateScope())
        {
            var singleton = scope2.ServiceProvider.GetRequiredService<ISingletoneService>();
            Console.WriteLine($"Singleton in Scope 2: {singleton.GetGuid()}");
        }
    }

    private static void TestInjectionMethods(IHost host)
    {
        // Create a scope to demonstrate scoped services
        using var scope = host.Services.CreateScope();
        var services = scope.ServiceProvider;

        // Get instances of each service type
        var transient1 = services.GetRequiredService<ITransientService>();
        var transient2 = services.GetRequiredService<ITransientService>();

        var scoped1 = services.GetRequiredService<IScopedService>();
        var scoped2 = services.GetRequiredService<IScopedService>();

        var singleton1 = services.GetRequiredService<ISingletoneService>();
        var singleton2 = services.GetRequiredService<ISingletoneService>();

        Console.WriteLine("=== Dependency Injection Demo ===");
        Console.WriteLine();

        Console.WriteLine("Transient Services (new instance each time):");
        Console.WriteLine($"Transient 1: {transient1.GetGuid()}");
        Console.WriteLine($"Transient 2: {transient2.GetGuid()}");
        Console.WriteLine($"Are same instance: {ReferenceEquals(transient1, transient2)}");
        Console.WriteLine();

        Console.WriteLine("Scoped Services (same instance within scope):");
        Console.WriteLine($"Scoped 1: {scoped1.GetGuid()}");
        Console.WriteLine($"Scoped 2: {scoped2.GetGuid()}");
        Console.WriteLine($"Are same instance: {ReferenceEquals(scoped1, scoped2)}");
        Console.WriteLine();

        Console.WriteLine("Singleton Services (same instance across application):");
        Console.WriteLine($"Singleton 1: {singleton1.GetGuid()}");
        Console.WriteLine($"Singleton 2: {singleton2.GetGuid()}");
        Console.WriteLine($"Are same instance: {ReferenceEquals(singleton1, singleton2)}");
    }
}