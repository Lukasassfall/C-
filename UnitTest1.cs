using Warsim;

namespace WarsimTest;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void TestProvince()
    {
        //Anliegen eines Objekts
        var germany = new Country(name: "Germany")
        {
            Provinces = [
                new Province(name: "Germany Province")
                {
                    Continent = EContinent.EUROPE,
                    Neighbours = ["Nordwestern Europe","France","Italy","Poland","Romania"],
                    Troops = [
                        new Troop()
                        {
                            TroopType = ETroopType.INFANTRY,
                            Designation = EDesignation.LAND_FORCE,
                            Attack = 1,
                            Defense = 2,
                            Cost = 3,
                            Amount = 3,
                            Move = 1
                        },
                        new Troop()
                        {
                            TroopType = ETroopType.TANK,
                            Designation = EDesignation.LAND_FORCE,
                            Attack = 3,
                            Defense = 3,
                            Amount = 2,
                            Cost = 6,
                            Move = 1
                            
                        }
                    ]
                }

            ]
        };

        Console.WriteLine(germany.Provinces[0].Continent);
        Assert.That(germany.Provinces[0].Troops.Count, Is.EqualTo(2));
    }
    
    
}