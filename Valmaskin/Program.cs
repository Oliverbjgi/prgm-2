
List<string> votes = [];
Dictionary<string, int> countedVotes = new();
countedVotes.Add("CJ Partiet", 0);
countedVotes.Add("Nixon Partiet", 0);
countedVotes.Add("Quetzel Quatylus partiet", 0);
countedVotes.Add("Oliver Partiet", 0);
countedVotes.Add("Stora Allsmäktiga Oliver Emperiet Partiet", 0);

while (true)
{
    int i = 1;
    foreach(var pair in countedVotes)
    {
        Console.WriteLine(i + ")" + pair.Key);
        i++;
    }
    

    string val = Console.ReadLine();
    if (val == "q")
    {
        break;
    }
    if (val != "1" && val != "2" && val != "3" && val != "4" && val != "5" && val != "q")
    {
        Console.WriteLine("skriv ett giltigt val");
        val = Console.ReadLine();
    }
        votes.Add(val);

    Console.Clear();
}


int SAOEP = 0;
for (int i = 0; i < votes.Count; i++)
{
    string röst = votes[i];

    if (röst == "5") countedVotes["Stora Allsmäktiga Oliver Emperiet Partiet"]++;

}
Console.ReadLine();