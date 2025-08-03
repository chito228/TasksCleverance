using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TasksServer
{
    internal static class WorkServer
    {
        internal static void ReadFromServer()
        {
            for (int j = 0; j < 3; j++)
            {
                int result = Server.GetCount();
                Console.WriteLine($"Читатель прочитал значение:{result}");
            }
        }
        internal static void WriteToServer()
        {
            for (int j = 0; j < 2; j++)
            {
                Server.AddToCount(j + 1);
                Console.WriteLine($"Писатель добавил значение:{j + 1}");
            }
        }
    }
}
