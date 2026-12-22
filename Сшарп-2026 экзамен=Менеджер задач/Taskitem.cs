using System;
using System.Collections.Generic;
using System.Text;

namespace Tasksystem.mod
{
    internal class Taskitem
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public DateTime Data { get; set; }
        public bool Iscompleted { get; set; } = false;

        public Taskitem() { }
        public Taskitem(int iD, string name,DateTime data)
        {
            ID = iD;
            Name = name;
            Data = data;
           
        }
    }
}
