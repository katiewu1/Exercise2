using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise2.Helpers
{
    public class TicketPriceHelpers
    {
        public const uint Child = 0;
        public const uint Youth = 80;
        public const uint Senior = 90;
        public const uint Adult = 120;
        public const uint Elderly = 0;

        public static (string Category, uint Price) GetTicketInfo(uint age)
        {
            if (age >= 5 && age < 20)
            {
                return ("Youth", TicketPriceHelpers.Youth);
            }
            else if (age >= 65 && age <= 100)
            {
                return ("Senior", TicketPriceHelpers.Senior);
            }
            else if (age < 5 || age > 100)
            {
                return age < 5 ? ("Child", TicketPriceHelpers.Child) : ("Elderly", TicketPriceHelpers.Elderly);
            }
            else
            {
                return ("Adult", TicketPriceHelpers.Adult);
            }
        }
    }
}
