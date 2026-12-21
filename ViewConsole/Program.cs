using System.Text;
using BusinessLogic;
using System.Text;
using BusinessLogic;
using Ninject;

namespace ViewConsole
{
    class Program
    {
        static IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
        static Logic logic = ninjectKernel.Get<Logic>();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            //logic.AddStudent("Иванов И.И.", "Программная инженерия", "пинж");
            //logic.AddStudent("Петров П.П.", "Программная инженерия", "пинж");
            //logic.AddStudent("Сидорова А.А.", "Прикладная информатика", "пинф");
            //logic.AddStudent("Кузнецов К.К.", "Прикладная математика", "примат");
            //logic.AddStudent("Смирнова С.С.", "Прикладная информатика", "пинф");

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== DecanatPRO =====");
                Console.WriteLine("1. Добавить студента");
                Console.WriteLine("2. Удалить студента");
                Console.WriteLine("3. Показать список");
                Console.WriteLine("4. Гистограмма по специальностям");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                string? choice = Console.ReadLine();
                if (choice == null)
                    break;

                if (choice == "1")
                    Add();
                else if (choice == "2")
                    Delete();
                else if (choice == "3")
                    ShowList();
                else if (choice == "4")
                    ShowHistogram();
                else if (choice == "0")
                    break;
                else
                    Console.WriteLine("Нет такого пункта.");
            }
        }

        static string Input(string title)
        {
            Console.Write(title);
            return Console.ReadLine() ?? "";
        }

        static void Add()
        {
            string name = Input("ФИО: ");
            string spec = Input("Специальность: ");
            string group = Input("Группа: ");

            if (logic.AddStudent(name, spec, group))
                Console.WriteLine("Добавлено.");
            else
                Console.WriteLine("ФИО не может быть пустым.");
        }

        static void Delete()
        {
            if (logic.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            ShowList();
            string input = Input("Номер студента для удаления: ");

            int number;
            if (int.TryParse(input, out number) && number >= 1 && number <= logic.Count)
            {
                logic.DeleteAt(number - 1);
                Console.WriteLine("Удалено.");
            }
            else
            {
                Console.WriteLine("Неверный номер.");
            }
        }

        static void ShowList()
        {
            var rows = logic.GetTableRows();
            if (rows.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("{0,-4}{1,-16}{2,-24}{3}", "№", "ФИО", "Специальность", "Группа");
            Console.WriteLine(new string('-', 54));
            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                Console.WriteLine("{0,-4}{1,-16}{2,-24}{3}", i + 1, r[0], r[1], r[2]);
            }
            Console.WriteLine("Всего: " + rows.Count);
        }

        static void ShowHistogram()
        {
            var data = logic.GetHistogram();
            if (data.Count == 0)
            {
                Console.WriteLine("Данных нет.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Распределение по специальностям:");
            foreach (var pair in data)
            {
                string bar = new string('#', pair.Value);
                Console.WriteLine("{0,-24} {1} {2}", pair.Key, bar, pair.Value);
            }
        }
    }
}