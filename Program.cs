using SOLID.OCP;
using SOLID.SRP;

while (true)
{
    Console.WriteLine("Select an example to run:");
    Console.WriteLine("1 - Single Responsibility Principle");
    Console.WriteLine("2 - Open/Closed Principle");
    Console.WriteLine("3 - Exit");
    Console.Write("Choice: ");

    var choice = Console.ReadLine();
    Console.WriteLine();

    if (choice == "3")
    {
        break;
    }

    switch (choice)
    {
        case "1":
            new SRPExample().Run();
            break;
        case "2":
            new ShapeExample().Run();
            break;
        default:
            Console.WriteLine("Invalid choice. Pick 1, 2, or 3.");
            break;
    }

    Console.WriteLine();
}
