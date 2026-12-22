using System;
using System.Collections.Generic;

using System.Text;
using System.Text.Json;

namespace Tasksystem.mod
{
    internal class Taskmanager
    {
        private List<Taskitem> _task = new List<Taskitem>();
        private Dictionary<int,Taskitem> _taskbyid=new Dictionary<int ,Taskitem>();

        public bool AddTask(Taskitem item)
        {
            if (_taskbyid.ContainsKey(item.ID))
            {
                Console.WriteLine($"[Ошибка]: Задача с ID {item.ID} уже существует!");
                return false;
            }
            _task.Add(item);
            _taskbyid.Add(item.ID, item);
            return true;
        }
        public bool Dell(int id)
        {
            if(_taskbyid.ContainsKey(id))
            {
                Taskitem itemtoremov=_taskbyid[id];
                _task.Remove(itemtoremov);
                _taskbyid.Remove(id);
                return true;
            }
            return false;
        }
        public bool changestat(int id,bool newstat)
        {
            if(_taskbyid.ContainsKey(id))
            {
                _taskbyid[id].Iscompleted = newstat;
                return true;
            }
            return false;
        }
        public bool editdata(int id,DateTime newdate)
        {
            if (_taskbyid.ContainsKey(id))
            {
                _taskbyid[id].Data=newdate;
                return true;
            }
            return false;
        }
        public bool edittask(int id,string newname)
        {
            if(_taskbyid.ContainsKey(id))
                {
                _taskbyid[id].Name= newname;
                return true;
            }
            return false;
        }
        public bool IsCompeted(int id)
        {
            if( _taskbyid.ContainsKey(id))
            {
                _taskbyid[id].Iscompleted = true;
                return true;
            }
            return false;
        }
       public void showalltask()
        {
            if(_task.Count==0)
            {
                Console.WriteLine("Список дел пуст!");
                return;
            }
            foreach(Taskitem it in _task)
            {
                if (it.Iscompleted == true)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    // Если true — выводим красивую зеленую отметку
                    Console.WriteLine($"ID: {it.ID} | [Выполнено] | {it.Name} | До: {it.Data.ToShortDateString()}");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;

                    // Если false — выводим, что задача еще в работе
                    Console.WriteLine($"ID: {it.ID} | [В процессе] | {it.Name} | До: {it.Data.ToShortDateString()}");
                   Console.ResetColor();
                }
            }
        }
        public void Savetofile()
        {
            string filename = "tasks.json";
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonstring = JsonSerializer.Serialize(_task, options);
            File.WriteAllText(filename,jsonstring);
            Console.WriteLine("[Система]: Список задач успешно сохранён на диск!");
        }
        public void LoadFile()
        {
            string filename = "tasks.json";
            if (!File.Exists(filename)) return;

            try
            {
                string jsonstring = File.ReadAllText(filename);
                List<Taskitem>? loadtask = JsonSerializer.Deserialize<List<Taskitem>>(jsonstring);
                if (loadtask != null)
                {
                    _task.Clear();
                    _taskbyid.Clear();

                    foreach (Taskitem itm in loadtask)
                    {
                        if (!_taskbyid.ContainsKey(itm.ID))
                        {
                            _task.Add(itm);
                            _taskbyid.Add(itm.ID, itm);
                        }
                    }
                    Console.WriteLine("[Система]: Список задач успешно восстановлен с диска!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка]: Не удалось прочитать файл задач ({ex.Message})");
            }
        }
    }
}
