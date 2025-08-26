// See https://aka.ms/new-console-template for more information
using System;

namespace PointsBet_Backend_Online_Code_Test
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var items = new[] { "Victoria", "Queensland", "Canberra", "New South Wales" };

            string result = StringFormatter.ToCommaSeparatedList(items, "\"");

            Console.WriteLine(result);
        }
    }
}
