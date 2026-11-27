using PR8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR8.ViewModels
{
    public class Step5ViewModel : ViewModelBase
    {
        public CarConfiguration Configuration { get; set; }

        public Step5ViewModel(CarConfiguration config)
        {
            Configuration = config;
            // Привязываем локальные свойства к общей конфигурации
            Configuration.CustomerName = "";
            Configuration.Phone = "";
            Configuration.Email = "";
        }

        public string Name
        {
            get { return Configuration.CustomerName; }
            set
            {
                Configuration.CustomerName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSubmit));
            }
        }

        public string Phone
        {
            get { return Configuration.Phone; }
            set
            {
                Configuration.Phone = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSubmit));
            }
        }

        public string Email
        {
            get { return Configuration.Email; }
            set
            {
                Configuration.Email = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSubmit));
            }
        }

        public bool CanSubmit
        {
            get
            {
                // Проверка имени (минимум 2 символа)
                bool isNameValid = !string.IsNullOrWhiteSpace(Name) && Name.Length >= 2;

                // Проверка телефона (только цифры и длина от 10 до 15)
                bool isPhoneValid = false;
                if (!string.IsNullOrWhiteSpace(Phone))
                {
                    isPhoneValid = true;
                    foreach (char c in Phone)
                    {
                        if (!char.IsDigit(c)) { isPhoneValid = false; break; }
                    }
                    if (Phone.Length < 10 || Phone.Length > 15) isPhoneValid = false;
                }

                // Проверка email (просто чтобы была собака и точка)
                bool isEmailValid = false;
                if (!string.IsNullOrWhiteSpace(Email))
                {
                    if (Email.Contains("@") && Email.Contains(".")) isEmailValid = true;
                }

                return isNameValid && isPhoneValid && isEmailValid;
            }
        }
    }
}
