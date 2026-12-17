using System; // Для работы с DateTime и Predicate
using System.Collections.Generic; // Для использования списка List<T> при поиске
using System.Collections.ObjectModel; // Для коллекции ObservableCollection, которая сама обновляет таблицу
using System.ComponentModel; // Для интерфейса INotifyPropertyChanged
using System.Linq; 
using System.Runtime.CompilerServices; // Для атрибута CallerMemberName
using System.Windows; // Для всплывающих окон MessageBox
using lab1_1.Helper; // Подключаем команды RelayCommand и поиск FindPerson
using lab1_1.Model; // Подключаем классы Person, PersonDpo и Role
using lab1_1.View; // Подключаем окно редактирования WindowNewEmployee

namespace lab1_1.ViewModel // Пространство имен моделей представления
{
    public class PersonViewModel : INotifyPropertyChanged // Класс логики для окна сотрудников
    {
        private PersonDpo selectedPersonDpo; // приватное поле класса для хранения выбранного в таблице сотрудника
        public PersonDpo SelectedPersonDpo // Свойство, связанное с выделенной строкой в ListView
        {
            get { return selectedPersonDpo; } // Отдаем выбранного сотрудника
            set
            {
                selectedPersonDpo = value; // Запоминаем нового выбранного сотрудника
                OnPropertyChanged("SelectedPersonDpo"); // Сообщаем интерфейсу, что выделение сменилось
            }
        }

        // Основной список сотрудников (хранит числовой код должности RoleId)
        public ObservableCollection<Person> ListPerson { get; set; } = new ObservableCollection<Person>();
        // Список для вывода на экран (хранит текстовое название должности RoleName)
        public ObservableCollection<PersonDpo> ListPersonDpo { get; set; } = new ObservableCollection<PersonDpo>();

        public PersonViewModel() // Конструктор: срабатывает при открытии окна
        {
            // Заполняем базовый список начальными тестовыми данными
            this.ListPerson.Add(new Person { Id = 1, RoleId = 1, FirstName = "Иван", LastName = "Иванов", Birthday = new DateTime(1980, 02, 28) });
            this.ListPerson.Add(new Person { Id = 2, RoleId = 2, FirstName = "Петр", LastName = "Петров", Birthday = new DateTime(1981, 03, 20) });
            this.ListPerson.Add(new Person { Id = 3, RoleId = 3, FirstName = "Виктор", LastName = "Викторов", Birthday = new DateTime(1982, 04, 15) });
            this.ListPerson.Add(new Person { Id = 4, RoleId = 3, FirstName = "Сидор", LastName = "Сидоров", Birthday = new DateTime(1983, 05, 10) });

            ListPersonDpo = GetListPersonDpo(); // Переводим сотрудников в формат для красивого вывода в таблицу
        }

        public ObservableCollection<PersonDpo> GetListPersonDpo() // Метод превращения ListPerson в ListPersonDpo
        {
            foreach (var person in ListPerson) // Берем каждого сотрудника из основного списка
            {
                PersonDpo p = new PersonDpo(); // Создаем объект для экрана
                p = p.CopyFromPerson(person); // Копируем данные и меняем цифру RoleId на слово RoleName
                ListPersonDpo.Add(p); // Добавляем в список для таблицы
            }
            return ListPersonDpo; // Возвращаем готовый список
        }

        public int MaxId() // Метод поиска самого большого Id в списке
        {
            int max = 0; // Начинаем с нуля
            foreach (var r in this.ListPerson) // Перебираем всех сотрудников
            {
                if (max < r.Id) // Если нашли Id больше текущего максимума
                {
                    max = r.Id; // Запоминаем его
                }
            }
            return max; // Возвращаем максимальный Id
        }

        private RelayCommand addPerson; // Хранилище для команды добавления
        public RelayCommand AddPerson // Команда для кнопки «Добавить»
        {
            get
            {
                // Создаем команду один раз при первом обращении (ленивая инициализация)
                return addPerson ?? (addPerson = new RelayCommand(obj =>
                {
                    WindowNewEmployee wnPerson = new WindowNewEmployee // Создаем окно ввода нового сотрудника
                    {
                        Title = "Новый сотрудник" // Задаем заголовок окна
                    };
                    int maxIdPerson = MaxId() + 1; // Вычисляем следующий свободный Id
                    PersonDpo per = new PersonDpo // Создаем пустую заготовку сотрудника
                    {
                        Id = maxIdPerson, // Ставим новый Id
                        Birthday = DateTime.Now // Ставим текущую дату по умолчанию
                    };
                    wnPerson.DataContext = per; // Передаем заготовку в окно, чтобы поля привязались к ней

                    if (wnPerson.ShowDialog() == true) // Открываем окно и ждем нажатия «Сохранить»
                    {
                        Role r = (Role)wnPerson.CbRole.SelectedValue; // Забираем выбранную должность из выпадающего списка
                        per.RoleName = r.NameRole; // Записываем название должности текстом
                        ListPersonDpo.Add(per); // Добавляем сотрудника в таблицу на экране

                        Person p = new Person(); // Создаем объект для основного списка
                        p = p.CopyFromPersonDPO(per); // Конвертируем обратно (находим числовой RoleId по названию)
                        ListPerson.Add(p); // Добавляем в основной список
                    }
                }, (obj) => true)); // Кнопка «Добавить» активна всегда
            }
        }

        private RelayCommand editPerson; // Хранилище для команды редактирования
        public RelayCommand EditPerson // Команда для кнопки «Редактировать»
        {
            get
            {
                return editPerson ?? (editPerson = new RelayCommand(obj =>
                {
                    WindowNewEmployee wnPerson = new WindowNewEmployee // Создаем окно редактирования
                    {
                        Title = "Редактирование данных сотрудника" // Задаем заголовок
                    };
                    PersonDpo personDpo = SelectedPersonDpo; // Берем выделенного в таблице сотрудника
                    PersonDpo tempPerson = personDpo.ShallowCopy(); // Делаем черновик-копию, чтобы «Отмена» не испортила оригинал
                    wnPerson.DataContext = tempPerson; // Привязываем поля окна к черновику

                    if (wnPerson.ShowDialog() == true) // Если нажали «Сохранить»
                    {
                        Role r = (Role)wnPerson.CbRole.SelectedValue; // Берем выбранную должность
                        personDpo.RoleName = r.NameRole; // Переносим должность из черновика в оригинал
                        personDpo.FirstName = tempPerson.FirstName; // Переносим имя
                        personDpo.LastName = tempPerson.LastName; // Переносим фамилию
                        personDpo.Birthday = tempPerson.Birthday; // Переносим дату рождения

                        FindPerson finder = new FindPerson(personDpo.Id); // Создаем поисковик по Id
                        List<Person> listPerson = ListPerson.ToList(); // Превращаем коллекцию в List для поиска
                        Person p = listPerson.Find(new Predicate<Person>(finder.PersonPredicate)); // Находим этого же сотрудника в основном списке
                        p = p.CopyFromPersonDPO(personDpo); // Обновляем его данные в основном списке
                    }
                },
                // Кнопка активна только если в таблице выбрана строка и список не пуст
                (obj) => SelectedPersonDpo != null && ListPersonDpo.Count > 0));
            }
        }

        private RelayCommand deletePerson; // Хранилище для команды удаления
        public RelayCommand DeletePerson // Команда для кнопки «Удалить»
        {
            get
            {
                return deletePerson ?? (deletePerson = new RelayCommand(obj =>
                {
                    PersonDpo person = SelectedPersonDpo; // Берем выделенного сотрудника
                    // Показываем окно с вопросом и кнопками ОК / Отмена
                    MessageBoxResult result = MessageBox.Show("Удалить данные по сотруднику: \n" + person.LastName + " " + person.FirstName,
                        "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);

                    if (result == MessageBoxResult.OK) // Если пользователь нажал ОК
                    {
                        ListPersonDpo.Remove(person); // Удаляем сотрудника из таблицы на экране

                        FindPerson finder = new FindPerson(person.Id); // Ищем его в основном списке по Id
                        Person per = ListPerson.ToList().Find(new Predicate<Person>(finder.PersonPredicate)); // Находим оригинал
                        if (per != null) // Если нашли
                        {
                            ListPerson.Remove(per); // Удаляем из основного списка
                        }
                    }
                },
                // Кнопка активна только если выбрана строка
                (obj) => SelectedPersonDpo != null && ListPersonDpo.Count > 0));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged; // Событие для обновления интерфейса

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "") // Метод вызова события
        {
            // Сигналим интерфейсу XAML, что нужно перерисовать свойство propertyName
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

