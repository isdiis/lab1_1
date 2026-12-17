using lab1_1.Helper;
using lab1_1.Model;
using lab1_1.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace lab1_1.View
{
    public partial class WindowEmployee : Window
    {
        public WindowEmployee()
        {
            InitializeComponent();
            // Связываем представление (View) с моделью представления (PersonViewModel).
            // Вся логика списка и кнопок теперь берётся из объекта PersonViewModel
            DataContext = new PersonViewModel();
        }
    }
}