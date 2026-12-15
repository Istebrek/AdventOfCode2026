#:project ../Shared

using Aoc;

string data = Common.GetFileDataAsText("5");
List<int> reachableNumbers = [];

SolvePart2();

void SolvePart2()
{
    string[] buttons = data.Split(' ');

    foreach (string button in buttons)
    {
        int value = 0;
        value = Delegator(button, value);
        AddNewNumbers(value);
    }

    while (reachableNumbers.Count() < 10000)
    {
        int numCount = reachableNumbers.Count();
        for(int i = 0; i < numCount; i++)
        {
            foreach(string button in buttons)
            {
                int value = reachableNumbers[i];
                value = Delegator(button, value);
                AddNewNumbers(value);
            }
        }
        if (numCount == reachableNumbers.Count()) break;
    }

    long sum = reachableNumbers.Sum();

    Console.WriteLine($"accumulated: {sum}");
}

int Append(char newValue, int accumulatedValue)
{
    if (accumulatedValue.ToString().Count() == 4)
    {
        return accumulatedValue;
    }
    if (accumulatedValue == 0)
    {
        return int.Parse(newValue.ToString());
    }
    return int.Parse($"{accumulatedValue}" + newValue);
}

int Multiply(char newValue, int accumulatedValue)
{
    var value = accumulatedValue * int.Parse(newValue.ToString());
    if (value.ToString().Count() > 4)
    {
        return accumulatedValue;
    }
    return value;
}

int Divide (char newValue, int accumulatedValue)
{
    if (int.Parse(newValue.ToString()) == 0 || accumulatedValue == 0)
    {
        return 0;
    }
    decimal divided = accumulatedValue/int.Parse(newValue.ToString());
    return Convert.ToInt32(Math.Floor(divided));
}

int AtoB(char a, char b, int accumulatedValue)
{
    string replacedValue = accumulatedValue.ToString().Replace(a, b);
    while (replacedValue.ElementAt(0).Equals("0"))
    {
        replacedValue = replacedValue.Remove(0, 1);
    }
    return int.Parse(replacedValue);
}

int ToOctal(int value)
{
    int newValue = int.Parse(Convert.ToString(value, 8));
    if (newValue.ToString().Count() > 4) return value;
    return newValue;
}

int bksp(int value)
{
    string stringValue = value.ToString();

    if (stringValue.Count() == 1)
    {
        return 0;
    }

    return int.Parse(stringValue.Remove(stringValue.Count() - 1));
}

int Delegator(string button, int accumulatedValue)
{
    switch (button.Count())
    {
        case 3:
            return Append(button.ElementAt(1), accumulatedValue);
        case 4:
            return button.Contains('*')
                ? Multiply(button.ElementAt(2), accumulatedValue)
                : Divide(button.ElementAt(2), accumulatedValue);
        case 5:
            return ToOctal(accumulatedValue);
        case 6:
            return button.Equals("[bksp]")
                ? bksp(accumulatedValue)
                : AtoB(button.ElementAt(1), button.ElementAt(4), accumulatedValue);
        default:
            return accumulatedValue;
    }
}

void AddNewNumbers(int value)
{
    if (!reachableNumbers.Contains(value))
    {
        reachableNumbers.Add(value);
    }
}