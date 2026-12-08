#:project ../Shared
using Aoc;

string[] data = Common.GetFileData("3");


SolvePart1();


void SolvePart1()
{
    int rowIndex = 0;
    int squareCount = 0;

    List<(int, int)> treePositions = [];

    foreach (var row in data)
    {
        int charIndex = 0;
        foreach(char position in row)
        {
            if (position is '#')
            {
                treePositions.Add((rowIndex, charIndex));
            }
            charIndex++;
        }
        rowIndex++;
    }


    data = [];
    foreach(var (row, col) in treePositions)
    {
        foreach(var tree in treePositions.Where(x => x.Item1 == row && x.Item2 > col))
        {
            int nextTreeCol = tree.Item2;

            int distance = nextTreeCol - col;
            foreach(var nextRow in treePositions.Where(x => x.Item1 == row + distance && x.Item2 == col))
            {
                if (treePositions.Any(x => x.Item1 == nextRow.Item1 && x.Item2 == nextTreeCol))
                {
                    squareCount++;
                }
            }
        }
    }

    Console.WriteLine($"Answer is: {squareCount} squares");
}