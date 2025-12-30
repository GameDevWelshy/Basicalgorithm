using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal class BinarySearch
    {
        public static int Binary_Search(List<int> list, int value)
        {
            int lower = 0;
            int upper = list.Count - 1;
            int middle = 0;
            while (lower <= upper)
            {
                middle = (lower + upper) / 2;
                if (value < list[middle])
                {
                    upper = middle - 1;
                }
                else if (value > list[middle])
                {
                    lower = middle + 1;
                }
                else return middle;
            }
            return middle;
        }
    }//https://www.tutorialspoint.com/Binary-search-in-Chash
}