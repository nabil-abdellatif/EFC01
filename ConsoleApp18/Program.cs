using System;

namespace EFC01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new EFC01Context();
            Console.WriteLine("EFC01 Database Schema Created Successfully!");
        }
    }
}
