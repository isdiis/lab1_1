using lab1_1.Helper; // Подключаем вспомогательный класс команд RelayCommand
using lab1_1.View; // Подключаем пространство имен окон, чтобы открывать их из ViewModel
using Microsoft.VisualBasic;
using System.Windows; // Пространство имен для доступа к объекту Application (завершение работы программы)

namespace lab1_1.ViewModel
{
    public class MainWindowViewModel // ViewModel для главного окна приложения
    {
        private RelayCommand openEmployee; // Приватное поле для кэширования команды открытия окна сотрудников
        public RelayCommand OpenEmployee // Публичное свойство команды, к которому привязывается пункт меню в XAML
        {
            get
            {
                // Оператор ?? (null-coalescing): если команда еще не создана, инициализируем её один раз и возвращаем
                return openEmployee ?? (openEmployee = new RelayCommand(obj =>
                {
                    WindowEmployee wnEmployee = new WindowEmployee // Создаем экземпляр окна со списком сотрудников
                    {
                        Title = "Сотрудники" // Устанавливаем заголовок окна
                    };
                    wnEmployee.ShowDialog(); // Открываем окно в модальном режиме (блокирует главное окно до закрытия)
                }));
            }
        }

        private RelayCommand openRole; // Приватное поле для кэширования команды открытия окна должностей
        public RelayCommand OpenRole // Публичное свойство команды для пункта меню «Должности»
        {
            get
            {
                return openRole ?? (openRole = new RelayCommand(obj => // инициализация команды
                {
                    WindowRole wnRole = new WindowRole // Создаем экземпляр окна со списком должностей
                    {
                        Title = "Должности" // Задаем заголовок окна
                    };
                    wnRole.ShowDialog(); // Открываем окно должностей модально
                }));
            }
        }

        private RelayCommand exitApp; // Приватное поле для команды выхода из программы
        public RelayCommand ExitApp // Публичное свойство команды для пункта меню «Выход»
        {
            get
            {
                return exitApp ?? (exitApp = new RelayCommand(obj => // Инициализируем команду завершения работы
                {
                    Application.Current.Shutdown(); // Корректно завершаем текущий процесс WPF-приложения
                }));
            }
        }
    }
}
