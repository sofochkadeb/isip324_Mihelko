namespace PR12.Models
{
    public class Player
    {
        public int MaxHp { get; set; } = 100;
        public int Hp { get; set; } = 100;
        public Weapon Weapon { get; set; }
        public Armor Armor { get; set; }
        public int Floor { get; set; } = 1;
        public bool IsDefending { get; set; }
        public bool IsFrozen { get; set; }

        public int Defense { get { return Armor != null ? Armor.Defense : 0; } }
        public int AttackDamage { get { return Weapon != null ? Weapon.Damage : 5; } }

        public void TakeDamage(int damage)
        {
            Hp -= damage;
            if (Hp < 0) Hp = 0;
        }

        public void Heal(int amount)
        {
            Hp += amount;
            if (Hp > MaxHp) Hp = MaxHp;
        }

        public void ResetTurnState()
        {
            IsDefending = false;
        }
    }
}
