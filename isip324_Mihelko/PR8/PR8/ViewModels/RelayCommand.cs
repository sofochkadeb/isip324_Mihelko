using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PR8.ViewModels
{
    public class RelayCommand : ICommand
    {
        private Action _execute;
        private Func<bool> _canExecute;

        // Конструктор, если кнопка всегда активна (например, "Назад" на 1 шаге, или просто кнопки)
        public RelayCommand(Action execute)
        {
            _execute = execute;
            _canExecute = null;
        }

        // Конструктор, если кнопка должна включаться/выключаться (например, "Далее", когда ничего не выбрано)
        public RelayCommand(Action execute, Func<bool> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        // Проверка: можно ли нажать кнопку
        public bool CanExecute(object parameter)
        {
            if (_canExecute == null)
                return true;
            else
                return _canExecute();
        }

        // Что делать при нажатии
        public void Execute(object parameter)
        {
            _execute();
        }

        // Событие, которое заставляет WPF перепроверить CanExecute
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
