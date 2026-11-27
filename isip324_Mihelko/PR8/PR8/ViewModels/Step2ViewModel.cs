using PR8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR8.ViewModels
{
    public class Step2ViewModel : ViewModelBase
    {
        public CarConfiguration Configuration { get; set; }

        public Step2ViewModel(CarConfiguration config)
        {
            Configuration = config;
        }
    }
}
