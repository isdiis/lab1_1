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
    public partial class WindowRole : Window
    {
        public WindowRole()
        {
            InitializeComponent();
            // Устанавливаем контекст данных (DataContext) для всего окна.
            // Теперь все привязки {Binding ...} в XAML (и список ListRole, и команды кнопок)
            // будут автоматически искать нужные свойства внутри этого экземпляра RoleViewModel
            DataContext = new RoleViewModel();
        }
    }
}