#:project ../../Shared
using Aoc;

Start.StartCommand();

string[] data = File.ReadAllLines("Day1/Part1/example.txt");

var (input, isExample) = Start.SolveSelection();

if (isExample is false)
{
    data = File.ReadAllLines("Day1/Part1/input.txt");
}
else if (input is not null)
{
    data = input.Split("\r\n");
}

SolvePart1();

void SolvePart1()
{
    var ordered = data.GroupBy(x => x).OrderByDescending(g => g.Count());
    var top3 = ordered.Take(3);

    int result = 1;

    int num1 = Parser.StringToInt(top3.ElementAt(0).Key);
    int num2 = Parser.StringToInt(top3.ElementAt(1).Key);
    int num3 = Parser.StringToInt(top3.ElementAt(2).Key);

    foreach(var num in top3)
    {
        Console.WriteLine($"Number {num.Key} appears {num.Count()} times");
        result *= Parser.StringToInt(num.Key);
    }

    Console.WriteLine($"The answer is: {num1} * {num2} * {num3} = {result}");
}


