using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace lab1_1.Helper
{
    public class RelayCommand : ICommand // Реализуем стандартный интерфейс команд WPF
    {
        private Action<object> execute; // Делегат, хранящий логику выполнения команды
        private Func<object, bool> canExecute; // Делегат, проверяющий, активна ли кнопка

        public event EventHandler CanExecuteChanged // Событие изменения доступности команды
        {
            add { CommandManager.RequerySuggested += value; } // Подписываемся на системный менеджер команд WPF
            remove { CommandManager.RequerySuggested -= value; } // Отписываемся от менеджера команд
        }

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null) // Конструктор команды
        {
            this.execute = execute; // Сохраняем действие
            this.canExecute = canExecute; // Сохраняем условие активности (может быть null)
        }

        public bool CanExecute(object parameter) // Метод проверки доступности кнопки
        {
            // Если условие не задано — кнопка всегда активна, иначе вызываем проверку
            return this.canExecute == null || this.canExecute(parameter);
        }

        public void Execute(object parameter) // Метод выполнения команды при клике
        {
            this.execute(parameter); // Запускаем переданное действие
        }
    }
}
