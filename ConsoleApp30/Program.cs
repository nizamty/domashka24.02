using System;

namespace ComputerSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            ComputerFacade computer = new ComputerFacade();
            computer.Start();
            Console.ReadKey();
        }
    }
}