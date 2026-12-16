using PR12;

namespace PR12.Models
{
    public class Enemy
    {
        public string Name { get; set; } = "";
        public int MaxHp { get; set; }
        public int Hp { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public string SpecialAbility { get; set; } = "";

        public double CritChance { get; set; }
        public bool IgnoresArmor { get; set; }
        public double FreezeChance { get; set; }

        public virtual int CalculateDamageTo(Player player)
        {
            int damage = Attack;

            if (CritChance > 0 && GameRandom.NextDouble() < CritChance)
            {
                damage *= 2;
                return damage;
            }

            if (IgnoresArmor)
                return damage;

            int blocked = player.Defense;
            damage -= blocked;
            if (damage < 1) damage = 1;
            return damage;
        }

        public virtual bool TryApplySpecial(Player player, out string effectText)
        {
            effectText = "";

            if (FreezeChance > 0 && GameRandom.NextDouble() < FreezeChance)
            {
                player.IsFrozen = true;
                effectText = Name + " замораживает игрока! Следующий ход будет пропущен.";
                return true;
            }

            return false;
        }
    }
}
