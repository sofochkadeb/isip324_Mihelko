namespace PR12.Models
{
    public class Item
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
    }

    public class Weapon : Item
    {
        public int Damage { get; set; }
    }

    public class Armor : Item
    {
        public int Defense { get; set; }
    }

    public class Potion : Item
    {
        public int HealAmount { get; set; }
    }
}