using System;  // Пространство имен для DateTime
using System.ComponentModel; // Для INotifyPropertyChanged
using System.Runtime.CompilerServices; // Для CallerMemberName
using lab1_1.ViewModel; // Для доступа к RoleViewModel

namespace lab1_1.Model
{
    public class PersonDpo : INotifyPropertyChanged // Класс для вывода в UI с уведомлением об изменениях
    {
        public int Id { get; set; }  // Код сотрудника

        private string _roleName; // Приватное поле для названия должности
        public string RoleName // Свойство названия должности
        {
            get { return _roleName; } // Возвращаем название должности
            set
            {
                _roleName = value; // Устанавливаем новое значение
                OnPropertyChanged("RoleName"); // Уведомляем интерфейс об изменении
            }
        }

        private string firstName; // Приватное поле для имени
        public string FirstName // Свойство имени сотрудника
        {
            get { return firstName; } // Возвращаем имя
            set
            {
                firstName = value; // Записываем новое имя
                OnPropertyChanged("FirstName"); // Уведомляем интерфейс
            }
        }

        private string lastName; // Приватное поле для фамилии
        public string LastName // Свойство фамилии сотрудника
        {
            get { return lastName; } // Возвращаем фамилию
            set
            {
                lastName = value; // Записываем новую фамилию
                OnPropertyChanged("LastName"); // Уведомляем интерфейс
            }
        }

        private DateTime birthday; // Записываем новую фамилию
        public DateTime Birthday // Свойство даты рождения
        {
            get { return birthday; } // Возвращаем дату
            set
            {
                birthday = value; // Записываем новую дату
                OnPropertyChanged("Birthday"); // Уведомляем интерфейс
            }
        }

        public PersonDpo() { } // Пустой конструктор

        public PersonDpo(int id, string roleName, string firstName, string lastName, DateTime birthday) // Конструктор с параметрами
        {
            this.Id = id; // Задаем код
            this.RoleName = roleName; // Задаем название должности
            this.FirstName = firstName; // Задаем имя
            this.LastName = lastName; // Задаем фамилию
            this.Birthday = birthday; // Задаем дату рождения
        }

        public PersonDpo ShallowCopy() // Поверхностное копирование для безопасного редактирования в диалоговом окне
        {
            return (PersonDpo)this.MemberwiseClone(); // Клонируем объект
        }

        // Метод преобразования объекта Person (с RoleId) в PersonDpo (с RoleName)
        public PersonDpo CopyFromPerson(Person person)
        {
            PersonDpo perDpo = new PersonDpo(); // Создаем новый пустой объект PersonDpo
            RoleViewModel vmRole = new RoleViewModel(); // Получаем доступ к списку должностей
            string role = string.Empty; // Переменная для названия должности

            foreach (var r in vmRole.ListRole) // Проходим по всем должностям
            {
                if (r.Id == person.RoleId) // Ищем совпадение по коду должности
                {
                    role = r.NameRole; // Сохраняем текстовое название должности
                    break; // Выходим из цикла
                }
            }

            if (role != string.Empty) // Если должность найдена
            {
                perDpo.Id = person.Id; // Переносим код
                perDpo.RoleName = role; // Переносим название должности
                perDpo.FirstName = person.FirstName; // Переносим имя
                perDpo.LastName = person.LastName; // Переносим фамилию
                perDpo.Birthday = person.Birthday; // Переносим дату рождения
            }
            return perDpo; // Возвращаем готовый объект для таблицы
        }

        public event PropertyChangedEventHandler PropertyChanged; // Событие изменения свойства
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "") // Метод вызова события
        {
            // Генерируем событие для подписанных элементов XAML, чтобы интерфейс перерисовал значение свойства propertyName
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
         
    }
}
