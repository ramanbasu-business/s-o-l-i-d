using SOLID.OCP;
using SOLID.LSP;
using SOLID.ISP;
using SOLID.DIP;
using SOLID.NONDIP;
using SOLID.SRP;

while (true)
{
    Console.WriteLine("Select an example to run:");
    Console.WriteLine("1 - Single Responsibility Principle");
    Console.WriteLine("2 - Open/Closed Principle");
    Console.WriteLine("3 - Liskov Substitution Principle");
    Console.WriteLine("4 - Interface Segregation Principle");
    Console.WriteLine("5 - Non-Dependency Inversion Principle");
    Console.WriteLine("6 - Dependency Inversion Principle");
    Console.WriteLine("7 - Exit");
    Console.Write("Choice: ");

    var choice = Console.ReadLine();
    Console.WriteLine();

    if (choice == "7")
    {
        break;
    }

    switch (choice)
    {
        case "1":
            new SRPExample().Run();
            break;
        case "2":
            new OCPExample().Run();
            break;
        case "3":
            new LSPExample().Run();
            break;
        case "4":
            new ISPExample().Run();
            break;
        case "5":
            new NonDIPExample().Run();
            break;
        case "6":
            new DIPExample().Run();
            break;
        default:
            Console.WriteLine("Invalid choice. Pick 1 through 7.");
            break;
    }

    Console.WriteLine();
}
