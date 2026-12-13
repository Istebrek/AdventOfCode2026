#:project ../Shared
using Aoc;

string[] dataRows = Common.GetFileData("4");
string data = "";
int instructionCount = 0;
var letters = new List<char>();

SolvePart2();


void SolvePart2()
{
    foreach(var row in dataRows)
    {
        data = data + row;
    }
    int dataCount = data.Count();
    letters = data.Distinct().ToList();
    letters.Remove('?');

    for (int i = letters.Count(); i < dataCount; i++)
    {
        List<string> rows = [];
        string dataCopy = data;
        while (!string.IsNullOrEmpty(dataCopy))
        {
            if (dataCopy.Count() <= i)
            {
                rows.Add(dataCopy.Substring(0, dataCopy.Count() - 1));
                dataCopy = dataCopy.Remove(0, dataCopy.Count() - 1);
                break;
            }
            rows.Add(dataCopy.Substring(0, i));
            dataCopy = dataCopy.Remove(0, i);
        }

        bool match = StackRows(rows);

        if (match)
        {
            instructionCount = i;
            Console.WriteLine($"Answer is: {instructionCount} instructions");
            break;
        }
    }
}

bool StackRows(List<string> rows)
{
    string suggestedInstruction = rows[0];
    foreach (var row in rows)
    {
        int index = 0;
        foreach (char color in row)
        {
            if (!color.Equals('?') && !suggestedInstruction.ElementAt(index).Equals('?') && !suggestedInstruction.ElementAt(index).Equals(color))
            {
                return false;
            }
            if (!color.Equals('?') && suggestedInstruction.ElementAt(index).Equals('?'))
            {
                suggestedInstruction.Remove(index, 1);
                suggestedInstruction.Insert(index, color.ToString());
            }
            index++;
        }
    }
    return true;
}