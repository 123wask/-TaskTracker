using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Models;

namespace TaskTracker.UI
{
    public static class ConsoleUi
    {
        public static void PrintMenu()
        {
            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1 Добавить");
            Console.WriteLine("2 Показать");
            Console.WriteLine("4 Удалить");
            Console.WriteLine("19 Фильтр");
            Console.WriteLine("20 Повтор фильтра");
            Console.WriteLine("21 Корзина");
            Console.WriteLine("22 Восстановить");
            Console.WriteLine("23 Очистить корзину");
            Console.WriteLine("24 Архив");
            Console.WriteLine("25 Архив список");
            Console.WriteLine("26 Вернуть");
            Console.WriteLine("27 Help");
            Console.WriteLine("0 Выход");
        }

        public static void PrintTasks(List<TaskItem> tasks)
        {
            foreach (var t in tasks)
                Console.WriteLine($"{t.Id} | {t.Title} | {t.Status}");
        }
    }
}

