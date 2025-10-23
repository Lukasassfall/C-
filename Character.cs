namespace Dungeons;

//Ein Character ist eine Entität 
public class Character : Entity
{
    public ECharacterClass CharacterClass { get; set; }

    public ESpecies Species { get; set; }

    public Character()
    {
        Console.WriteLine("Created Character");
    }

    public Character(string name) : base(name)
    {
        
    }
    
    
}