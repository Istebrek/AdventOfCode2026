namespace Aoc;
public static class Start
{
    public static string? Selection { get; set; }
    public static void StartCommand()
    {
        Console.WriteLine("Select what to solve:");
        Console.WriteLine("1. Input new data");
        Console.WriteLine("2. Example data");
        Console.WriteLine("3. Problem data");
        Selection = Console.ReadLine();
    }

    public static (string?, bool?) SolveSelection()
    {
        switch (Selection)
        {
            case "1":
                return (InputNewData(), null);
            case  "2":
                return (null, true);
            case "3":
                return (null, false);
            default:
                Console.WriteLine("Invalid input, solving example data.");
                return (null, true);
        }
    }

    public static string? InputNewData()
    {
        return Console.ReadLine();
    }
}
