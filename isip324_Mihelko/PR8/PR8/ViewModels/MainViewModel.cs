using PR8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR8.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public CarConfiguration Configuration { get; set; }
        private int _currentStep;
        public int CurrentStep
        {
            get => _currentStep;
            set { _currentStep = value; OnPropertyChanged(); }
        }
        public double ProgressValue
        {
            get
            {
                return (CurrentStep / 5.0) * 100.0;
            }
        }
        private ViewModelBase _currentStepView;
        public ViewModelBase CurrentStepView
        {
            get => _currentStepView;
            set { _currentStepView = value; OnPropertyChanged(); }
        }

        public RelayCommand NextCommand { get; set; }
        public RelayCommand BackCommand { get; set; }

        public MainViewModel()
        {
            Configuration = new CarConfiguration();
            CurrentStep = 1;
            NextCommand = new RelayCommand(Next);
            BackCommand = new RelayCommand(Back, CanGoBack);
        }

        private void Next()
        {
            if (CurrentStep < 5)
            {
                CurrentStep++;
            }
        }
        private void Back()
        {
            if (CurrentStep > 1)
            {
                CurrentStep--;
            }
        }
        private bool CanGoBack()
        {
            if (CurrentStep > 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
