using System;
using System.Collections.Generic;
using System.Text;
using Exercise2.Abstractions;

namespace Exercise2.UI
{
    public class ConsoleUI : IUI
    {
        public void Print(string message, bool newLine = true)
        {
            if (newLine)
                Console.WriteLine(message);
            else
                Console.Write(message);

        }

        public string GetInput()
        {
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }
    }
}
