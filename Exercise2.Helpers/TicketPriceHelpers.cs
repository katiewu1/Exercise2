using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise2.Helpers
{
    public class TicketPriceHelpers
    {
        public const uint Youth = 80;
        public const uint Senior = 90;
        public const uint Adult = 120;

        public static (string Category, uint Price) GetTicketInfo(uint age)
        {
            if (age < 20)
            {
                return ("Youth", TicketPriceHelpers.Youth);
            }
            else if (age >= 65)
            {
                return ("Senior", TicketPriceHelpers.Senior);
            }
            else
            {
                return ("Adult", TicketPriceHelpers.Adult);
            }
        }
    }
}
