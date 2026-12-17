using lab1_1.Helper;
using lab1_1.Model;
using System.Collections.ObjectModel; // Пространство имен для ObservableCollection (автоматически обновляет UI при добавлении/удалении элементов)
using System.ComponentModel; // Для реализации интерфейса INotifyPropertyChanged
using System.Runtime.CompilerServices; // Для атрибута CallerMemberName
using System.Windows; // Для вызова диалоговых окон подтверждения MessageBox
using lab1_1.Helper; // Для класса RelayCommand
using lab1_1.Model; // Для доступа к модели Role
using lab1_1.View; // Для вызова диалогового окна WindowNewRole

namespace lab1_1.ViewModel // Пространство имен моделей представления
{
    public class RoleViewModel : INotifyPropertyChanged // ViewModel должностей с поддержкой уведомления об изменениях свойств
    {
        private Role selectedRole; // Приватное поле для хранения текущей выделенной строки в таблице должностей
        public Role SelectedRole // Свойство, привязанное к SelectedItem элемента ListView в XAML
        {
            get { return selectedRole; } // Возвращаем выбранную должность
            set
            {
                selectedRole = value; // Сохраняем ссылку на выделенный пользователем объект
                OnPropertyChanged("SelectedRole"); // Уведомляем движок привязок WPF о смене выделенного элемента
                EditRole.CanExecute(true); // Инициируем перепроверку доступности команды редактирования
            }
        }

        // Коллекция должностей, изменения состава которой автоматически отслеживаются таблицей ListView
        public ObservableCollection<Role> ListRole { get; set; } = new ObservableCollection<Role>();

        public RoleViewModel() // Конструктор, заполняющий коллекцию начальными тестовыми данными
        {
            this.ListRole.Add(new Role { Id = 1, NameRole = "Директор" }); // Добавляем первую должность
            this.ListRole.Add(new Role { Id = 2, NameRole = "Бухгалтер" }); // Добавляем вторую должность
            this.ListRole.Add(new Role { Id = 3, NameRole = "Менеджер" }); // Добавляем третью должность
        }

        public int MaxId() // Вспомогательный метод для вычисления максимального Id в коллекции (нужен для автоинкремента)
        {
            int max = 0; // Начальное значение максимума
            foreach (var r in this.ListRole) // Перебираем все должности в списке
            {
                if (max < r.Id) // Если найден Id больше текущего максимума
                {
                    max = r.Id; // Обновляем максимальное значение
                }
            }
            return max; // Возвращаем наибольший существующий код
        }

        private RelayCommand addRole; // Приватное поле для команды добавления должности
        public RelayCommand AddRole // Команда, привязанная к кнопке «Добавить»
        {
            get
            {
                return addRole ?? (addRole = new RelayCommand(obj => // Инициализируем команду добавления
                {
                    WindowNewRole wnRole = new WindowNewRole // Создаем диалоговое окно ввода новой должности
                    {
                        Title = "Новая должность" // Устанавливаем заголовок окна
                    };
                    int maxIdRole = MaxId() + 1; // Генерируем следующий по порядку уникальный код
                    Role role = new Role { Id = maxIdRole }; // Создаем новый пустой объект должности с присвоенным Id
                    wnRole.DataContext = role; // Передаем созданный объект в контекст данных диалогового окна

                    if (wnRole.ShowDialog() == true) // Открываем окно и ждем нажатия кнопки «Сохранить» (DialogResult == true)
                    {
                        ListRole.Add(role); // Добавляем заполненную должность в наблюдаемую коллекцию
                    }
                    SelectedRole = role; // Делаем добавленную должность текущей выделенной строкой
                }));
            }
        }

        private RelayCommand editRole; // Приватное поле для команды редактирования должности
        public RelayCommand EditRole // Команда, привязанная к кнопке «Редактировать»
        {
            get
            {
                return editRole ?? (editRole = new RelayCommand(obj => // Первый делегат (Action) — логика редактирования
                {
                    WindowNewRole wnRole = new WindowNewRole // Создаем окно редактирования
                    {
                        Title = "Редактирование должности" // Меняем заголовок окна
                    };
                    Role role = SelectedRole; // Получаем ссылку на оригинал выделенной должности
                    Role tempRole = role.ShallowCopy(); // Создаем временную копию, чтобы кнопка «Отмена» не испортила оригинал
                    wnRole.DataContext = tempRole; // Привязываем элементы окна к временной копии

                    if (wnRole.ShowDialog() == true) // Если пользователь нажал «Сохранить»
                    {
                        role.NameRole = tempRole.NameRole; // Переносим измененное название из копии в основной объект
                    }
                },
                // Второй делегат (Func) — условие активности кнопки: активна, только если выбрана строка и список не пуст
                (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }

        private RelayCommand deleteRole; // Приватное поле для команды удаления должности
        public RelayCommand DeleteRole // Команда, привязанная к кнопке «Удалить»
        {
            get
            {
                return deleteRole ?? (deleteRole = new RelayCommand(obj => // Логика удаления
                {
                    Role role = SelectedRole; // Запоминаем удаляемую должность
                    // Выводим модальное окно с предупреждением и кнопками OK / Отмена
                    MessageBoxResult result = MessageBox.Show("Удалить данные по должности: " + role.NameRole,
                        "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);

                    if (result == MessageBoxResult.OK) // Если пользователь подтвердил удаление
                    {
                        ListRole.Remove(role); // Удаляем объект из коллекции (таблица обновится автоматически)
                    }
                },
                // Кнопка активна только при наличии выделенной строки в непустом списке
                (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged; // Событие для механизма привязок WPF

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "") // Метод вызова события
        {
            // Генерируем событие для подписанных элементов XAML, чтобы интерфейс перерисовал значение свойства propertyName
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
