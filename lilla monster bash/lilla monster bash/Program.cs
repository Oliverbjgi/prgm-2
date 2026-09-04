Wretch w = new();
Villager v = new();
while (w.HitPoints >= 1 && v.HitPoints >= 1)
{

    string choice;
    Console.WriteLine($"Hi {v.Name} you need to fight\n");
    Console.WriteLine($"This is your opponent {w.Name} fight now");
    Console.WriteLine("Attack or special life repel steal technique");
    Console.WriteLine("1. Attack\n2. Special life repel steal technique");
    choice = Console.ReadLine();
    while (choice != "1" && choice != "2")
    {
        Console.WriteLine("Write 1 or 2");
        choice = Console.ReadLine();
    }
    if (choice == "1")
    {
        Console.WriteLine("ATTACK");
        Console.WriteLine($"{w.Name} took {v.Damage} Damage");
        w.HitPoints -= v.Damage;
    }
    if (choice == "2")
    {
        Console.WriteLine("SUPER SPECIAL LIFE REPEL STEAL TECHNIQUE");
        Console.WriteLine($"{v.Name} repels and heals for {w.Damage}");
        v.HitPoints += w.Damage * 2;
    }
    Console.WriteLine($"Wretch attacks and deals {w.Damage}");
    v.HitPoints -= w.Damage;
}
Console.WriteLine("You win or lose");
Console.ReadLine();