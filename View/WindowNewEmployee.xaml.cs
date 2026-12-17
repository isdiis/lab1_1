using lab1_1.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace lab1_1.View
{
    public partial class WindowNewEmployee : Window
    {
        // Конструктор диалогового окна: срабатывает в момент открытия окна добавления/редактирования
        public WindowNewEmployee()
        {
            InitializeComponent(); // Загружаем и отрисовываем все элементы из XAML-разметки
            RoleViewModel vmRole = new RoleViewModel(); // Создаем экземпляр ViewModel должностей

            // Создаём объект RoleViewModel и передаём его список должностей (ListRole)
            // в источник данных (ItemsSource) выпадающего списка CbRole, чтобы пользователь мог выбрать должность
            CbRole.ItemsSource = new RoleViewModel().ListRole;
        }

        // Обработчик нажатия на кнопку "Сохранить"
        private void BtSave_Click(object sender, RoutedEventArgs e)
        {
            // Устанавливаем результат диалогового окна в true.
            // Эта команда автоматически закрывает модальное окно и сигнализирует вызывающей команде (AddPerson/EditPerson),
            // что пользователь подтвердил ввод данных (а не нажал "Отменить" или крестик)
            DialogResult = true;
        }
    }
}
