using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicToDoApp
{
    public class ToDo
    {
        public static int Count { get; set; }

        // date todo and boolean properties
        public int Id { get; private set; }
        public string Text { get; set; } = "";
        public DateOnly Date { get; set; }
        public bool IsCompleted { get; set; } = false;

        public ToDo()
        {
            Count++;
            Id = Count;
        }

        public override string? ToString()
        {
            return $"{Id} - {Text} - {Date} - Done: {IsCompleted}";
        }
    }
}
