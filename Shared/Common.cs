namespace Aoc;

public static class Common
{
    public static string[] GetFileData()
    {
        Start.StartCommand();

        string[] data = File.ReadAllLines("Day1/example.txt");

        var (input, isExample) = Start.SolveSelection();

        if (isExample is false)
        {
            data = File.ReadAllLines("Day1/input.txt");
        }
        else if (input is not null)
        {
            data = input.Split("\r\n");
        }

        return data;
    }
}