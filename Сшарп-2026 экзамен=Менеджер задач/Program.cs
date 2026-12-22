using Tasksystem.mod;

namespace Сшарп_2026_экзамен_Менеджер_задач
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Taskmanager manager = new Taskmanager();
            manager.LoadFile();
            while (true)
            {
                try
                {
                    Console.WriteLine("\n=== МЕНЕДЖЕР ЗАДАЧ ===");
                    Console.WriteLine("1. Показать все задачи");
                    Console.WriteLine("2. Добавить новую задачу");
                    Console.WriteLine("3. Редактировать задачу");
                    Console.WriteLine("4.  Изменение статуса задачи");
                    Console.WriteLine("5. Удалить задачу");
                    Console.WriteLine("0. сохранить");
                    Console.WriteLine(" 6 Exit");
                    Console.Write("Выберите пункт: ");
                    int choice = Convert.ToInt32(Console.ReadLine());
                    if (choice == 1)
                    {
                        Console.WriteLine("\n--- ТВОЙ СПИСОК ДЕЛ ---");
                        manager.showalltask();
                    }
                    else if (choice == 0)
                    {
                        Console.WriteLine("Сохранение данных...");
                        manager.Savetofile();
                       
                    }
                    else if (choice == 2)
                    {
                        Console.WriteLine("\n--- ДОБАВЛЕНИЕ НОВОЙ ЗАДАЧИ ---");
                        Console.Write("Введите ID задачи (цифру): ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Введите текст задачи: ");
                        string name = Console.ReadLine();
                        Console.Write("Введите срок выполнения (например, 15.08.2026): ");
                        DateTime date = DateTime.Parse(Console.ReadLine());
                        Taskitem newtask = new Taskitem(id, name, date);
                        if (manager.AddTask(newtask))
                        {
                            Console.WriteLine("[Успех]: Задача успешно добавлена в список дел!");
                        }
                    }
                    else if (choice == 3)
                    {
                        Console.WriteLine("---РЕДАКТОР ЗАДАЧ---");
                        Console.Write("введите ваш id");
                        int id = Convert.ToInt32(Console.ReadLine());
                        Console.Write("введите новое имя задачи");
                        string name = Console.ReadLine();
                        bool isedit = manager.edittask(id, name);
                        Console.WriteLine("хотите поменять дату.? ДА=1  НЕТ=0");
                        int choice2 = Convert.ToInt32(Console.ReadLine());


                        if (choice2 == 1)
                        {
                            Console.Write("введите новую дату");
                            DateTime data = DateTime.Parse(Console.ReadLine());
                            bool edit = manager.editdata(id, data);
                        }
                        else if(choice2==0)
                        {
                            Console.WriteLine("дата выполнения осталось той же");
                        }
                        if (isedit)
                        {
                            Console.WriteLine("успех");

                        }
                        else
                        {
                            Console.WriteLine("error");
                        }
                    }
                    else if (choice == 4)
                    {
                        Console.WriteLine("изменения статуса задачи");
                        Console.Write("введите id");
                        int id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Какое состояние установить?");
                        Console.WriteLine("1 - Выполнено");
                        Console.WriteLine("2 - Вернуть в процесс");
                        int statusChoice = Convert.ToInt32(Console.ReadLine());
                      bool targetstatus=(statusChoice == 1);
                        bool isChanged = manager.changestat(id, targetstatus);

                        if (isChanged) Console.WriteLine("[Успех]: Статус задачи успешно обновлен!");
                        else Console.WriteLine("[Ошибка]: Задача с таким ID не найдена.");
                    }
                    else if (choice == 5)
                    {
                        Console.WriteLine("удалить задачу");
                        Console.Write("введите id для удаление задачи");
                        int id = Convert.ToInt32(Console.ReadLine());
                        bool delet = manager.Dell(id);
                        if(delet)
                        {
                            Console.WriteLine("успешно удален");

                        }
                        else
                        {
                            Console.WriteLine("такого ид не существует для удаления");
                        }
                    }
                    else if( choice == 6)
                    {
                        break;
                    }
                }
                catch(FormatException)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("[Ошибка]: Пожалуйста, вводите только цифры пунктов меню!");
                    Console.ResetColor();
                }
            }
        }
    }
}
