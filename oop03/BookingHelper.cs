using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop03
{
    internal static class BookingHelper
    {
        private static int counter = 0;

        public static string GenerateBookingReference()
        {
            counter++;
            return $"BK-{counter}";
        }
    }
}
