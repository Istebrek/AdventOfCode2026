bool running = true;


string selectedDay = "";
string selectedPart = "";

while (running)
{
    SelectDay();
    SelectPart();
    CheckCompletion();
}


void SelectDay()
{
    Console.WriteLine("Select Day (1-12)");
    ExitMessage();
    selectedDay = Console.ReadLine() ?? "1";
    ValidateDay(selectedDay);
}

void SelectPart()
{
    Console.WriteLine("Select Part (1 or 2)");
    ExitMessage();
    selectedPart = Console.ReadLine() ?? "1";
    ValidatePart(selectedPart);
}


void ValidateDay(string selectedDay)
{
    Stop(selectedDay);
    Console.Clear();
    if (int.TryParse(selectedDay, out int dayNum))
    {
        if (dayNum > 0 && dayNum < 13)
        {
            return;
        }
    }
    InvalidInput();
    SelectDay();
}

void ValidatePart(string selectedPart)
{
    Stop(selectedPart);
    Console.Clear();
    if (int.TryParse(selectedPart, out int partNum))
    {
        if (partNum == 1 || partNum == 2)
        {
            return;
        }
    }
    InvalidInput();
    SelectPart();
}


void CheckCompletion()
{
    Console.Clear();
    string fileName = $"Day{selectedDay}/Part{selectedPart}/Part{selectedPart}.cs";
    if (File.Exists(fileName))
    {
        var process = System.Diagnostics.Process.Start("dotnet", fileName);
        process.WaitForExit();
        return;
    }
    Console.WriteLine($"The problem for Part {selectedPart} of Day {selectedDay} is not solved yet.");
}



void InvalidInput()
{
    Console.WriteLine("Invalid input");
}


void Stop(string pressedKey)
{
    if (pressedKey.Equals("x", StringComparison.CurrentCultureIgnoreCase))
    {
        Environment.Exit(0);
    }
}


void ExitMessage()
{
    Console.WriteLine("Press X to Exit");
}