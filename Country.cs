namespace Warsim;

public class Country
{
  public string Name { get; set; }
  public List<Province> Provinces { get; set; } = new();

  
  public Country()
  {
    
  }

  public Country(string name)
  {
    Name = name;
  }
  
  
}