namespace TasksServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите общее количество пользователей: ");
            int totalUsers = int.Parse(Console.ReadLine());
            int readerCount = (int)(totalUsers * 0.7);
            int writerCount = totalUsers - readerCount;

            for (int i = 0; i < readerCount; i++)
            {
                new Thread(WorkServer.ReadFromServer).Start();
            }

            for (int i = 0; i < writerCount; i++)
            {
                new Thread(WorkServer.WriteToServer).Start();
            }
        }
    }
}
