using PR8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR8.ViewModels
{
    public class Step4ViewModel : ViewModelBase
    {
        public CarConfiguration Configuration { get; set; }

        public Step4ViewModel(CarConfiguration config)
        {
            Configuration = config;
        }
    }
}
