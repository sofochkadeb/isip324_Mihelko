namespace PR12.Models
{
    public class Boss : Enemy
    {
        public string Race { get; set; } = "";
        public double HpMultiplier { get; set; }
        public double AttackMultiplier { get; set; }
        public double DefenseMultiplier { get; set; }
        public string ExtraFeature { get; set; } = "";

        public Boss(Enemy baseEnemy, string bossName, string race,
                    double hpMult, double atkMult, double defMult,
                    string feature, double critChance, double freezeChance)
        {
            // Сначала сохраняем множители
            HpMultiplier = hpMult;
            AttackMultiplier = atkMult;
            DefenseMultiplier = defMult;
            ExtraFeature = feature;

            // Теперь можно считать
            Name = bossName;
            Race = race;
            MaxHp = (int)(baseEnemy.MaxHp * hpMult);
            Hp = MaxHp;
            Attack = (int)(baseEnemy.Attack * atkMult);
            Defense = (int)(baseEnemy.Defense * defMult);

            // Особые способности наследуем от базового врага
            IgnoresArmor = baseEnemy.IgnoresArmor;
            // Базовый крит + бонус босса
            CritChance = baseEnemy.CritChance + critChance;
            // Базовая заморозка + бонус босса
            FreezeChance = baseEnemy.FreezeChance + freezeChance;

            SpecialAbility = baseEnemy.SpecialAbility + " | " + feature;
        }
    }
}
