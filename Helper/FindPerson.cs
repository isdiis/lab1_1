using lab1_1.Model; // Подключаем пространство имен моделей твоего проекта

namespace lab1_1.Helper // Указываем пространство имен Helper для проекта lab1_1
{
    public class FindPerson // Класс-предикат для поиска сотрудника по коду
    {
        int id; // Поле для хранения искомого кода сотрудника

        public FindPerson(int id) // Конструктор принимает нужный Id
        {
            this.id = id; // Сохраняем переданный Id в поле класса
        }

        public bool PersonPredicate(Person person) // Метод-условие, который передается в List.Find()
        {
            return person.Id == id; // Возвращает true, если Id проверяемого сотрудника совпадает с искомым
        }
    }
}
