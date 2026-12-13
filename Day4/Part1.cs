#:project ../Shared
using Aoc;

string[] data = Common.GetFileData("4");
int instructionCount = 0;
var letters = new List<char>();

SolvePart1();


void SolvePart1()
{

    foreach (var row in data)
    {
        letters = row.Distinct().ToList();
        if (!letters.Contains('?'))
        {
            bool match = PrintPattern(row, true);
            if (!match)
            {
                string reverseCode = Reverse(row);
                match = FindInstructionCount(row.Count(), reverseCode);
                if (!match) instructionCount += row.Count();
            }
            continue;
        }
        letters.Remove('?');
        if (letters.Count() <= 1)
        {
            PrintInstructions(letters.ToArray(), row);
            continue;
        }

        PrintPattern(row, false);
    }

    Console.WriteLine($"Answer is: {instructionCount} instructions");
}

void PrintInstructions(char[] letters, string barCode)
{
    if (letters.Count() <= 1)
    {
        // Console.WriteLine($"Row: {barCode} +1");
        instructionCount++;
    }
}

bool PrintPattern(string barCode, bool isComplete)
{
    int rowLength = barCode.Count();
    if (isComplete)
    {
        for (int x = letters.Count(); x <= rowLength; x++)
        {
            string suggestedCode = "";
            string instruction = barCode.Substring(0, x);
            instruction = ChangeSuggested(instruction, barCode);
            if (instruction == "") continue;
            while (suggestedCode.Count() < rowLength)
            {
                suggestedCode += instruction;
            }
            suggestedCode = suggestedCode.Substring(0, rowLength);
            bool match = MatchCode(suggestedCode, barCode);
            if (match)
            {
                // Console.WriteLine($"Row: {barCode} +{x}");
                instructionCount += x;
                return true;
            }
        }
    }
    else
    {
        var matched = FindInstructionCount(rowLength, barCode);
        if (!matched)
        {
            string reverseCode = Reverse(barCode);
            matched = FindInstructionCount(rowLength, reverseCode);
            if (!matched) instructionCount += rowLength;

        }
        if (matched)
        {
            return true;
        }
    }
    // Console.WriteLine($"Did not break, barcode: {barCode}");
    return false;
}

bool MatchCode(string suggested, string actual)
{
    bool isMatching = true;
    int index = 0;
    foreach (char original in actual)
    {
        if (original != '?')
        {
            isMatching = suggested.ElementAt(index).Equals(original) || suggested.ElementAt(index).Equals('?');
        }
        if (isMatching == false)
        {
            return isMatching;
        }
        index++;
    }
    return isMatching;
}

string ChangeSuggested(string suggestedInstruction, string barCode)
{
    int index = 0;
    foreach (char original in barCode)
    {
        if (index == suggestedInstruction.Count())
        {
            index = 0;
        }
        if (original != '?')
        {
            if (suggestedInstruction.ElementAt(index).Equals('?'))
            {
                suggestedInstruction = suggestedInstruction.Remove(index, 1);
                suggestedInstruction = suggestedInstruction.Insert(index, original.ToString());
            } 
            else if (!suggestedInstruction.ElementAt(index).Equals(original))
            {
                return "";
            }
        }
        index++;
    }
    return suggestedInstruction;
}

// Source - https://stackoverflow.com/a/228062
// Posted by Sam Saffron, modified by community. See post 'Timeline' for change history
// Retrieved 2026-12-12, License - CC BY-SA 3.0

string Reverse(string text)
{
    // if (text == null) return null;

    // this was posted by petebob as well 
    char[] array = text.ToCharArray();
    Array.Reverse(array);
    return new String(array);
}

bool FindInstructionCount(int rowLength, string barCode)
{
    for (int i = letters.Count; i < rowLength; i++)
    {
        for (int start = 0; start <= rowLength - i; start++)
        {
            string suggestedCode = "";
            string instruction = barCode.Substring(start, i);
            instruction = ChangeSuggested(instruction, barCode);
            if (instruction == "") continue;
            while (suggestedCode.Count() < rowLength)
            {
                suggestedCode += instruction;
            }

            suggestedCode = suggestedCode.Substring(0, rowLength);
            bool match = MatchCode(suggestedCode, barCode);

            if (match)
            {
                // Console.WriteLine($"Row: {barCode} +{i}");
                instructionCount += i;
                return match;
            }
        }
    }
    return false;
}