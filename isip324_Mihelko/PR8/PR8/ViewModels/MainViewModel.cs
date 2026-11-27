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
                return ((CurrentStep - 1) / 4.0) * 100.0;
            }
            set { }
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

            //эта строчка связывает главный мозг с первым экраном
            CurrentStepView = new Step1ViewModel(Configuration);
        }

        private void Next()
        {
            if (CurrentStep ==1)
            {
                CurrentStep=2;
                CurrentStepView= new Step2ViewModel(Configuration);
            }
            else if (CurrentStep == 2)
            {
                CurrentStep = 3;
                CurrentStepView = new Step3ViewModel(Configuration);
            }
            else if (CurrentStep == 3)
            {
                CurrentStep = 4;
                CurrentStepView = new Step4ViewModel(Configuration);
            }
            else if (CurrentStep == 4)
            {
                CurrentStep = 5;
                CurrentStepView = new Step5ViewModel(Configuration);
            }
        }
        private void Back()
        {
            if (CurrentStep ==2)
            {
                CurrentStep=1;
                CurrentStepView = new Step1ViewModel(Configuration);
            }
            else if(CurrentStep == 3)
            {
                CurrentStep = 2;
                CurrentStepView=new Step2ViewModel(Configuration);
            }
            else if (CurrentStep == 4)
            {
                CurrentStep = 3;
                CurrentStepView = new Step3ViewModel(Configuration);
            }
            else if (CurrentStep == 5)
            {
                // Проверяем, заполнены ли хоть какие-то данные
                bool hasData = !string.IsNullOrWhiteSpace(Configuration.CustomerName) ||
                               !string.IsNullOrWhiteSpace(Configuration.Phone) ||
                               !string.IsNullOrWhiteSpace(Configuration.Email);
                if (hasData)
                {
                    // Показываем окошко с вопросом
                    var result = System.Windows.MessageBox.Show(
                        "Вы ввели контактные данные. Если вы вернетесь назад, они будут потеряны. Вы уверены?",
                        "Потеря данных",
                        System.Windows.MessageBoxButton.YesNo,
                        System.Windows.MessageBoxImage.Warning);

                    if (result == System.Windows.MessageBoxResult.Yes)
                    {
                        CurrentStep = 4;
                        CurrentStepView = new Step4ViewModel(Configuration);
                    }
                }
                else
                {
                    CurrentStep = 4;
                    CurrentStepView = new Step4ViewModel(Configuration);
                }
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
        public string NextButtonText
        {
            get
            {
                if (CurrentStep == 5)
                    return "Оформить заявку";
                else
                    return "Далее";
            }
        }
    }
}
