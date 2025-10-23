namespace Warsim;

public class Province
{
    public string Name { get; set; }
    
    public EContinent Continent { get; set; }
    
    public int EconomicValue { get; set; }
    
    public EContinent EContinent { get; set; }

    public List<string> Neighbours { get; set; } = new();
    
    public List<Troop> Troops { get; set; } = new();
    
    //Konstructor var province = new Province()  (mit alt+enter und dann constructor )
    //                             KONSTRUKTOR                  

    public Province(string name)
    {
        Name = name;
    }

    public Province()
    {
    }
}