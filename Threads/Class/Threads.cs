using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Threads.Class
{
    class NyThreads
    {
        public static void Thread1()
        {
            for (int Process = 0; Process < 2; Process++)
            {
                Thread thread = Thread.CurrentThread;
                Console.WriteLine("Name of Thread: " + thread.Name + " Process = " + Process);


                Thread.Sleep(500);
            }
        }
        public static void Thread2()
        {
            for (int Process = 0; Process < 6; Process++)
            {
                Thread thread = Thread.CurrentThread;
                Console.WriteLine("Name of Thread: " + thread.Name + " Process = " + Process);


                Thread.Sleep(1500);
            }
        }
    }
}