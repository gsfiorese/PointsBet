using System.Text;

namespace PointsBet_Backend_Online_Code_Test
{

    /*
    Improve a block of code as you see fit in C#.
    You may make any improvements you see fit, for example:
      - Cleaning up code
      - Removing redundancy
      - Refactoring / simplifying
      - Fixing typos
      - Any other light-weight optimisation
    */
    public static class StringFormatter
    {
        //Code to improve
        public static string ToCommaSeparatedList(string[] items, string quote)
        {
            //First test if array is null or empty
            if (items == null || items.Length == 0)
            {
                return string.Empty;
            }

            //Test if quote is null or empty
            if (string.IsNullOrEmpty(quote))
            {
                return string.Join(", ", items);
            }

            //Unnecessary loop removed
            //String interpolation instead string.format
            return string.Join(", ", items.Select(item => $"{quote}{item}{quote}"));
        }
    }
}
