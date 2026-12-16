using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PR11.Pages
{
    public partial class AssembliesPage : Page
    {
        public AssembliesPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var assemblies = Core.Context.assembly_
                .Include(a => a.partassembly_.Select(pa => pa.basepart_))
                .OrderByDescending(a => a.id)
                .ToList();
            AssembliesList.ItemsSource = assemblies;
        }
    }
}
