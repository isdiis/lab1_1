using System;
using System.Collections.Generic;
using System.ComponentModel;  // Пространство имен для интерфейса INotifyPropertyChanged
using System.Runtime.CompilerServices;// Пространство имен для атрибута CallerMemberName
using System.Text;

namespace lab1_1.Model // Пространство имен моделей проекта
{
    public class Role : INotifyPropertyChanged // Объявляем класс Role, реализующий интерфейс уведомления об изменениях
    {
        public int Id { get; set; }

        private string nameRole; // Приватное поле для хранения названия должности
        public string NameRole // Публичное свойство для привязки в интерфейсе
        {
            get { return nameRole; } // Возвращаем текущее значение названия
            set
            {
                nameRole = value; // Записываем новое значение в приватное поле
                OnPropertyChanged("NameRole"); // Сообщаем интерфейсу, что свойство изменилось
            }
        }

        public Role() { } // Конструктор по умолчанию (без параметров)
        public Role(int id, string nameRole) // Конструктор с параметрами для удобного создания объекта
        {
            this.Id = id; // Присваиваем код должности
            this.NameRole = nameRole; // Присваиваем название должности
        }

        public Role ShallowCopy() // Метод для создания поверхностной копии объекта (нужен при редактировании)
        {
            return (Role)this.MemberwiseClone(); // Клонируем текущий объект в памяти
        }

        public event PropertyChangedEventHandler PropertyChanged; // Событие, на которое подписывается интерфейс WPF
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "") // Метод вызова события изменения
        {
            // Если есть подписчики на событие, вызываем его и передаем имя измененного свойства
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}