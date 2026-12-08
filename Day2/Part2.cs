#:project ../Shared
using Aoc;

string data = Common.GetFileDataAsText("2");

int steps = 0;

string order = "rvbgyo";

char currentPosition = 'r';

var rearrangedData = string.Concat(data.OrderBy(x => order.IndexOf(x)));

Console.WriteLine(rearrangedData);

SolvePart2();

void SolvePart2()
{
    foreach (char instruction in rearrangedData)
    {
        switch (currentPosition)
        {
            case 'r':
                NextStepForR(instruction);
                currentPosition = instruction;
                break;
            case 'o':
                NextStepForO(instruction);
                currentPosition = instruction;
                break;
            case 'y':
                NextStepForY(instruction);
                currentPosition = instruction;
                break;
            case 'g':
                NextStepForG(instruction);
                currentPosition = instruction;
                break;
            case 'b':
                NextStepForB(instruction);
                currentPosition = instruction;
                break;
            case 'v':
                NextStepForV(instruction);
                currentPosition = instruction;
                break;
        }
    }

    Console.WriteLine($"Answer is: {steps} steps");
}




void NextStepForR(char instruction)
{
    switch (instruction)
    {
        case 'r':
            steps += 6;
            break;
        case 'o':
            steps += 1;
            break;
        case 'y':
            steps += 2;
            break;
        case 'g':
            steps += 3;
            break;
        case 'b':
            steps += 4;
            break;
        case 'v':
            steps += 5;
            break;
    }
}

void NextStepForO(char instruction)
{
    switch (instruction)
    {
        case 'o':
            steps += 6;
            break;
        case 'y':
            steps += 1;
            break;
        case 'g':
            steps += 2;
            break;
        case 'b':
            steps += 3;
            break;
        case 'v':
            steps += 4;
            break;
        case 'r':
            steps += 5;
            break;
    }
}

void NextStepForY(char instruction)
{
    switch (instruction)
    {
        case 'y':
            steps += 6;
            break;
        case 'g':
            steps += 1;
            break;
        case 'b':
            steps += 2;
            break;
        case 'v':
            steps += 3;
            break;
        case 'r':
            steps += 4;
            break;
        case 'o':
            steps += 5;
            break;
    }
}

void NextStepForG(char instruction)
{
    switch (instruction)
    {
        case 'g':
            steps += 6;
            break;
        case 'b':
            steps += 1;
            break;
        case 'v':
            steps += 2;
            break;
        case 'r':
            steps += 3;
            break;
        case 'o':
            steps += 4;
            break;
        case 'y':
            steps += 5;
            break;
    }
}

void NextStepForB(char instruction)
{
    switch (instruction)
    {
        case 'b':
            steps += 6;
            break;
        case 'v':
            steps += 1;
            break;
        case 'r':
            steps += 2;
            break;
        case 'o':
            steps += 3;
            break;
        case 'y':
            steps += 4;
            break;
        case 'g':
            steps += 5;
            break;
    }
}

void NextStepForV(char instruction)
{
    switch (instruction)
    {
        case 'v':
            steps += 6;
            break;
        case 'r':
            steps += 1;
            break;
        case 'o':
            steps += 2;
            break;
        case 'y':
            steps += 3;
            break;
        case 'g':
            steps += 4;
            break;
        case 'b':
            steps += 5;
            break;
    }
}

