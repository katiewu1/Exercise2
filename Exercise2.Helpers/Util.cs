using System;
using System.Collections.Generic;
using System.Text;
using Exercise2.Abstractions;

namespace Exercise2.Helpers
{
    public static class Util
    {
        public static string AskForString(string prompt, IUI ui)
        {
            string reply;

            while (true) 
            {
                ui.Print($"{prompt}:"); 
                reply = ui.GetInput();

                if (string.IsNullOrWhiteSpace(reply))
                {
                    ui.Print($"Invalid input. Please try again.");
                }
                else
                {
                    return reply;
                }
            }
        }

        public static uint AskForUInt(string prompt, IUI ui)
        {
            while (true)
            {
                string input = AskForString(prompt, ui);

                if (uint.TryParse(input, out uint result))
                {
                    return result;
                }
                else
                {
                    ui.Print($"Invalid input. Please try again.");
                }
            }
        }
    }
}
