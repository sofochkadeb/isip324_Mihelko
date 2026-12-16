using PR12.Models;

namespace PR12.Game
{
    public class FloorGenerator
    {
        public enum FloorEvent { Enemy, Chest, Boss }

        public FloorEvent Generate(int floor, out Enemy enemy)
        {
            if (floor % 10 == 0)
            {
                enemy = GenerateBoss();
                return FloorEvent.Boss;
            }

            if (GameRandom.Next(2) == 0)
            {
                enemy = GenerateEnemy();
                return FloorEvent.Enemy;
            }

            enemy = null;
            return FloorEvent.Chest;
        }

        private Enemy GenerateEnemy()
        {
            int roll = GameRandom.Next(3);
            if (roll == 0)
                return new Enemy { Name = "Гоблин", MaxHp = 30, Hp = 30, Attack = 12, Defense = 3, SpecialAbility = "Крит 20%", CritChance = 0.2 };
            if (roll == 1)
                return new Enemy { Name = "Скелет", MaxHp = 40, Hp = 40, Attack = 10, Defense = 5, SpecialAbility = "Игнорирует броню", IgnoresArmor = true };
            return new Enemy { Name = "Маг", MaxHp = 25, Hp = 25, Attack = 15, Defense = 2, SpecialAbility = "Заморозка 15%", FreezeChance = 0.15 };
        }

        private Boss GenerateBoss()
        {
            Enemy baseEnemy = GenerateEnemy();
            int roll = GameRandom.Next(4);

            // Определяем расу по базовому врагу
            string race;
            if (baseEnemy.Name == "Гоблин") race = "Гоблин";
            else if (baseEnemy.Name == "Скелет") race = "Скелет";
            else race = "Маг";

            if (roll == 0)
                return new Boss(baseEnemy, "ВВГ", race, 2.0, 1.5, 1.2, "+10% к шансу крита", 0.10, 0.0);
            if (roll == 1)
                return new Boss(baseEnemy, "Ковальский", race, 2.5, 1.3, 1.4, "—", 0.0, 0.0);
            if (roll == 2)
                return new Boss(baseEnemy, "Архимаг C++", race, 1.8, 1.6, 1.1, "+10% к шансу заморозки", 0.0, 0.10);
            return new Boss(baseEnemy, "Пестов C--", race, 1.3, 1.8, 0.6, "+15% шанс заморозки", 0.0, 0.15);
        }
    }
}
