using PR12;
using PR12.Models;

namespace PR12.Game
{
    public class BattleSystem
    {
        public int PlayerAttack(Player player, Enemy enemy, out string log)
        {
            int damage = player.AttackDamage - enemy.Defense;
            if (damage < 1) damage = 1;
            enemy.Hp -= damage;
            if (enemy.Hp < 0) enemy.Hp = 0;
            log = "Игрок атакует " + enemy.Name + " и наносит " + damage + " урона.";
            return damage;
        }

        public string PlayerDefend(Player player)
        {
            player.IsDefending = true;
            return "Игрок принимает защитную стойку.";
        }

        public int EnemyAttack(Enemy enemy, Player player, out string log)
        {
            if (player.IsDefending && GameRandom.NextDouble() < 0.4)
            {
                player.ResetTurnState();
                log = enemy.Name + " атакует, но игрок уклоняется!";
                return 0;
            }

            int rawDamage = enemy.CalculateDamageTo(player);

            if (player.IsDefending && !enemy.IgnoresArmor)
            {
                int blockPercent = GameRandom.Next(70, 101);
                int blocked = player.Defense * blockPercent / 100;
                rawDamage -= blocked;
                if (rawDamage < 1) rawDamage = 1;
            }

            player.TakeDamage(rawDamage);
            player.ResetTurnState();
            log = enemy.Name + " наносит игроку " + rawDamage + " урона.";
            return rawDamage;
        }

        public string CheckFreeze(Enemy enemy, Player player)
        {
            string effectText;
            if (enemy.TryApplySpecial(player, out effectText))
                return effectText;
            return "";
        }
    }
}
