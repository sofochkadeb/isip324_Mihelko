using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PR8.Models
{
    public class CarConfiguration : INotifyPropertyChanged
    {
        public System.Collections.Generic.List<CarModel> Models { get; set; } = CarCatalog.Models;
        public System.Collections.Generic.List<EngineOption> Engines { get; set; } = CarCatalog.Engines;

        public System.Collections.Generic.List<ColorOption> Colors { get; set; } = CarCatalog.Colors;
        public System.Collections.Generic.List<ExtraOption> Options { get; set; } = CarCatalog.ExtraOptions;

        //выбранная модель машины
        private CarModel _selectedModel;
        public CarModel SelectedModel
        {
            get => _selectedModel;
            set { _selectedModel = value; OnPropertyChanged(); UpdatePrices();}
        }

        //выбранный двигатель
        private EngineOption _selectedEngine;
        public EngineOption SelectedEngine
        {
            get => _selectedEngine;
            set { _selectedEngine = value; OnPropertyChanged(); UpdatePrices(); }
        }

        //выбранный цвет
        private ColorOption _selectedColor;
        public ColorOption SelectedColor
        {
            get => _selectedColor;
            set { _selectedColor = value; OnPropertyChanged(); UpdatePrices(); }
        }

        private System.Collections.ObjectModel.ObservableCollection<ExtraOption> _selectedOptions 
            = new System.Collections.ObjectModel.ObservableCollection<ExtraOption>();
        //коллекция выбранных опций
        public System.Collections.ObjectModel.ObservableCollection<ExtraOption> SelectedOptions
        {
            get { return _selectedOptions; }
            set
            {
                _selectedOptions = value;
                OnPropertyChanged();
                UpdatePrices();
            }
        }

        //параметры кредита
        private double _downPaymentPercent = 20; // по умолчанию 20%
        public double DownPaymentPercent
        {
            get => _downPaymentPercent;
            set { _downPaymentPercent = value; OnPropertyChanged(); UpdatePrices(); }
        }

        private int _loanTermMonths = 60; // По умолчанию 60 месяцев (5 лет)
        public int LoanTermMonths
        {
            get => _loanTermMonths;
            set { _loanTermMonths = value; OnPropertyChanged(); UpdatePrices(); }
        }

        //контактные данные покупателя
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }


        //расчеты
        //базовая цена
        public decimal BasePrice
        {
            get
            {
                if (SelectedModel != null)
                    return SelectedModel.BasePrice;
                else 
                    return 0;
            }
        }
        //доплата за двигатель
        public decimal EnginePrice
        {
            get
            {
                if (SelectedEngine != null)
                    return SelectedEngine.ExtraPrice;
                else
                    return 0;
            }
        }
        //доплата за цвет
        public decimal ColorPrice
        {
            get
            {
                if (SelectedColor != null)
                    return SelectedColor.ExtraPrice;
                else
                    return 0;
            }
        }
        //сумма доп опций
        public decimal OptionsPrice
        {
            get
            {
                decimal sum = 0;
                foreach (var option in Options)
                {
                    if (option.IsSelected)
                    {
                        sum = sum + option.Price;
                    }
                }
                return sum;
            }
        }
        //итоговая стоимость
        public decimal TotalPrice
        {
            get
            {
                return BasePrice + EnginePrice + ColorPrice + OptionsPrice;
            }
        }
        //сумма первоначального взноса
        public decimal DownPaymentAmount
        {
            get
            {
                return TotalPrice * (decimal)(DownPaymentPercent / 100.0);
            }
        }
        //сумма кредита
        public decimal CreditAmount
        {
            get
            {
                return TotalPrice - DownPaymentAmount;
            }
        }
        //ежемесячный платеж
        public decimal MonthlyPayment
        {
            get
            {
                if (LoanTermMonths <= 0)
                    return 0;
                decimal payment = (CreditAmount / LoanTermMonths) * 1.15m;
                return payment;
            }
        }

        //метод для автоматического обновления всех расчетов
        public void UpdatePrices()
        {
            OnPropertyChanged(nameof(BasePrice));
            OnPropertyChanged(nameof(EnginePrice));
            OnPropertyChanged(nameof(ColorPrice));
            OnPropertyChanged(nameof(OptionsPrice));
            OnPropertyChanged(nameof(TotalPrice));
            OnPropertyChanged(nameof(DownPaymentAmount));
            OnPropertyChanged(nameof(CreditAmount));
            OnPropertyChanged(nameof(MonthlyPayment));
            
        }

        //реализация интерфейса INotifyPropertyChanged (для уведомления интрефейса об изменении св-ва цены)
        //создание события с названием PropertyChanged
        public event PropertyChangedEventHandler PropertyChanged; 

        //когда цена меняется, вызываем этот метод и он передает название изм свойства
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            //передай экрану что такое то свойство поменялось
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
