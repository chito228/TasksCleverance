using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TasksServer
{
    internal static class Server
    {
        private static int count = 0;
        private static readonly ReaderWriterLockSlim lockSlim = new ReaderWriterLockSlim();
        internal static int GetCount()
        {
            lockSlim.EnterReadLock();
            try
            {
                return count;
            }
            finally
            {
                lockSlim.ExitReadLock();
            }

        }
        internal static void AddToCount(int value)
        {
            lockSlim.EnterWriteLock();
            try
            {
                count += value;
            }
            finally
            {
                lockSlim.ExitWriteLock();
            }
        }

    }
}
