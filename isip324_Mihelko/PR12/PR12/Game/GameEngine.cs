using System.Collections.Generic;
using PR12.Models;

namespace PR12.Game
{
    public class GameEngine
    {
        public Player Player = new Player();
        public Enemy CurrentEnemy;
        public List<string> EventLog = new List<string>();
        public bool IsGameOver { get { return Player.Hp <= 0; } }
        public bool IsInBattle { get { return CurrentEnemy != null; } }
        public Item PendingLoot;

        private BattleSystem _battle = new BattleSystem();
        private LootSystem _loot = new LootSystem();
        private FloorGenerator _floor = new FloorGenerator();

        public event System.Action OnStateChanged;

        public void StartNewGame()
        {
            Player.Hp = Player.MaxHp;
            Player.Floor = 1;
            Player.Weapon = null;
            Player.Armor = null;
            Player.IsFrozen = false;
            EventLog.Clear();
            CurrentEnemy = null;
            PendingLoot = null;
            Log("Новая игра началась!");
            NextTurn();
        }

        public void NextTurn()
        {
            if (IsGameOver) return;

            Player.ResetTurnState();

            // Заморозка работает ТОЛЬКО если есть живой враг
            if (Player.IsFrozen && CurrentEnemy != null)
            {
                Log("❄️ Игрок заморожен и пропускает ход!");
                Player.IsFrozen = false;
                string log;
                _battle.EnemyAttack(CurrentEnemy, Player, out log);
                Log(log);
                if (Player.Hp <= 0) Log("💀 Игрок погиб!");
                if (OnStateChanged != null) OnStateChanged();
                return;
            }

            // Если врага нет — заморозка не имеет смысла, сбрасываем
            Player.IsFrozen = false;

            Enemy enemy;
            FloorGenerator.FloorEvent eventType = _floor.Generate(Player.Floor, out enemy);

            if (eventType == FloorGenerator.FloorEvent.Enemy)
            {
                CurrentEnemy = enemy;
                Log("⚔️ Этаж " + Player.Floor + ": появляется " + enemy.Name + " (HP: " + enemy.Hp + ")!");
            }
            else if (eventType == FloorGenerator.FloorEvent.Boss)
            {
                CurrentEnemy = enemy;
                Log("👹 Этаж " + Player.Floor + ": БОСС " + enemy.Name + " (HP: " + enemy.Hp + ")!");
            }
            else
            {
                CurrentEnemy = null;
                OpenChest();
            }

            if (OnStateChanged != null) OnStateChanged();
        }

        private void OpenChest()
        {
            PendingLoot = _loot.GenerateRandomLoot();
            Log("Этаж " + Player.Floor + ": найден сундук! Внутри: " + PendingLoot.Name);

            if (PendingLoot is Potion)
            {
                Potion potion = (Potion)PendingLoot;
                Player.Heal(potion.HealAmount);
                Log("💚 Зелье восстанавливает HP до " + Player.Hp + "/" + Player.MaxHp + "!");
                PendingLoot = null;
                Player.Floor++;
                NextTurn();
            }
        }

        public void PlayerAttack()
        {
            if (CurrentEnemy == null) return;

            string log;
            _battle.PlayerAttack(Player, CurrentEnemy, out log);
            Log(log);

            if (CurrentEnemy.Hp <= 0)
            {
                Log("✅ " + CurrentEnemy.Name + " повержен!");
                CurrentEnemy = null;
                Player.Floor++;
                NextTurn();
            }
            else
            {
                EnemyTurn();
            }
            if (OnStateChanged != null) OnStateChanged();
        }

        public void PlayerDefend()
        {
            if (CurrentEnemy == null) return;

            Log(_battle.PlayerDefend(Player));
            EnemyTurn();
            if (OnStateChanged != null) OnStateChanged();
        }

        private void EnemyTurn()
        {
            if (CurrentEnemy == null) return;

            string log;
            _battle.EnemyAttack(CurrentEnemy, Player, out log);
            Log(log);

            string freezeLog = _battle.CheckFreeze(CurrentEnemy, Player);
            if (freezeLog != "")
            {
                Log(freezeLog);
                // Игрок заморожен — сразу переходим к следующему ходу
                Player.Floor++;
                NextTurn();
                return;
            }

            if (Player.Hp <= 0) Log("💀 Игрок погиб! Игра окончена.");
        }

        public void TakeLoot()
        {
            if (PendingLoot == null) return;

            if (PendingLoot is Weapon)
            {
                Weapon newWeapon = (Weapon)PendingLoot;
                if (Player.Weapon != null)
                    Log("Старое оружие (" + Player.Weapon.Name + ", урон " + Player.Weapon.Damage + ") выброшено.");
                Player.Weapon = newWeapon;
                Log("Экипировано: " + newWeapon.Name + " (урон " + newWeapon.Damage + ")");
            }
            else if (PendingLoot is Armor)
            {
                Armor newArmor = (Armor)PendingLoot;
                if (Player.Armor != null)
                    Log("Старая броня (" + Player.Armor.Name + ", защита " + Player.Armor.Defense + ") выброшена.");
                Player.Armor = newArmor;
                Log("Экипировано: " + newArmor.Name + " (защита " + newArmor.Defense + ")");
            }

            PendingLoot = null;
            Player.Floor++;
            NextTurn();
        }

        public void DiscardLoot()
        {
            if (PendingLoot == null) return;
            Log(PendingLoot.Name + " выброшен.");
            PendingLoot = null;
            Player.Floor++;
            NextTurn();
        }

        private void Log(string message)
        {
            EventLog.Add(message);
        }
    }
}
