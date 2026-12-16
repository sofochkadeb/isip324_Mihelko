using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PR11.Pages
{
    public partial class BuilderPage : Page
    {
        private List<basepart_> _selectedParts = new List<basepart_>();
        private List<basepart_> _allParts = new List<basepart_>();
        private List<parttype_> _partTypes;
        private List<manufacturer_> _manufacturers;

        public BuilderPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            _partTypes = Core.Context.parttype_.ToList();
            _manufacturers = Core.Context.manufacturer_.ToList();

            CmbPartType.ItemsSource = _partTypes;
            CmbPartType.DisplayMemberPath = "name";
            CmbPartType.SelectedIndex = 0;

            var mfrList = new List<manufacturer_> { new manufacturer_ { id = 0, name = "Все" } };
            mfrList.AddRange(_manufacturers);
            CmbManufacturer.ItemsSource = mfrList;
            CmbManufacturer.DisplayMemberPath = "name";
            CmbManufacturer.SelectedIndex = 0;

            LoadParts();
        }

        private void LoadParts()
        {
            var query = Core.Context.basepart_.AsEnumerable();

            if (CmbPartType.SelectedItem is parttype_ selectedType)
                query = query.Where(p => p.parttypeid == selectedType.id);

            string searchText = TxtSearch.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(searchText))
                query = query.Where(p => p.name.ToLower().Contains(searchText));

            if (CmbManufacturer.SelectedItem is manufacturer_ selectedMfr && selectedMfr.id > 0)
                query = query.Where(p => p.manufacturerid == selectedMfr.id);

            _allParts = query.ToList();
            PartsList.ItemsSource = _allParts;
        }

        private void CmbPartType_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadParts();
        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => LoadParts();
        private void CmbManufacturer_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadParts();

        private void Part_Click(object sender, MouseButtonEventArgs e)
        {
            var part = (sender as Border)?.Tag as basepart_;
            if (part == null) return;

            var existing = _selectedParts.FirstOrDefault(p => p.parttypeid == part.parttypeid);
            if (existing != null)
                _selectedParts.Remove(existing);

            _selectedParts.Add(part);
            UpdateSelectedView();
        }

        private void RemovePart_Click(object sender, RoutedEventArgs e)
        {
            var part = (sender as Button)?.Tag as basepart_;
            if (part != null)
            {
                _selectedParts.Remove(part);
                UpdateSelectedView();
            }
        }

        private void UpdateSelectedView()
        {
            SelectedPartsList.ItemsSource = null;
            SelectedPartsList.ItemsSource = _selectedParts.ToList();

            decimal total = _selectedParts.Sum(p => p.price);
            TxtTotalPrice.Text = $"{total:F2} ₽";

            var errors = CompatibilityChecker.CheckCompatibility(_selectedParts);
            if (errors.Count > 0)
            {
                ErrorsList.ItemsSource = errors;
                ErrorsList.Visibility = Visibility.Visible;
            }
            else
            {
                ErrorsList.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string name = TxtAssemblyName.Text.Trim();
            string author = TxtAuthor.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(author))
            {
                MessageBox.Show("Заполните название сборки и имя автора!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedParts.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одно комплектующее!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var errors = CompatibilityChecker.CheckCompatibility(_selectedParts);
            if (errors.Count > 0)
            {
                var result = MessageBox.Show(
                    $"Обнаружены проблемы совместимости:\n{string.Join("\n", errors)}\n\nВсё равно сохранить?",
                    "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result != MessageBoxResult.Yes) return;
            }

            var asm = new assembly_ { name = name, author = author };
            Core.Context.assembly_.Add(asm);
            Core.Context.SaveChanges();

            foreach (var part in _selectedParts)
            {
                Core.Context.partassembly_.Add(new partassembly_
                {
                    partid = part.id,
                    assemblyid = asm.id
                });
            }
            Core.Context.SaveChanges();

            MessageBox.Show($"Сборка '{name}' сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            _selectedParts.Clear();
            TxtAssemblyName.Text = "";
            TxtAuthor.Text = "";
            UpdateSelectedView();
        }
    }
}
