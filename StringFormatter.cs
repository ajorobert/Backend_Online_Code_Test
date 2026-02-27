using System.Text;
using System.Linq;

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
    public class StringFormatter
    {
        /*
            Fixed function name typo.
            Added input sanitation to handle empty array.
            No check added for quote parameter to handle the scenario of list building without quote.
            Using LINQ to avoid loop and using the Join list for efficiency and readability.
        */
        public static string ToCommaSeparatedList(string[] items, string quote)
        {
            if (items == null || items.Length == 0) return string.Empty;
            return string.Join(", ", items.Select(item => $"{quote}{item}{quote}"));
        }
    }
}
