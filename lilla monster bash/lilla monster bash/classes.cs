using System.Reflection.Metadata.Ecma335;

class Wretch
{
    public int HitPoints = Random.Shared.Next(100,301);
    public string Name = "Wretch";
    public int Damage = 10;

    public Wretch()
    {
        Damage += Random.Shared.Next(1,10);
    }
}

class Villager
{
    public int HitPoints = 100;
    public string Name = "Stupid Human";
    public int Damage = 20;
}