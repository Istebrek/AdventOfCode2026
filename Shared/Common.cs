namespace Aoc;

public static class Common
{
    public static string[] GetFileData(string dayNum)
    {
        Start.StartCommand();

        string[] data = File.ReadAllLines($"Day{dayNum}/example.txt");

        var (input, isExample) = Start.SolveSelection();

        if (isExample is false)
        {
            data = File.ReadAllLines($"Day{dayNum}/input.txt");
        }
        else if (input is not null)
        {
            data = input.Split("\r\n");
        }

        return data;
    }
    public static string GetFileDataAsText(string dayNum)
    {
        Start.StartCommand();

        string data = File.ReadAllText($"Day{dayNum}/example.txt");

        var (input, isExample) = Start.SolveSelection();

        if (isExample is false)
        {
            data = File.ReadAllText($"Day{dayNum}/input.txt");
        }
        else if (input is not null)
        {
            data = input;
        }

        return data;
    }
}