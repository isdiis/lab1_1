using lab1_1.Helper;
using lab1_1.ViewModel; // Подключаем ViewModel для поиска должности по названию при копировании
using System;
using System.Collections.Generic;
using System.Text;

namespace lab1_1.Model
{
    public class Person // Класс сотрудника для хранения данных
    {
        public int Id { get; set; }
        public int RoleId { get; set; } // Внешний ключ — код должности из класса Role
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime Birthday { get; set; }
        public Person() { } // Пустой конструктор
        public Person(int id, int roleId, string firstName, string lastName, DateTime birthday) // Конструктор с параметрами
        {
           Id = id; 
           RoleId = roleId;
           FirstName = firstName; 
           LastName = lastName; 
           Birthday = birthday;
        }
        // Метод для переноса данных из модели отображения (PersonDpo) обратно в модель данных (Person)
        public Person CopyFromPersonDPO(PersonDpo perDpo) 
        {
            RoleViewModel vmRole = new RoleViewModel(); // Создаем экземпляр ViewModel должностей для доступа к их списку
            int roleId = 0; // Переменная для хранения найденного кода должности

            foreach (var r in vmRole.ListRole) // Перебираем все существующие должности
            {
                if (r.NameRole == perDpo.RoleName) // Если название должности совпадает с выбранным у сотрудника
                {
                    roleId = r.Id; // Запоминаем её числовой код
                    break; // Прерываем цикл поиска
                }
            }

            if (roleId != 0) // Если должность найдена
            {
                this.Id = perDpo.Id; // Копируем код сотрудника
                this.RoleId = roleId;
                this.FirstName = perDpo.FirstName;
                this.LastName = perDpo.LastName;
                this.Birthday = perDpo.Birthday;
            }
            return this; // Возвращаем заполненный объект Person
        }
    }
}