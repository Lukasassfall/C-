namespace Warsim;

public class Troop
{
    public ETroopType TroopType { get; set; }
    public EDesignation Designation { get; set; }

    public int Cost { get; set; }
    public int Attack {get; set;}
    public int Defense {get; set;}
    public int Move {get; set;}
    public int Amount { get; set; }
}