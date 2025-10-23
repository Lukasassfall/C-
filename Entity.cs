namespace Dungeons;

public class Entity
{
    public string Name { get; set; }
    public int  Strength{ get; set; }
    public int Intelligence { get; set; }
    //  beweglichkeit flink
    public int Dexterity { get; set; }

    //  Trefferpunkte
    public int Constitution { get; set; }
    // Weisheit
    public int Wisdom { get; set; }

    public Entity(string name)
    {
        Name = name;
    }

    
    public Entity()
    {
        Console.WriteLine("Created Entity");
    }
}