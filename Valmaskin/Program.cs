
List<string> votes = [];
while (true)
{

    Console.WriteLine("vilket parti vill du rösta på\n");
    Console.WriteLine("1. CJ Partiet\n");
    Console.WriteLine("2. Nixon Partiet\n");
    Console.WriteLine("3. Quetzel Quatylus partiet\n");
    Console.WriteLine("4. Oliver Partiet\n");
    Console.ForegroundColor = ConsoleColor.DarkRed;
    Console.WriteLine("5. Stora Allsmäktiga Oliver Emperiet Partiet\n");
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Stäng röstning = q");

    string val = Console.ReadLine();
if (val == "q")
    {
        break;
    }
    votes.Add(val);

    Console.Clear();
}
int "1" = 0;
for (int i = 0; i < votes.Count; i++)
{
    string röst = votes[i];
if(röst== "1")
    {
        SAOEP ++;
    }

}
Console.WriteLine("");