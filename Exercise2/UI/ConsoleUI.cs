using System;
using System.Collections.Generic;
using System.Text;
using Exercise2.Abstractions;

namespace Exercise2.UI
{
    public class ConsoleUI : IUI
    {
        public void Print(string message)
        {
            Console.WriteLine(message);
        }

        public string GetInput()
        {
            return Console.ReadLine() ?? string.Empty;
        }
    }
}
