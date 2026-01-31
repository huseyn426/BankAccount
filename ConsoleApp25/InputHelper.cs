using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp25
{
    internal class InputHelper
    {
        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);

                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine(" Please enter a number...");
                    continue;
                }


                input = input.Trim().Replace(',', '.');


                if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
                    return value;

                Console.WriteLine("Invalid number...");
            }



        }

        public static string ReadCommand(string message)
        {
            Console.Write(message);

            string input = Console.ReadLine() ?? "";

            return input.Trim().ToLower();
        }
    }
}
