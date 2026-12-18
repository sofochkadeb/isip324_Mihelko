using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR12.Game;
using PR12.Models;
using System.IO;
using System.Windows.Media.Imaging;

namespace PR12.Pages
{
    public partial class GamePage : Page
    {
        private MainWindow _window;
        private GameEngine _engine = new GameEngine();

        public GamePage(MainWindow window)
        {
            InitializeComponent();
            _window = window;
            _engine.OnStateChanged += UpdateUI;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            _engine.StartNewGame();
        }

        private void UpdateUI()
        {
            // HP бар
            int hpPercent = (int)(_engine.Player.Hp * 300.0 / _engine.Player.MaxHp);
            if (hpPercent < 0) hpPercent = 0;
            if (hpPercent > 300) hpPercent = 300;
            HpBar.Width = hpPercent;
            TxtHp.Text = _engine.Player.Hp + "/" + _engine.Player.MaxHp;

            // Этаж и экипировка
            TxtFloor.Text = _engine.Player.Floor.ToString();
            TxtWeapon.Text = "⚔️ " + (_engine.Player.Weapon != null ? _engine.Player.Weapon.Name : "Кулаки") + " (" + _engine.Player.AttackDamage + ")";
            TxtArmor.Text = "🛡️ " + (_engine.Player.Armor != null ? _engine.Player.Armor.Name : "Нет") + " (" + _engine.Player.Defense + ")";

            // Лог
            int skipCount = Math.Max(0, _engine.EventLog.Count - 20);
            TxtLog.Text = string.Join("\n", _engine.EventLog.Skip(skipCount));

            // Сцена
            if (_engine.IsInBattle)
            {
                Enemy enemy = _engine.CurrentEnemy;
                if (enemy is Boss)
                    SetSceneImage("boss.png");
                else
                    SetSceneImage(GetEnemyImage(enemy.Name));
                TxtSceneName.Text = enemy.Name + (enemy is Boss ? " (БОСС)" : "");
                TxtSceneHp.Text = "HP: " + enemy.Hp + "/" + enemy.MaxHp;
                TxtSceneHp.Visibility = Visibility.Visible;

                BattleButtons.Visibility = Visibility.Visible;
                LootButtons.Visibility = Visibility.Collapsed;
                LootDescription.Visibility = Visibility.Collapsed;
            }
            else if (_engine.PendingLoot != null)
            {
                SetSceneImage("chest.png");
                TxtSceneName.Text = "Сундук открыт!";
                TxtSceneHp.Visibility = Visibility.Collapsed;

                BattleButtons.Visibility = Visibility.Collapsed;
                LootButtons.Visibility = Visibility.Visible;
                LootDescription.Visibility = Visibility.Visible;

                TxtLootName.Text = _engine.PendingLoot.Name;
                TxtLootDesc.Text = _engine.PendingLoot.Description;

                if (_engine.PendingLoot is Weapon)
                    TxtCurrentEquip.Text = "Текущее: " + (_engine.Player.Weapon != null ? _engine.Player.Weapon.Name : "нет") + " (урон " + _engine.Player.AttackDamage + ")";
                else if (_engine.PendingLoot is Armor)
                    TxtCurrentEquip.Text = "Текущая: " + (_engine.Player.Armor != null ? _engine.Player.Armor.Name : "нет") + " (защита " + _engine.Player.Defense + ")";
            }
            else
            {
                SetSceneImage("door.png");
                TxtSceneName.Text = "Следующий этаж...";
                TxtSceneHp.Visibility = Visibility.Collapsed;
                BattleButtons.Visibility = Visibility.Collapsed;
                LootButtons.Visibility = Visibility.Collapsed;
                LootDescription.Visibility = Visibility.Collapsed;
            }

            if (_engine.IsGameOver)
            {
                _window.NavigateToGameOver("Вы погибли на этаже " + _engine.Player.Floor + "!");
            }
        }

        private string GetEnemyImage(string name)
        {
            if (name == "Гоблин") return "goblin.png";
            if (name == "Скелет") return "skeleton.png";
            if (name == "Маг") return "mag.png";
            return "goblin.png";
        }

        private void BtnAttack_Click(object sender, RoutedEventArgs e) { _engine.PlayerAttack(); }
        private void BtnDefend_Click(object sender, RoutedEventArgs e) { _engine.PlayerDefend(); }
        private void BtnTakeLoot_Click(object sender, RoutedEventArgs e) { _engine.TakeLoot(); }
        private void BtnDiscardLoot_Click(object sender, RoutedEventArgs e) { _engine.DiscardLoot(); }

        private void SetSceneImage(string fileName)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", fileName);
            if (File.Exists(path))
            {
                ImgScene.Source = new BitmapImage(new Uri(path));
                ImgScene.Visibility = Visibility.Visible;
                TxtSceneEmoji.Visibility = Visibility.Collapsed;
            }
            else
            {
                ImgScene.Visibility = Visibility.Collapsed;
                TxtSceneEmoji.Visibility = Visibility.Visible;
            }
        }
    }
}