using PR12;
using PR12.Models;

namespace PR12.Game
{
    public class LootSystem
    {
        public Item GenerateRandomLoot()
        {
            int roll = GameRandom.Next(3);
            if (roll == 0) return GenerateWeapon();
            if (roll == 1) return GenerateArmor();
            return GeneratePotion();
        }

        private Weapon GenerateWeapon()
        {
            Weapon[] weapons = new Weapon[]
            {
                new Weapon { Name = "Ржавый меч", Damage = 8, Description = "Старый, но острый" },
                new Weapon { Name = "Стальной клинок", Damage = 12, Description = "Надёжное оружие" },
                new Weapon { Name = "Огненный меч", Damage = 18, Description = "Пылает жаром" },
                new Weapon { Name = "Ледяной клинок", Damage = 15, Description = "Замораживает врагов" }
            };
            return weapons[GameRandom.Next(weapons.Length)];
        }

        private Armor GenerateArmor()
        {
            Armor[] armors = new Armor[]
            {
                new Armor { Name = "Кожаная броня", Defense = 3, Description = "Лёгкая защита" },
                new Armor { Name = "Кольчуга", Defense = 6, Description = "Средняя защита" },
                new Armor { Name = "Латы", Defense = 10, Description = "Тяжёлая броня" },
                new Armor { Name = "Мифриловая броня", Defense = 14, Description = "Лёгкая и прочная" }
            };
            return armors[GameRandom.Next(armors.Length)];
        }

        private Potion GeneratePotion()
        {
            return new Potion { Name = "Зелье здоровья", HealAmount = 999, Description = "Восстанавливает всё HP" };
        }
    }
}
