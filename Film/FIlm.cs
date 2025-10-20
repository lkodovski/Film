using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Film
{
    internal class FIlm
    {
        public string Title;
        public string Director;
        public int Year;

        public void Describe(string genre)
        {
            Console.WriteLine("\"{0}\" ({1}) – режија: {2} [{3}]",
                Title, Year, Director, genre);
        }
    }
}
