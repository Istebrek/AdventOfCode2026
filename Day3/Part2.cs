#:project ../Shared
using Aoc;

string[] data = Common.GetFileData("3");


SolvePart2();


void SolvePart2()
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

    HashSet<((int, int),(int, int),(int, int),(int, int))> treeSquares = [];

    int treeIndex = 0;
    foreach(var tree1 in treePositions)
    {
        var (row, col) = tree1;
        //Get same squares as part 1
        foreach(var tree2 in treePositions.Where(x => x.Item1 == row && x.Item2 > col))
        {
            int nextTreeCol = tree2.Item2;
            int distance = nextTreeCol - col;
            if (treePositions.Any(x => x.Item1 == row + distance && x.Item2 == col)
                && treePositions.Any(x => x.Item1 == row + distance && x.Item2 == nextTreeCol))
            {
                // Console.WriteLine($"Detta är samma rad: First tree: ({row}, {col}), Second tree: ({tree2.Item1}, {tree2.Item2}), Third tree: ({row + distance}, {col}), Fourth tree: ({row + distance}, {nextTreeCol})");
                squareCount++;
            }
        }

        //Get rotated squares
        foreach(var tree2 in treePositions.Skip(treeIndex+1))
        {
            int rowDistance = tree2.Item1 - row;
            int colDistance = tree2.Item2 - col;

            var tree3 = (row + colDistance, col + rowDistance);
            var tree4 = (tree2.Item1 + colDistance, tree2.Item2 + rowDistance);

            if (tree2.Item2 > col)
            {
                tree3 = (row + colDistance, col - rowDistance);
                tree4 = (tree2.Item1 + colDistance, tree2.Item2 - rowDistance);
            }
            var sorted = new[] { tree1, tree2, tree3, tree4 }
                .OrderBy(t => t)
                .ToArray();

            var key = (sorted[0], sorted[1], sorted[2], sorted[3]);
            if (col == tree2.Item2 || row == tree2.Item1 
                || treeSquares.Contains(key) || colDistance < 0 || rowDistance < 0)
            {
                continue;
            }


            if (treePositions.Exists(x => x == tree3) && treePositions.Exists(x => x == tree4) && !tree1.Equals(tree2) && !tree2.Equals(tree3) && !tree3.Equals(tree4) && !tree1.Equals(tree4))
            {
                // Console.WriteLine($"(Row, Col) First tree: ({row}, {col}), Second tree: ({tree2.Item1}, {tree2.Item2}), Third tree: ({tree3.Item1}, {tree3.Item2}), Fourth tree: ({tree4.Item1}, {tree4.Item2})");
                squareCount++;
                treeSquares.Add(key);
            }
        }
        treeIndex++;
    }

    Console.WriteLine($"Answer is: {squareCount} squares");
}